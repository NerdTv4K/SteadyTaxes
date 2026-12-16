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
        sealed class Poziom { internal UISlider suwak; internal UILabel procent; internal int stawka = -1; }
        sealed class Karta
        {
            internal ItemClass.Service usluga; internal ItemClass.SubService rodzaj; internal int strefa;
            internal TaxesItem gra; internal UISlider glowny; internal UILabel procent; internal string napis; internal Poziom[] poziomy;
        }

        const float KartaW = 528f, KartaH = 168f;
        static readonly Color32 Dobrze = new Color32(206, 248, 0, 255), ZaDuzo = new Color32(255, 96, 64, 255), Jasny = new Color32(235, 240, 245, 255), Opis = new Color32(190, 200, 210, 255);
        static EconomyPanel panel; static Karta[] karty; static bool cicho, blad, otwarte;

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
                foreach (var k in karty) Pokaz(k);
            }
            catch (Exception e) { blad = true; Debug.LogError("[Podatki] okienko podatków: " + e); }
        }

        // Najwyższa stawka, przy której budynek jeszcze się nie skarży (progi z SimulationStepActive klas *BuildingAI).
        internal static int BezSkarg(int strefa, ItemClass.SubService rodzaj, int poziom)
        {
            int wysokie = rodzaj == ItemClass.SubService.ResidentialHigh && !blokiEko || rodzaj == ItemClass.SubService.CommercialHigh ? 1 : 0;
            return 14 + wysokie - Przepisy(strefa, rodzaj) - (strefa == 0 ? (int)Citizen.GetWealthLevel((ItemClass.Level)poziom) : poziom);
        }

        // Ekologiczne i zwarte bloki skarżą się o 1% wcześniej niż zwykłe, a przepisy „podnieś/obniż podatki” dodają lub odejmują 2% w dzielnicy albo w całym mieście. Sprawdzane przy otwarciu okienka.
        static bool blokiEko; static readonly List<DistrictPolicies.Taxation> przepisy = new List<DistrictPolicies.Taxation>();
        // Ile najwięcej przepisy doliczają do tej strefy w którejkolwiek dzielnicy: 2, 0 albo −2 (gdy obniżka obowiązuje wszędzie).
        static int Przepisy(int strefa, ItemClass.SubService rodzaj)
        {
            DistrictPolicies.Taxation wiecej, mniej;
            if (rodzaj == ItemClass.SubService.ResidentialLow) { wiecej = DistrictPolicies.Taxation.TaxRaiseResLow; mniej = DistrictPolicies.Taxation.TaxLowerResLow; }
            else if (rodzaj == ItemClass.SubService.ResidentialHigh) { wiecej = DistrictPolicies.Taxation.TaxRaiseResHigh; mniej = DistrictPolicies.Taxation.TaxLowerResHigh; }
            else if (rodzaj == ItemClass.SubService.CommercialLow) { wiecej = DistrictPolicies.Taxation.TaxRaiseComLow; mniej = DistrictPolicies.Taxation.TaxLowerComLow; }
            else if (rodzaj == ItemClass.SubService.CommercialHigh) { wiecej = DistrictPolicies.Taxation.TaxRaiseComHigh; mniej = DistrictPolicies.Taxation.TaxLowerComHigh; }
            else if (strefa == 3) { wiecej = DistrictPolicies.Taxation.TaxRaiseOffice; mniej = DistrictPolicies.Taxation.TaxLowerOffice; }
            else return 0;   // przemysł: gra nie ma takich przepisów
            int naj = przepisy.Count == 0 ? 0 : -2;
            foreach (var p in przepisy) naj = Mathf.Max(naj, ((p & wiecej) != 0 ? 2 : 0) - ((p & mniej) != 0 ? 2 : 0));
            return naj;
        }

        static void SprawdzMiasto()
        {
            blokiEko = false; przepisy.Clear();
            foreach (var b in ColossalFramework.Singleton<BuildingManager>.instance.m_buildings.m_buffer)
            {
                if ((b.m_flags & Building.Flags.Created) == 0 || b.Info == null) continue;
                var s = b.Info.m_class.m_subService;
                if (s == ItemClass.SubService.ResidentialHighEco || s == ItemClass.SubService.ResidentialWallToWall) { blokiEko = true; break; }
            }
            foreach (var d in ColossalFramework.Singleton<DistrictManager>.instance.m_districts.m_buffer)
                if ((d.m_flags & District.Flags.Created) != 0 && !przepisy.Contains(d.m_taxationPolicies)) przepisy.Add(d.m_taxationPolicies);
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
                p.procent.textColor = s > BezSkarg(k.strefa, k.rodzaj, i) ? ZaDuzo : Dobrze;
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
            var opis = Napis(pole, .72f, Opis, Mod.T("Suwak pod zdjęciem ustawia wszystkie poziomy naraz. Czerwona liczba: podatek za wysoki, budynki będą się skarżyć.",
                                                     "The slider under the picture sets all levels at once. Red number: the tax is too high and buildings will complain."));
            opis.relativePosition = new Vector3((pole.width - opis.width) / 2f, 534f);
            karty = nowe;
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
                string podp = string.Format(Mod.T("Od {0}% budynki tego poziomu skarżą się na podatki", "From {0}% buildings of this level complain about taxes"), BezSkarg(k.strefa, k.rodzaj, i) + 1);
                p.suwak.tooltip = podp; p.procent.tooltip = podp;
                p.suwak.scrollWheelAmount = 1f;
                int poziom = i;
                if (i == 0 && specjalne)
                {
                    Napis(c, .64f, new Color32(228, 236, 240, 255), Mod.T("+ turystyka, rozrywka, eko", "+ tourism, leisure, organic")).relativePosition = new Vector3(218f, y + 10f);
                    p.suwak.tooltip = p.procent.tooltip = podp + "\n" + Mod.T("Ten suwak ustawia też podatek sklepów turystycznych, rozrywkowych i ekologicznych. Sama gra nie pozwala go zmienić.", "This slider also sets the tax for tourism, leisure and organic shops. The game itself gives you no way to change it.");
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
