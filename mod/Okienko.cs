using System;
using System.Collections.Generic;
using ColossalFramework.UI;
using UnityEngine;

namespace StalePodatki
{
    // Okienko podatków gry (Ekonomia → Podatki): sześć kart zostaje, każda dostaje nazwę strefy i osobny suwak dla każdego poziomu budynku.
    // Stawki na poziom gra ma od zawsze (EconomyManager.m_taxRates) i sama zapisuje je w mieście – mod niczego nie dopisuje do zapisu.
    internal static class Okienko
    {
        sealed class Poziom { internal UISlider suwak; internal UILabel procent; internal int stawka = -1; internal bool czesc; internal string dopisek = ""; }
        sealed class Karta
        {
            internal ItemClass.Service usluga; internal ItemClass.SubService rodzaj; internal int strefa;
            internal TaxesItem gra; internal UISlider glowny; internal UILabel procent; internal string napis; internal Poziom[] poziomy;
        }

        const float KartaW = 528f, KartaH = 168f;
        static readonly Color32 Dobrze = new Color32(206, 248, 0, 255), ZaDuzo = new Color32(255, 96, 64, 255), Czesc = new Color32(255, 178, 40, 255), Jasny = new Color32(235, 240, 245, 255), Opis = new Color32(190, 200, 210, 255);
        static EconomyPanel panel; static Karta[] karty; static UILabel dol; static bool cicho, blad, otwarte, dolCzesc;
        internal static UIDropDown lista; static UIButton jakMiasto; static int dzielnica; static readonly List<int> numery = new List<int>(); static string dolTekst;

        // Wątek okna gry, co klatkę; poza otwartą zakładką „Podatki” to jedno porównanie.
        internal static void Odswiez()
        {
            // Nowe miasto = nowe okienko: błąd z poprzedniego nie może wyłączyć odświeżania do końca gry.
            if (panel == null) { blad = cicho = otwarte = false; karty = null; }
            if (blad) return;
            try
            {
                if (panel == null) { panel = ToolsModifierControl.economyPanel; if (panel == null) return; }
                if (!panel.isTaxesOpen) { if (otwarte) { otwarte = false; PokazWybor(false); } return; }
                if (karty == null) Zbuduj();
                if (!otwarte) { otwarte = true; SprawdzMiasto(); PokazWybor(Dzielnice.Dziala); Wybierz(0); }
                bool czesc = false;
                foreach (var k in karty) { Pokaz(k); foreach (var p in k.poziomy) czesc |= p.czesc; }
                dolCzesc = czesc; OpisNaDole();
                if (jakMiasto != null)
                {
                    jakMiasto.isVisible = dzielnica > 0 && Dzielnice.Stawki[dzielnica] != null;
                    // Nowy element dostaje położenie ze wzoru gry dopiero po kilku klatkach i skakał w róg okienka.
                    Przypnij(lista, 766f); Przypnij(jakMiasto, 984f);
                }
            }
            catch (Exception e) { blad = true; Debug.LogError("[Steady Taxes] okienko podatków: " + e); }
        }

        // Najwyższa stawka, przy której zwykłe budynki w mieście jeszcze się nie skarżą (progi z SimulationStepActive klas *BuildingAI).
        static int BezSkarg(Karta k, int poziom, int dzielnica)
        {
            int wysokie = k.rodzaj == ItemClass.SubService.ResidentialHigh || k.rodzaj == ItemClass.SubService.CommercialHigh ? 1 : 0;
            return 14 + wysokie - Przepis(k, dzielnica) - (k.strefa == 0 ? (int)Citizen.GetWealthLevel((ItemClass.Level)poziom) : poziom);
        }

