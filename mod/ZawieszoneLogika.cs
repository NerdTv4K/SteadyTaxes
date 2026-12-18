namespace StalePodatki
{
    // Bez odwołań do gry – sprawdzane testem w testy\.
    // Zdejmujemy znacznik raz. Jeśli przy następnym przebiegu znów jest, to gra dopisała go z prawdziwej przyczyny
    // (śmieci, prąd, brak pracowników…) – wtedy zostawiamy budynek w spokoju i próbujemy dopiero po PONOW przebiegach.
    internal static class ZawieszoneLogika
    {
        internal const int PONOW = 10;   // przebiegów, ~10 min gry przy ×1

        // ostatnio = numer przebiegu, w którym ostatnio zdjęliśmy znacznik z tego budynku (0 = nigdy albo znacznik zniknął w międzyczasie).
        internal static bool Zdejmij(int ostatnio, int przebieg) => ostatnio == 0 || przebieg - ostatnio >= PONOW;
    }
}
