using ICities;

namespace StalePodatki
{
    // Wpływy osobno dla każdej strefy. Gra pyta o to przy każdej wpłacie podatku (EconomyManager.AddPrivateIncome).
    public sealed class Wplywy : EconomyExtensionBase
    {
        public override int OnAddResource(EconomyResource resource, int amount, Service service, SubService subService, Level level)
        {
            if (resource != EconomyResource.PrivateIncome) return amount;
            int i = service == Service.Residential ? 0 : service == Service.Commercial ? 1 : service == Service.Industrial ? 2 : service == Service.Office ? 3 : -1;
            int p = i < 0 ? 100 : Ustawienia.Strefa[i];
            int wynik = p == 100 ? amount : (int)((long)amount * p / 100);
#if TEST
            if (i >= 0) { TestObiekt.przed[i] += amount; TestObiekt.po[i] += wynik; }
#endif
            return wynik;
        }
    }
}