        // Przepisy „podnieś/obniż podatki” w dzielnicy: +2, 0 albo −2. Dzielnica 0 = reszta miasta; przepis dla całego miasta gra wpisuje do wszystkich.
        static int Przepis(Karta k, int dzielnica)
        {
            DistrictPolicies.Taxation wiecej, mniej;
            if (k.rodzaj == ItemClass.SubService.ResidentialLow) { wiecej = DistrictPolicies.Taxation.TaxRaiseResLow; mniej = DistrictPolicies.Taxation.TaxLowerResLow; }
            else if (k.rodzaj == ItemClass.SubService.ResidentialHigh) { wiecej = DistrictPolicies.Taxation.TaxRaiseResHigh; mniej = DistrictPolicies.Taxation.TaxLowerResHigh; }
            else if (k.rodzaj == ItemClass.SubService.CommercialLow) { wiecej = DistrictPolicies.Taxation.TaxRaiseComLow; mniej = DistrictPolicies.Taxation.TaxLowerComLow; }
            else if (k.rodzaj == ItemClass.SubService.CommercialHigh) { wiecej = DistrictPolicies.Taxation.TaxRaiseComHigh; mniej = DistrictPolicies.Taxation.TaxLowerComHigh; }
            else if (k.strefa == 3) { wiecej = DistrictPolicies.Taxation.TaxRaiseOffice; mniej = DistrictPolicies.Taxation.TaxLowerOffice; }
            else return 0;   // przemysł: gra nie ma takich przepisów
            var p = ColossalFramework.Singleton<DistrictManager>.instance.m_districts.m_buffer[dzielnica].m_taxationPolicies;
            return ((p & wiecej) != 0 ? 2 : 0) - ((p & mniej) != 0 ? 2 : 0);
        }

        // Ekologiczne i zwarte bloki nie mają premii +1 zwykłych bloków. Dzielnice, w których stoją, sprawdzane przy otwarciu okienka.
        // Sklepy turystyczne, rozrywkowe i eko w strefie o dużym zagęszczeniu płacą stawkę dużego handlu, poziom 1, ale bez jego premii +1 (CommercialBuildingAI.GetTaxRate i SimulationStepActive).
        static bool[] ekoBloki = new bool[0], sklepyWysokieSpec = new bool[0];
        static void SprawdzMiasto()
        {
            var dm = ColossalFramework.Singleton<DistrictManager>.instance;
            ekoBloki = new bool[dm.m_districts.m_buffer.Length]; sklepyWysokieSpec = new bool[ekoBloki.Length];
            foreach (var b in ColossalFramework.Singleton<BuildingManager>.instance.m_buildings.m_buffer)
            {
                if ((b.m_flags & Building.Flags.Created) == 0 || b.Info == null) continue;
                var s = b.Info.m_class.m_subService;
                if (s == ItemClass.SubService.ResidentialHighEco || s == ItemClass.SubService.ResidentialWallToWall) ekoBloki[dm.GetDistrict(b.m_position)] = true;
                else if (Specjalny(s) && (b.m_flags & Building.Flags.HighDensity) != 0) sklepyWysokieSpec[dm.GetDistrict(b.m_position)] = true;
            }
        }

        // Czerwona: za wysoki w mieście. Pomarańczowa: tylko w dzielnicy z przepisem albo tylko dla bloków, które skarżą się wcześniej.
        static void Ocen(Karta k, Poziom p, int poziom)
        {
            if (dzielnica > 0) { OcenDzielnice(k, p, poziom); return; }
            int prog = BezSkarg(k, poziom, 0);
            string powod = null;
            if (p.stawka <= prog)
            {
                var dm = ColossalFramework.Singleton<DistrictManager>.instance;
                string nazwy = null; int ile = 0; bool eko = false;
                for (int d = 0; d < ekoBloki.Length; d++)
                {
                    if ((dm.m_districts.m_buffer[d].m_flags & District.Flags.Created) == 0) continue;
                    if (d > 0 && Dzielnice.Dziala && Dzielnice.Wlasna(d, k.usluga, Podstrefy(k, poziom)[0], poziom) >= 0) continue;   // ma własne stawki, suwak miasta jej nie dotyczy
                    int tu = BezSkarg(k, poziom, d), ekoTu = Wczesniej(k, poziom, d) ? 1 : 0;
                    if (p.stawka <= tu - ekoTu) continue;
                    if (tu >= prog) eko = true;
                    else if (++ile <= 3) nazwy = (nazwy == null ? "" : nazwy + ", ") + dm.GetDistrictName(d);
                }
                if (nazwy != null) powod = string.Format(Mod.T("Za wysoki w dzielnicy z przepisem podnoszącym podatki o 2%: {0}", "Too high in a district with the policy that raises taxes by 2%: {0}"), nazwy + (ile > 3 ? ", …" : ""));
                if (eko) powod = (powod == null ? "" : powod + "\n") + Powod(k);
            }
            p.czesc = powod != null;
            p.procent.textColor = p.stawka > prog ? ZaDuzo : p.czesc ? Czesc : Dobrze;
            p.suwak.tooltip = p.procent.tooltip = (powod == null ? "" : powod + "\n") + string.Format(Mod.T("Od {0}% budynki tego poziomu skarżą się na podatki", "From {0}% buildings of this level complain about taxes"), prog + 1) + p.dopisek;
        }

