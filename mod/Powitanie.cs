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

        private static string Zmiany => Mod.T("• Naprawione: liczby przy suwakach podatków mogły stanąć po błędzie w grze lub w innym modzie, choć sam podatek się zmieniał. Teraz liczba od razu idzie za suwakiem.\n• Naprawione: okno ostrzega na czas przed podatkiem za wysokim dla hoteli i sklepów turystycznych, rozrywkowych i ekologicznych w strefach o dużym zagęszczeniu. Skarżą się o 1% wcześniej niż inne sklepy.\n• Poza tym w Twoim mieście nic się nie zmienia.",
                                              "• Fixed: after an error in the game or in another mod, the numbers next to the tax sliders could stop changing, although the tax itself did change. Now the number follows the slider at once.\n• Fixed: the window now warns in time when the tax is too high for hotels and tourism, leisure and organic shops in high-density zones. They complain 1% earlier than other shops.\n• Nothing else changes in your city.");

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
