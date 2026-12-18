using System;
using System.Collections.Generic;
using System.IO;
using CitiesHarmony.API;
using ColossalFramework;
using HarmonyLib;
using ICities;
using UnityEngine;

namespace StalePodatki
{
    // Osobne stawki podatków w dzielnicach. Gra ma jedną tabelę stawek na całe miasto i nie mówi, dla której dzielnicy o nią pyta.
    // Wszystkie strefy poza przemysłem podają jednak przepisy dzielnicy (District.m_taxationPolicies), a w nich gra używa tylko 11 bitów –
    // w wolne bity 24–30 wpisujemy numer dzielnicy, która ma własne stawki. Przemysł nie podaje nic: numer bierzemy z położenia budynku.
    internal static class Dzielnice
    {
        internal const int ILE = 128, STAWEK = 140, BIT = 24, MASKA = 0x7F << BIT;
        internal const byte JakMiasto = 255;
        // Tabela dzielnicy albo null. Wątek okna gry podmienia pojedyncze bajty, wątek symulacji tylko czyta.
        internal static readonly byte[][] Stawki = new byte[ILE][];
        [ThreadStatic] static int dzielnicaPrzemyslu;
        internal static bool Dziala;   // łatki założone (jest Harmony)

        internal static void Wyczysc() { for (int i = 0; i < ILE; i++) Stawki[i] = null; }

        // Ten sam układ co EconomyManager.PrivateClassIndex (w grze prywatna).
        internal static int Indeks(ItemClass.Service s, ItemClass.SubService p, int poziom)
        {
            int a = ItemClass.GetPrivateServiceIndex(s), b = ItemClass.GetPrivateSubServiceIndex(p);
            return a < 0 ? -1 : (b < 0 ? a : 8 + b) * 5 + Math.Max(0, poziom);
        }

        internal static int Wlasna(int d, ItemClass.Service s, ItemClass.SubService p, int poziom)
        {
            var t = Stawki[d];
            int i = t == null ? -1 : Indeks(s, p, poziom);
            return i < 0 || i >= STAWEK || t[i] == JakMiasto ? -1 : t[i];
        }

        internal static void Ustaw(int d, ItemClass.Service s, ItemClass.SubService p, int poziom, int stawka)
        {
            int i = Indeks(s, p, poziom);
            if (d <= 0 || d >= ILE || i < 0 || i >= STAWEK) return;
            var t = Stawki[d];
            if (t == null) { t = new byte[STAWEK]; for (int j = 0; j < STAWEK; j++) t[j] = JakMiasto; Stawki[d] = t; }
            t[i] = (byte)Mathf.Clamp(stawka, 0, 100);
        }

        // Wątek symulacji: znacznik dokładnie tam, gdzie są własne stawki. Usunięta dzielnica traci swoje.
        internal static void Oznacz(bool zdejmij = false)
        {
            var b = Singleton<DistrictManager>.instance.m_districts.m_buffer;
            for (int d = 0; d < b.Length && d < ILE; d++)
            {
                if (Stawki[d] != null && (b[d].m_flags & District.Flags.Created) == 0) Stawki[d] = null;
                int ma = Stawki[d] != null && Dziala && !zdejmij ? d << BIT : 0, jest = (int)b[d].m_taxationPolicies;
                if ((jest & MASKA) != ma) b[d].m_taxationPolicies = (DistrictPolicies.Taxation)(jest & ~MASKA | ma);
            }
        }

#if TEST
        internal static volatile bool Licz; static readonly Dictionary<string, int> licznik = new Dictionary<string, int>();
        internal static string Wynik() { lock (licznik) { string s = ""; foreach (var p in licznik) s += p.Key + "=" + p.Value + " "; return s; } }
#endif
        // ---- łatki
        internal static void StawkaPostfix(ItemClass.Service service, ItemClass.SubService subService, ItemClass.Level level, DistrictPolicies.Taxation taxationPolicies, ref int __result)
        {
            int d = ((int)taxationPolicies & MASKA) >> BIT;
            if (d == 0) { d = dzielnicaPrzemyslu; if (d == 0 || service != ItemClass.Service.Industrial) return; }
            if (Stawki[d] == null) return;
            if (subService == ItemClass.SubService.CommercialLeisure && (taxationPolicies & DistrictPolicies.Taxation.DontTaxLeisure) != 0) return;   // zwolnienie rozrywki zostaje
            int w = Wlasna(d, service, subService, (int)level);
            if (w >= 0) __result = w;
#if TEST
            if (Licz && service == ItemClass.Service.Industrial) lock (licznik) { string k = d + ":" + __result; int n; licznik.TryGetValue(k, out n); licznik[k] = n + 1; }
#endif
        }
        internal static void PrzemyslPrefix(ref Building buildingData)
        {
            int d = Singleton<DistrictManager>.instance.GetDistrict(buildingData.m_position);
            dzielnicaPrzemyslu = d < ILE && Stawki[d] != null ? d : 0;
        }
        internal static void PrzemyslPostfix() { dzielnicaPrzemyslu = 0; }
        // Budynek zabytkowy rośnie, ale zostaje przy starym modelu. Gra brała mu stawkę z poziomu MODELU (np. 1), a cierpliwość z poziomu BUDYNKU (np. 5),
        // więc podniesienie podatku biednym wyganiało bogatych. Podatek i tak płaci według poziomu budynku – skargi liczymy tak samo. Wiele wątków: sam odczyt.
        public static int StawkaBudynku(EconomyManager em, ItemClass klasa, DistrictPolicies.Taxation przepisy, ref Building b) =>
            em.GetTaxRate(klasa.m_service, klasa.m_subService, (ItemClass.Level)b.m_level, przepisy);