        internal static bool Specjalny(ItemClass.SubService s) => s == ItemClass.SubService.CommercialTourist || s == ItemClass.SubService.CommercialLeisure || s == ItemClass.SubService.CommercialEco;
        // Czy w dzielnicy stoją budynki tego suwaka, które skarżą się o 1% wcześniej niż reszta.
        static bool Wczesniej(Karta k, int poziom, int d) => Wczesniej(k.rodzaj, poziom, ekoBloki[d], sklepyWysokieSpec[d]);
        internal static bool Wczesniej(ItemClass.SubService rodzaj, int poziom, bool eko, bool sklepySpec) =>
            rodzaj == ItemClass.SubService.ResidentialHigh ? eko : rodzaj == ItemClass.SubService.CommercialHigh && poziom == 0 && sklepySpec;
        static string Powod(Karta k) => k.rodzaj == ItemClass.SubService.ResidentialHigh ? Eko() : Mod.T("Za wysoki dla hoteli i sklepów turystycznych, rozrywkowych i ekologicznych w tej strefie. Skarżą się o 1% wcześniej niż zwykłe sklepy.", "Too high for hotels and tourism, leisure and organic shops in this zone. They complain 1% earlier than normal shops.");
        static string Eko() => Mod.T("Za wysoki dla bloków ekologicznych i zwartej zabudowy. Skarżą się o 1% wcześniej niż zwykłe bloki.", "Too high for self-sufficient and wall-to-wall buildings. They complain 1% earlier than normal high-density homes.");

        // Stawki wybranej dzielnicy pokazujemy razem z przepisem, jeśli jakiś jeszcze działa, więc próg jest bez niego.
        static void OcenDzielnice(Karta k, Poziom p, int poziom)
        {
            int prog = BezSkarg(k, poziom, dzielnica) + Przepis(k, dzielnica);
            p.czesc = p.stawka == prog && Wczesniej(k, poziom, dzielnica);
            p.procent.textColor = p.stawka > prog ? ZaDuzo : p.czesc ? Czesc : Dobrze;
            p.suwak.tooltip = p.procent.tooltip = (p.czesc ? Powod(k) + "\n" : "") + string.Format(Mod.T("Od {0}% budynki tego poziomu skarżą się na podatki", "From {0}% buildings of this level complain about taxes"), prog + 1) + p.dopisek;
        }

        // Rodzaje budynków, które ustawia jedna karta okienka – tak samo jak EconomyPanel.SetTaxRate, plus sklepy wyspecjalizowane.
        static ItemClass.SubService[] Podstrefy(Karta k, int poziom)
        {
            if (k.strefa == 2) return przemysl;
            if (k.strefa == 3) return biura;
            if (k.rodzaj == ItemClass.SubService.ResidentialLow) return domkiNiskie;
            if (k.rodzaj == ItemClass.SubService.ResidentialHigh) return bloki;
            return k.rodzaj == ItemClass.SubService.CommercialHigh ? sklepyWysokie : poziom == 0 ? sklepyNiskie1 : sklepyNiskie;
        }
        static readonly ItemClass.SubService[]
            domkiNiskie = { ItemClass.SubService.ResidentialLow, ItemClass.SubService.ResidentialLowEco },
            bloki = { ItemClass.SubService.ResidentialHigh, ItemClass.SubService.ResidentialHighEco, ItemClass.SubService.ResidentialWallToWall },
            sklepyNiskie = { ItemClass.SubService.CommercialLow },
            sklepyNiskie1 = { ItemClass.SubService.CommercialLow, ItemClass.SubService.CommercialTourist, ItemClass.SubService.CommercialLeisure, ItemClass.SubService.CommercialEco },
            sklepyWysokie = { ItemClass.SubService.CommercialHigh, ItemClass.SubService.CommercialWallToWall },
            przemysl = { ItemClass.SubService.IndustrialGeneric, ItemClass.SubService.IndustrialForestry, ItemClass.SubService.IndustrialFarming, ItemClass.SubService.IndustrialOil, ItemClass.SubService.IndustrialOre },
            biura = { ItemClass.SubService.OfficeGeneric, ItemClass.SubService.OfficeHightech, ItemClass.SubService.OfficeWallToWall, ItemClass.SubService.OfficeFinancial };

