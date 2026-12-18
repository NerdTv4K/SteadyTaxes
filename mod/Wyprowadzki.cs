#if DIAG   // diagnostyka 18.12 – build z licznikiem: dotnet build -c Release -p:Diag=1
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using ColossalFramework;
using UnityEngine;

namespace StalePodatki
{
    // 18.12 DIAGNOSTYKA (nie do wydania bez decyzji): kto i dlaczego wyprowadza się z miasta.
    // Kod gry: ResidentAI.StartTransfer – Single0–3(B) = jedna osoba (m.in. dorosłe dzieci z TryMoveAwayFromHome),
    // Family0–3 = cała rodzina (TryMoveFamily przy MajorProblem/FatalProblem domu). Cel z flagą IncomingOutgoing = wyjazd za mapę.
    internal static class Wyprowadzki
    {
        static int dzieciZaMape, singleZaMape, rodzinZaMape, osobWRodzinach, dzieciWMiescie, singleWMiescie, rodzinWMiescie;
        static readonly Dictionary<string, int> problemy = new Dictionary<string, int>();
        static readonly object zamek = new object();

        public static void Przed(uint citizenID, ref Citizen data, TransferManager.TransferReason reason, TransferManager.TransferOffer offer)
        {
            try
            {
                bool single = reason >= TransferManager.TransferReason.Single0 && reason <= TransferManager.TransferReason.Single3
                    || reason >= TransferManager.TransferReason.Single0B && reason <= TransferManager.TransferReason.Single3B;
                bool rodzina = reason >= TransferManager.TransferReason.Family0 && reason <= TransferManager.TransferReason.Family3;
                if (!single && !rodzina || data.m_homeBuilding == 0 || data.Dead) return;
                var bm = Singleton<BuildingManager>.instance;
                var cm = Singleton<CitizenManager>.instance;
                ushort dom = data.m_homeBuilding;
                bool zaMape = offer.Building != 0 && (bm.m_buildings.m_buffer[offer.Building].m_flags & Building.Flags.IncomingOutgoing) != 0;
                uint unit = bm.m_buildings.m_buffer[dom].FindCitizenUnit(CitizenUnit.Flags.Home, citizenID);
                bool dziecko = false; int osob = 0;
                if (unit != 0)
                {
                    ref CitizenUnit u = ref cm.m_units.m_buffer[unit];
                    for (int i = 0; i < 5; i++)
                    {
                        uint c = u.GetCitizen(i);
                        if (c == 0 || cm.m_citizens.m_buffer[c].Dead) continue;
                        osob++;
                        if (c == citizenID && i >= 2) dziecko = true;
                    }
                }
                if (single)
                {
                    if (dziecko) { if (zaMape) Interlocked.Increment(ref dzieciZaMape); else Interlocked.Increment(ref dzieciWMiescie); }
                    else { if (zaMape) Interlocked.Increment(ref singleZaMape); else Interlocked.Increment(ref singleWMiescie); }
                }
                else
                {
                    if (zaMape) { Interlocked.Increment(ref rodzinZaMape); Interlocked.Add(ref osobWRodzinach, osob); }
                    else Interlocked.Increment(ref rodzinWMiescie);
                }
                if (!zaMape || dziecko) return;
                // Problemy domu u tych, którzy wyjeżdżają za mapę (poza dziećmi – one odchodzą bez względu na dom).
                ulong p = (ulong)bm.m_buildings.m_buffer[dom].m_problems.m_Problems1;
                lock (zamek)
                {
                    if (p == 0) Dodaj("brak problemu");
                    for (int b = 0; b < 64; b++)
                        if ((p & (1UL << b)) != 0) Dodaj(((Notification.Problem1)(1UL << b)).ToString());
                }
            }
            catch { }
        }

        static void Dodaj(string k) { problemy.TryGetValue(k, out int n); problemy[k] = n + 1; }

        internal static void Loguj()
        {
            var sb = new StringBuilder("[Podatki] wyprowadzki (od wczytania): ZA MAPĘ – dorosłe dzieci ")
                .Append(dzieciZaMape).Append(", single ").Append(singleZaMape)
                .Append(", rodziny ").Append(rodzinZaMape).Append(" (osób ").Append(osobWRodzinach).Append(")")
                .Append(" | W MIEŚCIE – dzieci ").Append(dzieciWMiescie).Append(", single ").Append(singleWMiescie)
                .Append(", rodziny ").Append(rodzinWMiescie).Append(" | problemy domów wyjeżdżających: ");
            lock (zamek) foreach (var kv in problemy) sb.Append(kv.Key).Append(' ').Append(kv.Value).Append("; ");
            Debug.Log(sb.ToString());
        }
    }
}
#endif
