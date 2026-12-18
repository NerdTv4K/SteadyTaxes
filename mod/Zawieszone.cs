using System;
using ColossalFramework;
using UnityEngine;

namespace StalePodatki
{
    // Zawieszony „poważny problem” (czerwony wykrzyknik). Gra zdejmuje go z domu dopiero, gdy dom nie ma ŻADNEGO innego problemu,
    // a zwykle i tak porzuca dom wcześniej. Z modem No Abandonment (i każdym, który wyłącza porzucanie) dom zostaje ze znacznikiem
    // na zawsze: gra nie wprowadza do niego nowych mieszkańców (ResidentialBuildingAI: emptyHomeCount && !MajorProblem), więc
    // po za wysokich podatkach miasto pustoszeje, choć stawki dawno są niskie (stream 17.12: −166 tys. w 100 minut).
    // Zdejmujemy znacznik, gdy jego przyczyny już nie ma. Prawdziwe przyczyny (podatki, zmarli, brak prądu…) gra dopisuje
    // przy każdym kroku budynku, więc wracają same po kilku sekundach. Działa tylko przy wyłączonym porzucaniu – bez tego
    // licznik porzucania gry liczy się normalnie i niczego nie ruszamy.
    internal static class Zawieszone
    {
        static readonly Notification.ProblemStruct NieRuszaj = new Notification.ProblemStruct(
            Notification.Problem1.TaxesTooHigh | Notification.Problem1.Death | Notification.Problem1.LandValueLow | Notification.Problem1.FatalProblem);
        static bool blad;
        internal static int Zdjete;
        // Numer przebiegu, w którym zdjęliśmy znacznik z budynku (0 = nie zdejmowaliśmy albo sam zniknął). Rozmiar z gry – Limit Changer go zmienia.
        static int[] zdjetoW;
        static int przebieg;

        internal static void Wyczysc() { zdjetoW = null; przebieg = 0; }

        // Wątek symulacji, przed klatką.
        internal static void Sprzataj()
        {
            if (blad || !Singleton<BuildingManager>.instance.m_abandonmentDisabled) return;
            try
            {
                var b = Singleton<BuildingManager>.instance.m_buildings.m_buffer;
                if (zdjetoW == null || zdjetoW.Length != b.Length) zdjetoW = new int[b.Length];
                przebieg++;
                int n = 0, wraca = 0;
                for (int i = 1; i < b.Length; i++)
                {
                    var p = b[i].m_problems;
                    if (!p.IsMajor) { zdjetoW[i] = 0; continue; }
                    if ((p & NieRuszaj).IsNotNone) continue;
                    if ((b[i].m_flags & (Building.Flags.Created | Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Collapsed)) != Building.Flags.Created) continue;
                    var info = b[i].Info;
                    if (info == null || !(info.m_buildingAI is PrivateBuildingAI)) continue;
                    if (b[i].m_taxProblemTimer >= 96) continue;
                    // Wrócił zaraz po zdjęciu = gra ma prawdziwą przyczynę (śmieci, prąd, brak pracowników…). Nie ruszamy, inaczej pętla co minutę.
                    if (!ZawieszoneLogika.Zdejmij(zdjetoW[i], przebieg)) { wraca++; continue; }
                    b[i].m_problems = Notification.RemoveProblems(p, Notification.ProblemStruct.Major);
                    zdjetoW[i] = przebieg;
                    n++;
                }
                if (n > 0) { Zdjete += n; Debug.Log("[Podatki] zawieszony poważny problem zdjęty z " + n + " budynków (razem " + Zdjete + "; z prawdziwą przyczyną, pominięte: " + wraca + ")"); }
            }
            catch (Exception e) { blad = true; Debug.LogError("[Podatki] zdejmowanie zawieszonego problemu wyłączone: " + e); }
        }
    }
}