        static int Stawka(Karta k, int poziom)
        {
            int s = (int)panel.GetTaxRate(k.usluga, k.rodzaj, (ItemClass.Level)poziom);
            if (dzielnica == 0) return s;
            int w = Dzielnice.Wlasna(dzielnica, k.usluga, Podstrefy(k, poziom)[0], poziom);
            return w >= 0 ? w : Mathf.Clamp(s + Przepis(k, dzielnica), 0, 100);
        }

        // Suwak ruszony przez gracza: w całym mieście albo tylko w wybranej dzielnicy.
        static void Zmien(Karta k, int poziom, float v)
        {
            if (dzielnica == 0)
            {
                panel.SetTaxRate(k.usluga, k.rodzaj, (ItemClass.Level)poziom, v);
                if (poziom == 0 && k.rodzaj == ItemClass.SubService.CommercialLow) Specjalne((int)v);
                return;
            }
            foreach (var p in Podstrefy(k, poziom)) Dzielnice.Ustaw(dzielnica, k.usluga, p, poziom, (int)v);
            Pilnowanie.OznaczTeraz = true;
        }

        sealed class WgNazwy : IComparer<int>
        {
            public int Compare(int a, int b) { var dm = ColossalFramework.Singleton<DistrictManager>.instance; return string.Compare(dm.GetDistrictName(a), dm.GetDistrictName(b), StringComparison.CurrentCultureIgnoreCase); }
        }

        static string Krotko(string n) { n = (n ?? "").Trim(); return n.Length > 24 ? n.Substring(0, 23).TrimEnd() + "…" : n; }
        static void Przypnij(UIComponent c, float x) { var ma = new Vector3(x, 50f); if ((c.relativePosition - ma).sqrMagnitude > 1f) c.relativePosition = ma; }

        static void PokazWybor(bool tak) { if (lista != null) { lista.isVisible = tak; if (!tak) jakMiasto.isVisible = false; } }

        static void Wybierz(int d)
        {
            dzielnica = d;
            var dm = ColossalFramework.Singleton<DistrictManager>.instance;
            numery.Clear(); numery.Add(0);
            for (int i = 1; i < dm.m_districts.m_buffer.Length; i++) if ((dm.m_districts.m_buffer[i].m_flags & District.Flags.Created) != 0) numery.Add(i);
            if (numery.Count > 2) numery.Sort(1, numery.Count - 1, new WgNazwy());
            if (lista != null)
            {
                var nazwy = new string[numery.Count];
                for (int i = 0; i < nazwy.Length; i++) nazwy[i] = i == 0 ? Mod.T("Całe miasto", "Whole city") : Krotko(dm.GetDistrictName(numery[i])) + (Dzielnice.Stawki[numery[i]] != null ? " *" : "");
                cicho = true; try { lista.items = nazwy; lista.selectedIndex = Mathf.Max(0, numery.IndexOf(d)); } finally { cicho = false; }
            }
            foreach (var k in karty) foreach (var p in k.poziomy) p.stawka = -1;
        }

