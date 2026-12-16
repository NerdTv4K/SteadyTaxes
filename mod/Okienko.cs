using System;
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

        // Wątek okna gry, co klatkę; poza otwartą zakładką „Podatki” to jedno porównanie.
        internal static void Odswiez()
        {
            if (blad) return;
            try
            {
                if (panel == null) { karty = null; panel = ToolsModifierControl.economyPanel; if (panel == null) return; }
                if (!panel.isTaxesOpen) { otwarte = false; return; }
                if (karty == null) Zbuduj();
                if (!otwarte) { otwarte = true; SprawdzMiasto(); foreach (var k in karty) foreach (var p in k.poziomy) p.stawka = -1; }
                bool czesc = false;
                foreach (var k in karty) { Pokaz(k); foreach (var p in k.poziomy) czesc |= p.czesc; }
                if (czesc != dolCzesc) { dolCzesc = czesc; OpisNaDole(); }
            }
            catch (Exception e) { blad = true; Debug.LogError("[Podatki] okienko podatków: " + e); }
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
        static bool[] ekoBloki = new bool[0];
        static void SprawdzMiasto()
        {
            var dm = ColossalFramework.Singleton<DistrictManager>.instance;
            ekoBloki = new bool[dm.m_districts.m_buffer.Length];
            foreach (var b in ColossalFramework.Singleton<BuildingManager>.instance.m_buildings.m_buffer)
            {
                if ((b.m_flags & Building.Flags.Created) == 0 || b.Info == null) continue;
                var s = b.Info.m_class.m_subService;
                if (s == ItemClass.SubService.ResidentialHighEco || s == ItemClass.SubService.ResidentialWallToWall) ekoBloki[dm.GetDistrict(b.m_position)] = true;
            }
        }

        // Czerwona: za wysoki w mieście. Pomarańczowa: tylko w dzielnicy z przepisem albo tylko dla bloków, które skarżą się wcześniej.
        static void Ocen(Karta k, Poziom p, int poziom)
        {
            int prog = BezSkarg(k, poziom, 0);
            string powod = null;
            if (p.stawka <= prog)
            {
                var dm = ColossalFramework.Singleton<DistrictManager>.instance;
                string nazwy = null; int ile = 0; bool eko = false;
                for (int d = 0; d < ekoBloki.Length; d++)
                {
                    if ((dm.m_districts.m_buffer[d].m_flags & District.Flags.Created) == 0) continue;
                    int tu = BezSkarg(k, poziom, d), ekoTu = k.rodzaj == ItemClass.SubService.ResidentialHigh && ekoBloki[d] ? 1 : 0;
                    if (p.stawka <= tu - ekoTu) continue;
                    if (tu >= prog) eko = true;
                    else if (++ile <= 3) nazwy = (nazwy == null ? "" : nazwy + ", ") + dm.GetDistrictName(d);
                }
                if (nazwy != null) powod = string.Format(Mod.T("Za wysoki w dzielnicy z przepisem podnoszącym podatki o 2%: {0}", "Too high in a district with the policy that raises taxes by 2%: {0}"), nazwy + (ile > 3 ? ", …" : ""));
                if (eko) powod = (powod == null ? "" : powod + "\n") + Mod.T("Za wysoki dla bloków ekologicznych i zwartej zabudowy. Skarżą się o 1% wcześniej niż zwykłe bloki.", "Too high for self-sufficient and wall-to-wall buildings. They complain 1% earlier than normal high-density homes.");
            }
            p.czesc = powod != null;
            p.procent.textColor = p.stawka > prog ? ZaDuzo : p.czesc ? Czesc : Dobrze;
            p.suwak.tooltip = p.procent.tooltip = (powod == null ? "" : powod + "\n") + string.Format(Mod.T("Od {0}% budynki tego poziomu skarżą się na podatki", "From {0}% buildings of this level complain about taxes"), prog + 1) + p.dopisek;
        }

        static void Pokaz(Karta k)
        {
            int min = 100, max = 0;
            for (int i = 0; i < k.poziomy.Length; i++)
            {
                var p = k.poziomy[i];
                int s = (int)panel.GetTaxRate(k.usluga, k.rodzaj, (ItemClass.Level)i);
                min = Mathf.Min(min, s); max = Mathf.Max(max, s);
                if (s == p.stawka) continue;
                p.stawka = s;
                cicho = true; p.suwak.value = s; cicho = false;
                p.procent.text = s.ToString();
                Ocen(k, p, i);
            }
            string n = min == max ? min.ToString() : min + "–" + max;
            if (n != k.napis) { k.napis = n; k.procent.text = n; }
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
            dol = Napis(pole, .72f, Opis, ""); dolCzesc = false; OpisNaDole();
            karty = nowe;
        }

        static void OpisNaDole()
        {
            dol.text = dolCzesc ? Mod.T("Pomarańczowa liczba: podatek za wysoki tylko dla części budynków. Najedź na nią myszą, a zobaczysz dlaczego.", "Orange number: the tax is too high for some buildings only. Point at it with the mouse to see why.")
                : Mod.T("Suwak pod zdjęciem ustawia wszystkie poziomy naraz. Czerwona liczba: podatek za wysoki, budynki będą się skarżyć.", "The slider under the picture sets all levels at once. Red number: the tax is too high and buildings will complain.");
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
            bool specjalne = k.rodzaj == ItemClass.SubService.CommercialLow;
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
                    p.dopisek = "\n" + Mod.T("Ten suwak ustawia też podatek sklepów turystycznych, rozrywkowych i ekologicznych. Sama gra nie pozwala go zmienić.", "This slider also sets the tax for tourism, leisure and organic shops. The game itself gives you no way to change it.");
                }
                p.suwak.eventValueChanged += (x, v) =>
                {
                    if (cicho) return;
                    panel.SetTaxRate(k.usluga, k.rodzaj, (ItemClass.Level)poziom, v);
                    if (poziom == 0 && specjalne) Specjalne((int)v);
                    if (poziom == 0) k.gra.Init(k.usluga, k.rodzaj);   // suwak gry pokazuje poziom 1
                    k.napis = null;
                };
                k.poziomy[i] = p;
            }
            // Na końcu, żeby kopie suwaków powstały z nietkniętego wzoru gry.
            Ustaw(k.glowny, 12f, 124f, 132f, 18f);
            Ustaw(k.procent, 150f, 125f, 52f, 15f);
            k.glowny.eventValueChanged += (x, v) => { k.napis = null; if (specjalne) Specjalne((int)v); };   // gra wpisuje tu jedną liczbę, my dajemy zakres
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
