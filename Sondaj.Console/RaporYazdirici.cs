using System;
using System.Collections.Generic;
using System.Globalization;


namespace MadenSondaj.Analiz
{
    public class RaporYazdirici
    {
        public void Yazdir(
            List<UcgenRaporu> raporlar,
            List<string> uyarilar,
            double toplamAlan)
        {
            Console.WriteLine();
            Console.WriteLine("RAPOR TARIHI: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture));
            Console.WriteLine("==============================================================================");

            if (uyarilar != null && uyarilar.Count > 0)
            {
                Console.WriteLine("--- UYARILAR ---");
                for (int i = 0; i < uyarilar.Count; i++)
                {
                    Console.WriteLine(uyarilar[i]);
                }
                Console.WriteLine("------------------------------------------------------------------------------");
            }

            if (raporlar == null || raporlar.Count == 0)
            {
                Console.WriteLine("Raporlanacak gecerli ucgen verisi bulunamadi.");
                return;
            }

            Console.WriteLine(
                "{0,-13} | {1,-14} | {2,-14} | {3,-14} | {4,12}",
                "UCGEN", "KENAR 1 (m)", "KENAR 2 (m)", "KENAR 3 (m)", "ALAN (m2)");
            Console.WriteLine("==============================================================================");

            for (int i = 0; i < raporlar.Count; i++)
            {
                UcgenRaporu r = raporlar[i];

                string k1 = r.K1 ?? "";
                string k2 = r.K2 ?? "";
                string k3 = r.K3 ?? "";

                string kenar1Metni = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}{1}: {2:F2}",
                    k1, k2, r.Mesafe12);

                string kenar2Metni = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}{1}: {2:F2}",
                    k2, k3, r.Mesafe23);

                string kenar3Metni = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}{1}: {2:F2}",
                    k1, k3, r.Mesafe13);

                Console.WriteLine(
                    "{0,-13} | {1,-14} | {2,-14} | {3,-14} | {4,12}",
                    r.TamIsim,
                    kenar1Metni,
                    kenar2Metni,
                    kenar3Metni,
                    r.Alan.ToString("F2", CultureInfo.InvariantCulture));
            }

            Console.WriteLine("==============================================================================");
            Console.WriteLine(
                "TOPLAM SAHA ALANI : {0} m2",
                toplamAlan.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("==============================================================================");
        }
    }
}
