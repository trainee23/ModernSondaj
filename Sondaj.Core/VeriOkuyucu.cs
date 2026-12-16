using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace MadenSondaj.Analiz
{
    public class UcgenKoordinatSatiri
    {
        public int SatirNumarasi { get; set; }
        public string TamIsim { get; set; }
        public string K1 { get; set; }
        public string K2 { get; set; }
        public string K3 { get; set; }

        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double X3 { get; set; }
        public double Y3 { get; set; }

        public UcgenKoordinatSatiri()
        {
            TamIsim = string.Empty;
            K1 = string.Empty;
            K2 = string.Empty;
            K3 = string.Empty;
        }
    }

    public class VeriOkuyucu
    {
        public bool DosyadanOku(
            string dosyaYolu,
            out List<UcgenKoordinatSatiri> gecerliSatirlar,
            out List<string> uyarilar,
            out string hataMesaji)
        {
            gecerliSatirlar = new List<UcgenKoordinatSatiri>();
            uyarilar = new List<string>();
            hataMesaji = string.Empty;

            if (string.IsNullOrEmpty(dosyaYolu) || !File.Exists(dosyaYolu))
            {
                hataMesaji = "HATA: '" + (dosyaYolu ?? string.Empty) + "' dosyası bulunamadı! Lütfen exe'nin yanına dosyayı koyun.";
                return false;
            }

            string[] satirlar = File.ReadAllLines(dosyaYolu);

            for (int i = 0; i < satirlar.Length; i++)
            {
                int satirNo = i + 1;
                string hamSatir = satirlar[i];

                if (string.IsNullOrEmpty(hamSatir) || hamSatir.Trim().Length == 0)
                {
                    continue;
                }

                string[] parcalar = hamSatir.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parcalar.Length < 7)
                {
                    uyarilar.Add(string.Format("Satır {0}: Eksik alan sayısı ({1}/7). Satır atlandı.", satirNo, parcalar.Length));
                    continue;
                }

                double x1, y1, x2, y2, x3, y3;
                if (!TryParseKoordinatlar(parcalar, out x1, out y1, out x2, out y2, out x3, out y3))
                {
                    uyarilar.Add(string.Format("Satır {0}: Geçersiz sayısal koordinat değeri. Satır atlandı.", satirNo));
                    continue;
                }

                string hamIsim = parcalar[0];
                string k1, k2, k3;
                KoseleriCozumle(hamIsim, out k1, out k2, out k3);

                UcgenKoordinatSatiri satirModeli = new UcgenKoordinatSatiri();
                satirModeli.SatirNumarasi = satirNo;
                satirModeli.TamIsim = hamIsim;
                satirModeli.K1 = k1;
                satirModeli.K2 = k2;
                satirModeli.K3 = k3;
                satirModeli.X1 = x1;
                satirModeli.Y1 = y1;
                satirModeli.X2 = x2;
                satirModeli.Y2 = y2;
                satirModeli.X3 = x3;
                satirModeli.Y3 = y3;

                gecerliSatirlar.Add(satirModeli);
            }

            return true;
        }

        private bool TryParseKoordinatlar(
            string[] parcalar,
            out double x1, out double y1,
            out double x2, out double y2,
            out double x3, out double y3)
        {
            x1 = y1 = x2 = y2 = x3 = y3 = 0.0;

            bool ok1 = double.TryParse(parcalar[1], NumberStyles.Float, CultureInfo.InvariantCulture, out x1);
            bool ok2 = double.TryParse(parcalar[2], NumberStyles.Float, CultureInfo.InvariantCulture, out y1);
            bool ok3 = double.TryParse(parcalar[3], NumberStyles.Float, CultureInfo.InvariantCulture, out x2);
            bool ok4 = double.TryParse(parcalar[4], NumberStyles.Float, CultureInfo.InvariantCulture, out y2);
            bool ok5 = double.TryParse(parcalar[5], NumberStyles.Float, CultureInfo.InvariantCulture, out x3);
            bool ok6 = double.TryParse(parcalar[6], NumberStyles.Float, CultureInfo.InvariantCulture, out y3);

            return ok1 && ok2 && ok3 && ok4 && ok5 && ok6;
        }

        private void KoseleriCozumle(string hamIsim, out string k1, out string k2, out string k3)
        {
            k1 = "?";
            k2 = "?";
            k3 = "?";

            if (string.IsNullOrEmpty(hamIsim))
            {
                return;
            }

            string[] isimParcalari = hamIsim.Split('-');
            if (isimParcalari.Length >= 4)
            {
                k1 = isimParcalari[1];
                k2 = isimParcalari[2];
                k3 = isimParcalari[3];
            }
            else if (hamIsim.Length >= 3)
            {
                k1 = hamIsim.Substring(0, 1);
                k2 = hamIsim.Substring(1, 1);
                k3 = hamIsim.Substring(2, 1);
            }
        }
    }
}
