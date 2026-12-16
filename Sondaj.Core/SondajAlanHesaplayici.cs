using System;
using System.Collections.Generic;


namespace MadenSondaj.Analiz
{
    public class SondajAlanHesaplayici
    {
        private const double AlanToleransi = 0.0001;

        public double MesafeHesapla(double x1, double y1, double x2, double y2)
        {
            double dx = x1 - x2;
            double dy = y1 - y2;
            return Math.Sqrt((dx * dx) + (dy * dy));
        }

        public double HeronAlaniHesapla(double kenar1, double kenar2, double kenar3)
        {
            double yariCevre = (kenar1 + kenar2 + kenar3) / 2.0;
            double carpim = yariCevre
                * (yariCevre - kenar1)
                * (yariCevre - kenar2)
                * (yariCevre - kenar3);

            if (carpim <= 0.0)
            {
                return 0.0;
            }

            return Math.Sqrt(carpim);
        }

        public double MatrisAlaniHesapla(
            double x1, double y1,
            double x2, double y2,
            double x3, double y3)
        {
            double carpim1 = (x1 * y2) + (x2 * y3) + (x3 * y1);
            double carpim2 = (x2 * y1) + (x3 * y2) + (x1 * y3);
            return Math.Abs(carpim1 - carpim2) / 2.0;
        }

        public bool AlanlarTutarliMi(double heronAlani, double matrisAlani, out double fark)
        {
            fark = Math.Abs(heronAlani - matrisAlani);
            return fark < AlanToleransi;
        }

        public bool UcgenRaporuOlustur(
            string hamIsim,
            string k1,
            string k2,
            string k3,
            double x1, double y1,
            double x2, double y2,
            double x3, double y3,
            out UcgenRaporu rapor,
            out double alanFarki)
        {
            rapor = new UcgenRaporu();
            alanFarki = 0.0;

            double mesafe12 = MesafeHesapla(x1, y1, x2, y2);
            double mesafe23 = MesafeHesapla(x2, y2, x3, y3);
            double mesafe13 = MesafeHesapla(x1, y1, x3, y3);

            double heronAlani = HeronAlaniHesapla(mesafe12, mesafe23, mesafe13);
            double matrisAlani = MatrisAlaniHesapla(x1, y1, x2, y2, x3, y3);

            if (!AlanlarTutarliMi(heronAlani, matrisAlani, out alanFarki))
            {
                return false;
            }

            rapor = new UcgenRaporu
            {
                TamIsim = hamIsim,
                K1 = k1,
                K2 = k2,
                K3 = k3,
                Mesafe12 = mesafe12,
                Mesafe23 = mesafe23,
                Mesafe13 = mesafe13,
                Alan = heronAlani
            };

            return true;
        }
    }
}
