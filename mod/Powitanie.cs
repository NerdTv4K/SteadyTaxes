using System.IO;
using ColossalFramework.IO;
using NerdTVWspolne;

namespace StalePodatki
{
    // Wpis tego moda we WSPÓLNYM oknie modów NerdTV (_ModWspolne\WspolnePowitanie.cs).
    internal static class Powitanie
    {
        private static string Plik => Path.Combine(DataLocation.localApplicationData, "StalePodatki_powitanie.txt");
        private static string Zapisana { get { try { return File.Exists(Plik) ? File.ReadAllText(Plik).Trim() : null; } catch { return null; } } }

        private static string Zmiany => Mod.T("• Nowość w okienku Ekonomia → Podatki: osobny suwak podatku dla każdego poziomu budynków, więc biednym i bogatym domom albo małym i dużym firmom dasz różne podatki.\n• Osobne podatki dla każdej dzielnicy: w okienku Ekonomia → Podatki wybierz dzielnicę z listy i rusz suwak. Przepisy „+2%” i „−2%” nie są już potrzebne, więc są zablokowane.\n• Czerwona liczba oznacza, że podatek jest za wysoki i budynki będą się skarżyć. Pomarańczowa: za wysoki tylko dla części budynków, np. w dzielnicy z przepisem podnoszącym podatki.\n• Nowość w opcjach: osobny suwak wpływów dla domów, sklepów, przemysłu i biur.\n• Podatek sklepów turystycznych, rozrywkowych i ekologicznych też da się zmienić: suwak poziomu 1 w handlu o małym zagęszczeniu.\n• W Twoim mieście nic się nie zmieni, dopóki nie ruszysz suwaka.",
                                              "• New in the Economy → Taxes window: separate tax sliders for each building level, so you can tax poor and rich homes or small and big firms differently.\n• Separate taxes for every district: pick a district from the list in Economy → Taxes and move a slider. The “+2%” and “−2%” tax policies are no longer needed, so they are locked.\n• A red number shows that the tax is too high and buildings will complain. Orange: too high for some buildings only, for example in a district with a policy that raises taxes.\n• New in the options: a separate income slider for homes, shops, industry and offices.\n• The tax for tourism, leisure and organic shops can be changed too: use the level 1 slider of low density commercial.\n• Nothing changes in your city until you move a slider.");

        internal static void PokazWMenu()
        {
            var zapisana = Zapisana;
            if (zapisana == Mod.Wersja) return;
            WspolnePowitanie.Zglos(Mod.Nazwa, Mod.Wersja, zapisana != null, () => Zmiany, () => new[]
            {
                Mod.T("Im więcej masz pieniędzy i mieszkańców, tym bardziej gra po cichu obcina wpływy z podatków – nawet do 1%. Ten mod to wyłącza: zawsze dostajesz pełną kwotę, jak w nowym mieście.",
                      "The more money and residents your city has, the more the game secretly cuts your tax income – down to 1%. This mod turns that off: you always get the full amount, as in a new city."),
                Mod.T("• Twoje opłaty i wydatki zostają bez zmian, a stawki podatków zmienisz tylko wtedy, gdy sam tego chcesz.\n• W opcjach jest suwak: 100% = jak w nowym mieście, możesz ustawić mniej lub więcej.\n• Bogate, duże miasto może zarabiać wielokrotnie więcej niż dotąd.\n• Gdy wyłączysz moda, gra powoli wróci do swojego liczenia.",
                      "• Your fees and expenses stay unchanged, and tax rates change only if you want them to.\n• There is a slider in the options: 100% = as in a new city, you can set less or more.\n• Rich, big cities may earn many times more than before.\n• If you turn the mod off, the game slowly goes back to its own calculation."),
            }, () => File.WriteAllText(Plik, Mod.Wersja), Teksty);
        }

        internal static void Usun() => WspolnePowitanie.Usun();

        internal static TekstyOkna Teksty() => new TekstyOkna
        {
            Witaj = Mod.T("Witaj w {0}!", "Welcome to {0}!"),
            Zaktualizowano = Mod.T("{0} – zaktualizowano do {1}", "{0} – updated to {1}"),
            WitajWiele = Mod.T("Witaj w modach NerdTV!", "Welcome to NerdTV mods!"),
            AktualizacjeWiele = Mod.T("Mody NerdTV – co nowego", "NerdTV mods – what's new"),
            CoNowego = Mod.T("Co nowego:", "What's new:"),
            Nowy = Mod.T("nowy", "New"),
            Pozniej = Mod.T("Przypomnij później", "Remind me later"),
            NiePokazuj = Mod.T("Nie pokazuj więcej", "Don't show again"),
        };
    }
}
