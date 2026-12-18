using System;
using System.Reflection;
using ColossalFramework;
using ICities;
using UnityEngine;

namespace StalePodatki
{
    // Gra mnoży każdy podatek przez ukryty mnożnik (EconomyManager.m_taxMultiplier, 10000 = 100%). Co tydzień przesuwa go o 1%
    // w stronę celu, który maleje z kasą (1 / (1 + kasa / 10 mln)), ludnością i zyskiem – w bogatym mieście spada do 1%.
    // Mod trzyma tam stałą wartość z opcji: domyślnie 10000, czyli tyle, ile ma nowe miasto. Stawki podatków zmienia tylko na życzenie gracza (Okienko.cs), opłat i wydatków nie rusza.
    public sealed class Mod : IUserMod
    {
        internal const string Nazwa = "Steady Taxes";
        internal const string Wersja = "1.1.1";
        public string Name => Nazwa + " " + Wersja;
        public string Description => T("Podatki zawsze w pełnej wysokości, jak w nowym mieście – gra nie obniża ich, gdy masz dużo pieniędzy.",
                                       "Taxes always at their full amount, as in a new city – the game no longer cuts them when you have a lot of money.");

        // Język ustawiony w grze – tylko odczyt.
        internal static string Jezyk
        {
            get
            {
                try
                {
                    var j = ColossalFramework.Globalization.LocaleManager.instance.language;
                    return string.IsNullOrEmpty(j) ? "en" : j.Substring(0, Math.Min(2, j.Length)).ToLowerInvariant();
                }
                catch { return "en"; }
            }
        }
        internal static string T(string pl, string en) { var j = Jezyk; return j == "pl" ? pl : j == "en" ? en : Tlumaczenia.Daj(en, j); }

        public void OnEnabled()
        {
#if TEST
            TestObiekt.Start_();
#endif
            Ustawienia.Przygotuj(); CitiesHarmony.API.HarmonyHelper.DoOnHarmonyReady(() => Latki.Zastosuj()); try { Powitanie.PokazWMenu(); } catch (Exception e) { Debug.Log("[Podatki] powitanie: " + e); } }
        public void OnDisabled() { try { Powitanie.Usun(); } catch { } if (CitiesHarmony.API.HarmonyHelper.IsHarmonyInstalled) Latki.Cofnij(); }

        public void OnSettingsUI(UIHelperBase helper)
        {
            Ustawienia.Przygotuj();
            string grupa = T("Podatki", "Taxes"), tytul = T("Wysokość wpływów z podatków", "Tax income level");
            try
            {
                var s = new NerdTVWspolne.StronaOpcji(helper);
                s.Grupa(grupa);
                s.Suwak(tytul, Ustawienia.MIN, Ustawienia.MAX, 5f, Ustawienia.Procent, v => (int)v + "%", v => Ustawienia.Zmien((int)v));
                s.Opis(T("100% = tak jak w nowym mieście (domyślnie). Mniej = trudniej, więcej = łatwiej. Dotyczy wszystkich stref naraz i działa od razu, także w trakcie gry. Twoje stawki podatków zostają bez zmian.",
                         "100% = the same as in a new city (default). Lower = harder, higher = easier. Applies to all zones at once and works right away, also during play. Your tax rates stay unchanged."), false);
                string[] strefy = { T("Domy", "Homes"), T("Sklepy", "Shops"), T("Przemysł", "Industry"), T("Biura", "Offices") };
                s.Tekst(T("Osobne podatki dla każdej dzielnicy, dla biednych i bogatych domów oraz małych i dużych firm ustawisz w grze: Ekonomia → Podatki.",
                          "Separate taxes for every district, for poor and rich homes, and for small and big firms are set in the game: Economy → Taxes."), true);
                s.Grupa(T("Wpływy z każdej strefy", "Income from each zone"));
                for (int i = 0; i < 4; i++)
                {
                    int nr = i;
                    s.Suwak(strefy[i], Ustawienia.MIN, Ustawienia.MAX, 5f, Ustawienia.Strefa[i], v => (int)v + "%", v => Ustawienia.ZmienStrefe(nr, Mathf.RoundToInt(v)));
                }
                s.Opis(T("100% = bez zmian. To zmienia tylko ilość pieniędzy, które dostajesz, a nie stawkę podatku, więc nikt się nie skarży. Działa razem z suwakiem na górze: tam 100%, a tutaj 50% daje połowę.", "100% = unchanged. This only changes how much money you get, not the tax rate, so nobody complains. It works together with the slider at the top: 100% there and 50% here gives half."), false);
                s.Grupa(T("Co robi ten mod", "What this mod does"));
                s.Tekst(T("Bez moda: gra ma ukryty mnożnik podatków, którego nigdzie nie pokazuje. Im więcej masz pieniędzy i mieszkańców, tym jest niższy – w bogatym mieście spada nawet do 1%. Stawki dalej pokazują np. 12%, ale dostajesz tylko małą część pieniędzy.",
                          "Without the mod: the game has a hidden tax multiplier that it never shows you. The more money and residents you have, the lower it gets – down to 1% in a rich city. Tax rates still say e.g. 12%, but you receive only a small part of the money."));
                s.Tekst(T("Z modem: mnożnik zostaje na poziomie ustawionym wyżej, bez względu na to, jak bogate i duże jest miasto. Działa na strefy mieszkalne, handlowe, przemysłowe i biurowe.",
                          "With the mod: the multiplier stays at the level set above, no matter how rich or big the city is. It works for residential, commercial, industrial and office zones."), true);
                s.Opis(T("Opłaty, bilety, czesne i wydatki zostają bez zmian. Małe miasto na minusie może dostawać od gry ukrytą pomoc, czyli ponad 100% – jeśli Ci jej brakuje, podnieś suwak. Moda możesz wyłączyć w każdej chwili, gra wtedy powoli wraca do swojego liczenia.",
                         "Service fees, tickets, tuition and expenses are not changed. A small city that is losing money can get more than 100% from the game as hidden help – if you miss it, move the slider up. You can turn the mod off at any time; the game then slowly goes back to its own calculation."), false);
                s.Zakoncz();
            }
            catch (Exception e)
            {
                Debug.Log("[Podatki] opcje NerdTV – zwykłe opcje gry: " + e);
                try { helper.AddGroup(grupa).AddSlider(tytul + " (%)", Ustawienia.MIN, Ustawienia.MAX, 5f, Ustawienia.Procent, v => Ustawienia.Zmien((int)v)); } catch { }
            }
        }
    }

