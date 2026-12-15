using System.IO;
using ColossalFramework.IO;
using NerdTVWspolne;

namespace StalePodatki
{
    // Wpis tego moda we WSPÓLNYM oknie modów NerdTV (shared/WspolnePowitanie.cs).
    internal static class Powitanie
    {
        private static string Plik => Path.Combine(DataLocation.localApplicationData, "StalePodatki_powitanie.txt");
        private static string Zapisana { get { try { return File.Exists(Plik) ? File.ReadAllText(Plik).Trim() : null; } catch { return null; } } }

        private static string Zmiany => "";

        internal static void PokazWMenu()
        {
            var zapisana = Zapisana;
            if (zapisana == Mod.Wersja) return;
            WspolnePowitanie.Zglos(Mod.Nazwa, Mod.Wersja, zapisana != null, () => Zmiany, () => new[]
            {
                Mod.T("Im więcej masz pieniędzy i mieszkańców, tym bardziej gra po cichu obcina wpływy z podatków – nawet do 1%. Ten mod to wyłącza: zawsze dostajesz pełną kwotę, jak w nowym mieście.",
                      "The more money and residents your city has, the more the game secretly cuts your tax income – down to 1%. This mod turns that off: you always get the full amount, as in a new city."),
                Mod.T("• Twoje stawki podatków, opłaty i wydatki zostają bez zmian.\n• W opcjach jest suwak: 100% = jak w nowym mieście, możesz ustawić mniej lub więcej.\n• Bogate, duże miasto może zarabiać wielokrotnie więcej niż dotąd.\n• Gdy wyłączysz moda, gra powoli wróci do swojego liczenia.",
                      "• Your tax rates, fees and expenses stay unchanged.\n• There is a slider in the options: 100% = as in a new city, you can set less or more.\n• Rich, big cities may earn many times more than before.\n• If you turn the mod off, the game slowly goes back to its own calculation."),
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