        static void ZbudujWybor()
        {
            if (lista != null) return;
            var wzor = (UIPanel)panel.component.AttachUIComponent(UITemplateManager.GetAsGameObject("OptionsDropdownTemplate"));
            lista = wzor.Find<UIDropDown>("Dropdown");
            panel.component.AttachUIComponent(lista.gameObject);
            UnityEngine.Object.Destroy(wzor.gameObject);
            lista.name = "NerdTVDzielnica";
            lista.textScale = .8f; lista.itemHeight = 24; lista.listHeight = 480;
            Ustaw(lista, 766f, 50f, 212f, 30f);
            lista.textFieldPadding = new RectOffset(10, 24, 9, 0); lista.itemPadding = new RectOffset(10, 4, 4, 0);
            lista.tooltip = Mod.T("Wybierz dzielnicę, żeby dać jej własne podatki. Gwiazdka: dzielnica ma już własne stawki.", "Pick a district to give it its own taxes. Asterisk: the district already has its own rates.");
            lista.eventSelectedIndexChanged += (x, i) => { if (!cicho && i >= 0 && i < numery.Count) Wybierz(numery[i]); };
            jakMiasto = panel.component.AddUIComponent<UIButton>();
            jakMiasto.normalBgSprite = "ButtonMenu"; jakMiasto.hoveredBgSprite = "ButtonMenuHovered"; jakMiasto.pressedBgSprite = "ButtonMenuPressed";
            jakMiasto.textScale = .72f; jakMiasto.textPadding = new RectOffset(4, 4, 5, 0); jakMiasto.wordWrap = true; jakMiasto.textHorizontalAlignment = UIHorizontalAlignment.Center; jakMiasto.textVerticalAlignment = UIVerticalAlignment.Middle;
            jakMiasto.text = Mod.T("Jak w mieście", "Same as city");
            jakMiasto.tooltip = Mod.T("Usuwa własne stawki tej dzielnicy. Znowu płaci tyle, co całe miasto.", "Removes this district's own rates. It pays the same as the whole city again.");
            Ustaw(jakMiasto, 984f, 50f, 146f, 30f);
            jakMiasto.eventClick += (x, e) => { int d = dzielnica; if (d > 0) { Dzielnice.Stawki[d] = null; Pilnowanie.OznaczTeraz = true; Wybierz(d); } };
        }

        // Od razu po ruszeniu suwaka, bez czekania na Odswiez: tamto idzie z pętli gry i staje, gdy wysypie się inny mod albo nasze okienko.
        static void PoZmianie(Karta k)
        {
            k.napis = null;
            try { Pokaz(k); } catch (Exception e) { Debug.LogError("[Steady Taxes] suwak podatku: " + e); }
        }

        // Nasza zmiana suwaka, nie gracza. finally: po wyjątku suwaki dalej reagują.
        static void UstawCicho(UISlider s, float v) { bool bylo = cicho; cicho = true; try { s.value = v; } finally { cicho = bylo; } }

        static void Pokaz(Karta k)
        {
            int min = 100, max = 0;
            for (int i = 0; i < k.poziomy.Length; i++)
            {
                var p = k.poziomy[i];
                int s = Stawka(k, i);
                min = Mathf.Min(min, s); max = Mathf.Max(max, s);
                if (s == p.stawka) continue;
                p.stawka = s;
                p.procent.text = s.ToString();
                UstawCicho(p.suwak, s);
                Ocen(k, p, i);
            }
            string n = min == max ? min.ToString() : min + "–" + max;
            if (n != k.napis) { k.napis = n; k.procent.text = n; UstawCicho(k.glowny, k.poziomy[0].stawka); }
        }

        static void Zbuduj()
        {
            var pole = panel.component.Find<UIPanel>("TaxesItemContainer");
            var karty_ = pole.GetComponentsInChildren<TaxesItem>(true);
            if (karty_.Length != 6) throw new InvalidOperationException("kart: " + karty_.Length);
            pole.autoLayout = false;
            pole.anchor = UIAnchorStyle.Top | UIAnchorStyle.Left;
            pole.size = new Vector2(pole.parent.width, 556f);
            pole.relativePosition = Vector3.zero;
            float lewo = (pole.width - 2f * KartaW - 18f) / 2f;
            var nowe = new Karta[6];
            for (int i = 0; i < 6; i++) nowe[i] = Przebuduj(karty_[i], lewo);
            dol = Napis(pole, .72f, Opis, ""); dolTekst = null; dolCzesc = false; OpisNaDole();
            karty = nowe;
            if (Dzielnice.Dziala) ZbudujWybor();
        }