    // Ustawienia w pliku ustawień gry (mechanizm Colossal Order) – zmieniane tylko w menu Opcje.
    internal static class Ustawienia
    {
        internal const int MIN = 10, MAX = 200;
        const string Plik = "NerdTVStalePodatki";
        internal static readonly int[] Strefa = { 100, 100, 100, 100 };
        static readonly SavedInt[] zapisStrefa = new SavedInt[4];
        static SavedInt zapis;
        internal static volatile int Procent = 100;   // czytane przez wątek symulacji

        internal static void Przygotuj()
        {
            if (zapis != null) return;
            try
            {
                if (GameSettings.FindSettingsFileByName(Plik) == null)
                    GameSettings.AddSettingsFile(new SettingsFile { fileName = Plik });
                zapis = new SavedInt("procent", Plik, 100, true);
                Procent = Mathf.Clamp(zapis.value, MIN, MAX);
                for (int i = 0; i < 4; i++)
                {
                    zapisStrefa[i] = new SavedInt("strefa" + i, Plik, 100, true);
                    Strefa[i] = Mathf.Clamp(zapisStrefa[i].value, MIN, MAX);
                }
            }
            catch (Exception e) { Debug.Log("[Podatki] ustawienia: " + e); }
        }

        internal static void Zmien(int procent)
        {
            Procent = Mathf.Clamp(procent, MIN, MAX);
            if (zapis != null) zapis.value = Procent;
        }

        internal static void ZmienStrefe(int i, int v) { Strefa[i] = Mathf.Clamp(v, MIN, MAX); if (zapisStrefa[i] != null) zapisStrefa[i].value = Strefa[i]; }
    }

    public sealed class Pilnowanie : ThreadingExtensionBase
    {
        const int CO_ILE = 64;   // gra zmienia mnożnik raz na 4096 klatek
        static readonly FieldInfo pole = typeof(EconomyManager).GetField("m_taxMultiplier", BindingFlags.Instance | BindingFlags.NonPublic);
        int licznik;
        internal static volatile bool OznaczTeraz;
        int zgloszone = -1;
        bool blad;

        public override void OnUpdate(float realTimeDelta, float simulationTimeDelta) { Okienko.Odswiez(); Blokada.Odswiez(); }

        // Wątek symulacji, przed krokiem – wtedy nikt inny nie nalicza podatków.
        public override void OnBeforeSimulationFrame()
        {
            if (!blad && licznik % 4096 == 2048) Zawieszone.Sprzataj();   // ~1 min gry przy ×1
#if DIAG
            if (!blad && licznik % 4096 == 3072) Wyprowadzki.Loguj();
#endif
            if (blad || licznik++ % CO_ILE != 0 && !OznaczTeraz) return;
            OznaczTeraz = false;
            try
            {
                if (pole == null) throw new MissingFieldException("EconomyManager.m_taxMultiplier");
                if ((Singleton<ToolManager>.instance.m_properties.m_mode & ItemClass.Availability.Game) == 0) return;   // edytory
                var em = Singleton<EconomyManager>.instance;
                Dzielnice.Oznacz();
                int jest = (int)pole.GetValue(em);
                int procent = Ustawienia.Procent, ma = procent * 100;
                if (jest != ma) pole.SetValue(em, ma);
                if (zgloszone != procent) { zgloszone = procent; Debug.Log("[Podatki] mnożnik podatków: " + jest / 100f + "% → " + procent + "%"); }
            }
            catch (Exception e) { blad = true; Debug.LogError("[Podatki] mod nie działa w tej wersji gry: " + e); }
        }
    }
}
