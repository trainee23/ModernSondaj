using System;
using System.Collections.Generic;


namespace MadenSondaj.Analiz
{
   public class UcgenRaporu
    {
        public string TamIsim { get; set; }
        public string K1 { get; set; }
        public string K2 { get; set; }
        public string K3 { get; set; }

        public double Mesafe12 { get; set; }
        public double Mesafe23 { get; set; }
        public double Mesafe13 { get; set; }

        public double Alan { get; set; }

        public UcgenRaporu()
        {
            TamIsim = string.Empty;
            K1 = string.Empty;
            K2 = string.Empty;
            K3 = string.Empty;
        }
    }
}