        static void OpisNaDole()
        {
            string n = dolCzesc ? Mod.T("Pomarańczowa liczba: podatek za wysoki tylko dla części budynków. Najedź na nią myszą, a zobaczysz dlaczego.", "Orange number: the tax is too high for some buildings only. Point at it with the mouse to see why.")
                : dzielnica > 0 ? string.Format(Dzielnice.Stawki[dzielnica] == null ? Mod.T("{0}: płaci tyle, co całe miasto. Rusz suwak, a dostanie własny podatek.", "{0}: pays the same as the whole city. Move a slider to give it its own tax.")
                    : Mod.T("{0}: ma własne podatki. Suwaki całego miasta już ich nie zmieniają.", "{0}: has its own taxes. The whole-city sliders no longer change them."), ColossalFramework.Singleton<DistrictManager>.instance.GetDistrictName(dzielnica).Trim())
                : Mod.T("Suwak pod zdjęciem ustawia wszystkie poziomy naraz. Czerwona liczba: podatek za wysoki, budynki będą się skarżyć.", "The slider under the picture sets all levels at once. Red number: the tax is too high and buildings will complain.");
            if (n == dolTekst) return;
            dolTekst = dol.text = n;
            dol.textColor = dolCzesc ? Czesc : Opis;
            dol.relativePosition = new Vector3((dol.parent.width - dol.width) / 2f, 534f);
        }

        static Karta Przebuduj(TaxesItem item, float lewo)
        {
            var c = item.component;
            var k = new Karta { gra = item, glowny = c.Find<UISlider>("Slider"), procent = c.Find<UILabel>("Percentage") };
            int nr;
            switch (c.name)
            {
                case "ResidentialLow": nr = 0; k.usluga = ItemClass.Service.Residential; k.rodzaj = ItemClass.SubService.ResidentialLow; break;
                case "ResidentialHigh": nr = 1; k.usluga = ItemClass.Service.Residential; k.rodzaj = ItemClass.SubService.ResidentialHigh; break;
                case "CommercialLow": nr = 2; k.usluga = ItemClass.Service.Commercial; k.rodzaj = ItemClass.SubService.CommercialLow; break;
                case "CommercialHigh": nr = 3; k.usluga = ItemClass.Service.Commercial; k.rodzaj = ItemClass.SubService.CommercialHigh; break;
                case "Industrial": nr = 4; k.usluga = ItemClass.Service.Industrial; k.rodzaj = ItemClass.SubService.None; break;
                case "Office": nr = 5; k.usluga = ItemClass.Service.Office; k.rodzaj = ItemClass.SubService.None; break;
                default: throw new InvalidOperationException("nieznana karta " + c.name);
            }
            k.strefa = nr < 2 ? 0 : nr < 4 ? 1 : nr - 2;
            c.anchor = UIAnchorStyle.Top | UIAnchorStyle.Left;
            c.size = new Vector2(KartaW, KartaH);
            c.relativePosition = new Vector3(lewo + nr % 2 * (KartaW + 18f), 8f + nr / 2 * (KartaH + 6f));

            Ustaw(c.Find<UISprite>("Icon"), 6f, 5f, 43f, 36f);
            Ustaw(c.Find<UISprite>("Sprite"), 12f, 46f, 188f, 45f);
            // Długie nazwy („Rejon mieszkalny o małym zagęszczeniu”) w dwóch wierszach, krótkie większą czcionką; zawsze na środku wysokości ikony.
            var tytul = Napis(c, .9f, Jasny, c.tooltip);
            if (tytul.width > 155f)
            {
                tytul.textScale = .72f;
                tytul.autoSize = false; tytul.wordWrap = true; tytul.autoHeight = true; tytul.width = 158f;
                tytul.text = c.tooltip;
            }
            tytul.relativePosition = new Vector3(54f, 24f - tytul.height / 2f);
            Napis(c, .72f, Jasny, Mod.T("Wszystkie poziomy", "All levels")).relativePosition = new Vector3(12f, 104f);

            int ile = k.strefa == 0 ? 5 : 3;
            k.poziomy = new Poziom[ile];
            bool specjalne = k.rodzaj == ItemClass.SubService.CommercialLow || k.rodzaj == ItemClass.SubService.CommercialHigh;
            float odstep = ile == 5 ? 30f : 44f, gora = (KartaH - odstep * ile) / 2f;
            for (int i = 0; i < ile; i++)
            {
                float y = gora + odstep * i + odstep / 2f;
                var p = new Poziom { suwak = Kopia(c, k.glowny), procent = Kopia(c, k.procent) };
                var l = Napis(c, .72f, Jasny, Nazwa(k.strefa, i));
                if (l.width > 146f) l.textScale = .72f * 146f / l.width;
                l.relativePosition = new Vector3(218f, y - l.height / 2f + 1f);
                Ustaw(p.suwak, 368f, y - 9f, 112f, 18f);
                Ustaw(p.procent, 484f, y - 7.5f, 36f, 15f);
                p.procent.isInteractive = true;
                p.suwak.scrollWheelAmount = 1f;
                int poziom = i;
                if (i == 0 && specjalne)
                {
                    Napis(c, .64f, new Color32(228, 236, 240, 255), Mod.T("+ turystyka, rozrywka, eko", "+ tourism, leisure, organic")).relativePosition = new Vector3(218f, y + 10f);
                    p.dopisek = "\n" + (k.rodzaj == ItemClass.SubService.CommercialHigh
                        ? Mod.T("Ten suwak ustawia też podatek hoteli i sklepów turystycznych, rozrywkowych i ekologicznych w strefie o dużym zagęszczeniu.", "This slider also sets the tax for hotels and tourism, leisure and organic shops in high-density zones.")
                        : Mod.T("Ten suwak ustawia też podatek sklepów turystycznych, rozrywkowych i ekologicznych w strefie o małym zagęszczeniu.", "This slider also sets the tax for tourism, leisure and organic shops in low-density zones."));
                }
                p.suwak.eventValueChanged += (x, v) =>
                {
                    if (cicho) return;
                    Zmien(k, poziom, v);
                    PoZmianie(k);
                };
                k.poziomy[i] = p;
            }
            // Suwak gry zmienia zawsze całe miasto, więc na jego miejscu stoi nasza kopia, a oryginał jest ukryty.
            var glowny = Kopia(c, k.glowny); var procent = Kopia(c, k.procent);
            k.glowny.isVisible = false; k.procent.isVisible = false;
            k.glowny = glowny; k.procent = procent; glowny.scrollWheelAmount = 1f;
            Ustaw(glowny, 12f, 124f, 132f, 18f);
            Ustaw(procent, 150f, 125f, 52f, 15f);
            glowny.eventValueChanged += (x, v) =>
            {
                if (cicho) return;
                for (int i = 0; i < ile; i++) Zmien(k, i, v);
                PoZmianie(k);
            };
            return k;
        }

