using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.IO;
using System.Globalization;

namespace MadenSondaj.Analiz
{
    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                TekSeferRaporCalistir("veri.txt");

                if (ProgramKapatilsinMi())
                {
                    break;
                }

                Console.Clear();
            }
        }

        private static void TekSeferRaporCalistir(string dosyaYolu)
        {
            VeriOkuyucu okuyucu = new VeriOkuyucu();
            List<UcgenKoordinatSatiri> gecerliSatirlar;
            List<string> uyarilar;
            string hataMesaji;

            bool okumaBasarili = okuyucu.DosyadanOku(
                dosyaYolu,
                out gecerliSatirlar,
                out uyarilar,
                out hataMesaji);

            if (!okumaBasarili)
            {
                Console.WriteLine();
                Console.WriteLine(hataMesaji);
                return;
            }

            SondajAlanHesaplayici hesaplayici = new SondajAlanHesaplayici();
            List<UcgenRaporu> raporlar = new List<UcgenRaporu>();
            double toplamAlan = 0.0;

            for (int i = 0; i < gecerliSatirlar.Count; i++)
            {
                UcgenKoordinatSatiri satir = gecerliSatirlar[i];
                UcgenRaporu rapor;
                double alanFarki;

                bool hesapBasarili = hesaplayici.UcgenRaporuOlustur(
                    satir.TamIsim,
                    satir.K1,
                    satir.K2,
                    satir.K3,
                    satir.X1, satir.Y1,
                    satir.X2, satir.Y2,
                    satir.X3, satir.Y3,
                    out rapor,
                    out alanFarki);

                if (!hesapBasarili)
                {
                    uyarilar.Add(string.Format(
                        "Satir {0} ({1}): Heron ve matris alanlari tutarsiz (Fark: {2:F6}). Satir atlandi.",
                        satir.SatirNumarasi,
                        satir.TamIsim,
                        alanFarki));
                    continue;
                }

                raporlar.Add(rapor);
                toplamAlan += rapor.Alan;
            }

            RaporYazdirici yazdirici = new RaporYazdirici();
            yazdirici.Yazdir(raporlar, uyarilar, toplamAlan);
        }

        private static bool ProgramKapatilsinMi()
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write(">>Program kapatilsin mi? (E/H): ");
                string yanit = Console.ReadLine() ?? string.Empty;
                string temizYanit = yanit.Trim().ToUpperInvariant();

                
                if (temizYanit == "E" || temizYanit == "EVET")
                {
                    return true;
                }

                if (temizYanit == "H" || temizYanit == "HAYIR")
                {
                    return false;
                }

                Console.WriteLine("Lutfen 'E' (Evet) veya 'H' (Hayir) girin.");
            }
        }
    }
}



