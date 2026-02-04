using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Kule_Oyunu
{
    public class Dusman
    {
        public PointF Konum;
        public float Can { get; set; }
        public float MaksCan { get; set; }
        public float Hiz { get; set; }
        public float OrijinalHiz { get; set; }
        public int HedefIndex { get; set; } = 0;
        public bool YolBittiMi { get; private set; } = false;
        public bool YavasladiMi { get; set; } = false;
        public int YavaslamaSayaci { get; set; } = 0;

        public Dusman(Point baslangic, float can, float hiz)
        {
            Konum = new PointF(baslangic.X, baslangic.Y);
            Can = can;
            MaksCan = can;
            Hiz = hiz;
            OrijinalHiz = hiz;
        }

        public void HasarAl(float miktar)
        {
            Can -= miktar;
        }

        public void Yavaslat(float oran)
        {
            // Eğer zaten yavaşlamışsa süreyi uzat, tekrar hızını düşürme
            if (YavaslamaSayaci > 0)
            {
                YavaslamaSayaci = 60; // 1 saniye daha
                return;
            }

            Hiz = OrijinalHiz * oran;
            YavasladiMi = true;
            YavaslamaSayaci = 60; // Yavaşlama süresi başlat
        }

        public void HareketEt(List<Point> yol)
        {
            // Yavaşlama süresini yönet
            if (YavaslamaSayaci > 0)
            {
                YavaslamaSayaci--;
                if (YavaslamaSayaci <= 0)
                {
                    Hiz = OrijinalHiz;
                    YavasladiMi = false;
                }
            }

            if (HedefIndex >= yol.Count) { YolBittiMi = true; return; }

            Point hedef = yol[HedefIndex];

            // Vektörel Hareket (Titremeyi engellemek için)
            float dx = hedef.X - Konum.X;
            float dy = hedef.Y - Konum.Y;
            float mesafe = (float)Math.Sqrt(dx * dx + dy * dy);

            if (mesafe <= Hiz)
            {
                // Hedefe ulaştı, tam konuma oturt ve sonrakine geç
                Konum = new PointF(hedef.X, hedef.Y);
                HedefIndex++;
            }
            else
            {
                // Hedefe doğru pürüzsüz kaydır
                Konum.X += (dx / mesafe) * Hiz;
                Konum.Y += (dy / mesafe) * Hiz;
            }
        }
    }
}