        // Sklepy turystyczne, rozrywkowe i ekologiczne mają jeden poziom i własną stawkę, której okienko gry nigdy nie zmienia (zostaje 9%).
        static void Specjalne(int stawka)
        {
            var em = ColossalFramework.Singleton<EconomyManager>.instance;
            em.SetTaxRate(ItemClass.Service.Commercial, ItemClass.SubService.CommercialTourist, ItemClass.Level.None, stawka);
            em.SetTaxRate(ItemClass.Service.Commercial, ItemClass.SubService.CommercialLeisure, ItemClass.Level.None, stawka);
            em.SetTaxRate(ItemClass.Service.Commercial, ItemClass.SubService.CommercialEco, ItemClass.Level.None, stawka);
        }

        static string Nazwa(int strefa, int poziom)
        {
            string kto = strefa == 0
                ? poziom == 0 ? Mod.T("biedni", "poor") : poziom < 3 ? Mod.T("średni", "middle class") : Mod.T("bogaci", "rich")
                : poziom == 0 ? Mod.T("małe firmy", "small firms") : poziom == 1 ? Mod.T("średnie firmy", "medium firms") : Mod.T("duże firmy", "big firms");
            return string.Format(Mod.T("Poziom {0}: {1}", "Level {0}: {1}"), poziom + 1, kto);
        }

        static void Ustaw(UIComponent c, float x, float y, float w, float h)
        {
            c.anchor = UIAnchorStyle.Top | UIAnchorStyle.Left;
            c.size = new Vector2(w, h);
            c.relativePosition = new Vector3(x, y);
        }

        static T Kopia<T>(UIComponent rodzic, T wzor) where T : UIComponent
        {
            var go = UnityEngine.Object.Instantiate(wzor.gameObject);
            go.name = "NerdTV" + wzor.name;
            return (T)rodzic.AttachUIComponent(go);
        }

        static UILabel Napis(UIComponent rodzic, float skala, Color32 kolor, string tekst)
        {
            var l = rodzic.AddUIComponent<UILabel>();
            l.autoSize = true; l.textScale = skala; l.textColor = kolor; l.isInteractive = false; l.text = tekst;
            return l;
        }
    }
}