        internal static IEnumerable<CodeInstruction> PoziomTranspiler(IEnumerable<CodeInstruction> kod)
        {
            var zPrzepisami = AccessTools.Method(typeof(EconomyManager), "GetTaxRate", new[] { typeof(ItemClass), typeof(DistrictPolicies.Taxation) });
            var bez = AccessTools.Method(typeof(EconomyManager), "GetTaxRate", new[] { typeof(ItemClass) });
            var nasza = AccessTools.Method(typeof(Dzielnice), nameof(StawkaBudynku));
            int n = 0;
            foreach (var k in kod)
            {
                bool a = k.operand as System.Reflection.MethodInfo == zPrzepisami, c = k.operand as System.Reflection.MethodInfo == bez;
                if (!a && !c) { yield return k; continue; }
                n++;
                var pierwsza = new CodeInstruction(c ? System.Reflection.Emit.OpCodes.Ldc_I4_0 : System.Reflection.Emit.OpCodes.Ldarg_2);
                pierwsza.labels.AddRange(k.labels); pierwsza.blocks.AddRange(k.blocks);
                yield return pierwsza;
                if (c) yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Ldarg_2);   // SimulationStepActive(this, numer, ref budynek, ref klatka)
                yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, nasza);
            }
            if (n != 1) Debug.LogWarning("[Podatki] poziom budynku: miejsc w kodzie gry " + n + " zamiast 1");
        }

        internal static void UsunietoPostfix(byte district) { if (district < ILE) Stawki[district] = null; }
    }

    internal static class Latki
    {
        const string ID = "pl.nerdtv.stalepodatki";
        static Harmony h;
        internal static void Zastosuj()
        {
            if (h != null) return;
            h = new Harmony(ID);
            try
            {
                var t = typeof(Dzielnice);
                h.Patch(AccessTools.Method(typeof(EconomyManager), "GetTaxRate", new[] { typeof(ItemClass.Service), typeof(ItemClass.SubService), typeof(ItemClass.Level), typeof(DistrictPolicies.Taxation) }),
                    postfix: new HarmonyMethod(t, nameof(Dzielnice.StawkaPostfix)));
                foreach (var ai in new[] { typeof(IndustrialBuildingAI), typeof(IndustrialExtractorAI) })
                    h.Patch(AccessTools.DeclaredMethod(ai, "SimulationStepActive"), prefix: new HarmonyMethod(t, nameof(Dzielnice.PrzemyslPrefix)), postfix: new HarmonyMethod(t, nameof(Dzielnice.PrzemyslPostfix)));
                h.Patch(AccessTools.Method(typeof(DistrictManager), "ReleaseDistrictImplementation"), postfix: new HarmonyMethod(t, nameof(Dzielnice.UsunietoPostfix)));
                Dzielnice.Dziala = true;
                foreach (var ai in new[] { typeof(ResidentialBuildingAI), typeof(OfficeBuildingAI), typeof(IndustrialBuildingAI), typeof(IndustrialExtractorAI) })
                    try { h.Patch(AccessTools.DeclaredMethod(ai, "SimulationStepActive"), transpiler: new HarmonyMethod(t, nameof(Dzielnice.PoziomTranspiler))); }
                    catch (Exception e) { Debug.LogError("[Podatki] poziom budynku w " + ai.Name + ": " + e); }
#if DIAG
                try { h.Patch(AccessTools.DeclaredMethod(typeof(ResidentAI), "StartTransfer"), prefix: new HarmonyMethod(typeof(Wyprowadzki), nameof(Wyprowadzki.Przed))); }
                catch (Exception e) { Debug.LogError("[Podatki] licznik wyprowadzek: " + e); }
#endif
                Debug.Log("[Podatki] podatki dzielnic: gotowe");
            }
            catch (Exception e) { Debug.LogError("[Podatki] podatki dzielnic nie działają, reszta moda tak: " + e); Cofnij(); }
        }
        internal static void Cofnij() { Dzielnice.Dziala = false; if (h != null) h.UnpatchAll(ID); h = null; }
    }

    // Zapis w mieście: tylko dzielnice z własnymi stawkami. Bez moda gra pomija te dane i bierze stawki miasta.
    public sealed class ZapisDzielnic : SerializableDataExtensionBase
    {
        const string KLUCZ = "NerdTV.StalePodatki.Dzielnice";
        public override void OnLoadData()
        {
            Dzielnice.Wyczysc();
            try
            {
                var dane = serializableDataManager.LoadData(KLUCZ);
                if (dane == null || dane.Length == 0) return;
                using (var r = new BinaryReader(new MemoryStream(dane)))
                {
                    if (r.ReadByte() != 1) { Debug.Log("[Podatki] dzielnice zapisane nowszą wersją moda – pominięte"); return; }
                    int ile = r.ReadByte(), n = r.ReadByte();
                    for (int i = 0; i < ile; i++)
                    {
                        int d = r.ReadByte(); var t = r.ReadBytes(n);
                        if (d > 0 && d < Dzielnice.ILE && t.Length == Dzielnice.STAWEK) Dzielnice.Stawki[d] = t;
                    }
                    Debug.Log("[Podatki] dzielnice z własnymi stawkami: " + ile);
                }
            }
            catch (Exception e) { Debug.LogError("[Podatki] odczyt dzielnic: " + e); }
        }

        public override void OnSaveData()
        {
            try
            {
                Dzielnice.Oznacz(true);   // numery dzielnic nie trafiają do zapisu; wracają przy najbliższej klatce
                var lista = new List<int>();
                for (int d = 1; d < Dzielnice.ILE; d++) if (Dzielnice.Stawki[d] != null) lista.Add(d);
                if (lista.Count == 0) { serializableDataManager.EraseData(KLUCZ); return; }
                using (var m = new MemoryStream())
                {
                    var w = new BinaryWriter(m);
                    w.Write((byte)1); w.Write((byte)lista.Count); w.Write((byte)Dzielnice.STAWEK);
                    foreach (int d in lista) { w.Write((byte)d); w.Write(Dzielnice.Stawki[d]); }
                    w.Flush();
                    serializableDataManager.SaveData(KLUCZ, m.ToArray());
                }
            }
            catch (Exception e) { Debug.LogError("[Podatki] zapis dzielnic: " + e); }
            finally { Pilnowanie.OznaczTeraz = true; }
        }
    }

    public sealed class Wyjscie : LoadingExtensionBase
    {
        public override void OnLevelUnloading() { Dzielnice.Wyczysc(); Zawieszone.Wyczysc(); }
    }

    // Przepisy „podnieś/obniż podatki o 2%” są zbędne, gdy każda dzielnica ma własne suwaki: szare i nie do włączenia. Włączony można tylko wyłączyć.
    internal static class Blokada
    {
        static readonly HashSet<string> nazwy = new HashSet<string> { "TaxRaiseResLow", "TaxRaiseResHigh", "TaxRaiseComLow", "TaxRaiseComHigh", "TaxRaiseOffice", "TaxLowerResLow", "TaxLowerResHigh", "TaxLowerComLow", "TaxLowerComHigh", "TaxLowerOffice" };
        static readonly List<ColossalFramework.UI.UIPanel> wiersze = new List<ColossalFramework.UI.UIPanel>();
        static PoliciesPanel panel; static bool blad;
        internal static void Odswiez()
        {
            if (blad || !Dzielnice.Dziala) return;
            try
            {
                if (panel == null) { wiersze.Clear(); panel = ToolsModifierControl.policiesPanel; if (panel == null) return; }
                if (!panel.isVisible) return;
                if (wiersze.Count < nazwy.Count)
                {
                    wiersze.Clear();
                    foreach (var p in panel.GetComponentsInChildren<PolicyContainer>(true))
                        if (p.component.stringUserData != null && nazwy.Contains(p.component.stringUserData)) wiersze.Add((ColossalFramework.UI.UIPanel)p.component);
                }
                var dm = Singleton<DistrictManager>.instance;
                foreach (var w in wiersze)
                {
                    var przepis = Utils.GetEnumByName<DistrictPolicies.Policies>(w.stringUserData);
                    if (!ToolsModifierControl.IsUnlocked(przepis)) continue;   // jeszcze nieodblokowany – zostaje tekst gry
                    bool wl = panel.targetDistrict > 0 ? dm.IsDistrictPolicySet(przepis, panel.targetDistrict) : dm.IsCityPolicySet(przepis);
                    if (w.isEnabled != wl) w.isEnabled = wl;
                    var b = w.Find<ColossalFramework.UI.UIButton>("PolicyButton");
                    string t = wl
                        ? Mod.T("Ten przepis możesz już tylko wyłączyć. Podatki dzielnicy ustawisz suwakami: Ekonomia → Podatki.", "You can only turn this policy off now. Set this district's taxes with sliders: Economy → Taxes.")
                        : Mod.T("Przepis zablokowany przez Steady Taxes, bo nie jest już potrzebny. Podatki dzielnicy ustawisz suwakami: Ekonomia → Podatki.", "Locked by Steady Taxes, because it is no longer needed. Set this district's taxes with sliders: Economy → Taxes.");
                    if (b != null && b.tooltip != t) { b.tooltipBox = ColossalFramework.UI.UIView.Find("DefaultTooltip"); b.tooltip = t; }
                }
            }
            catch (Exception e) { blad = true; Debug.LogError("[Podatki] przepisy: " + e); }
        }
    }
}
