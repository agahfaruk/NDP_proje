using Kule_Oyunu;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kule_Oyunu
{
    public abstract class Kule : ISaldirabilir
    {
        public int Fiyat { get; set; }
        public float Hasar { get; set; }
        public int Menzil { get; set; }
        public int AtisHizi { get; set; }
        public Point Konum { get; set; }
        public Color Renk { get; set; }

        public Dusman SonHedef { get; protected set; }
        protected DateTime SonAtisZamani;

        public Kule(int fiyat, float hasar, int menzil, int atisHizi, Color renk)
        {
            Fiyat = fiyat; Hasar = hasar; Menzil = menzil; AtisHizi = atisHizi; Renk = renk;
            SonAtisZamani = DateTime.Now;
        }

        public abstract void Saldir(List<Dusman> dusmanlar);

        protected double MesafeHesapla(Point kuleKonum, PointF dusmanKonum)
        {
            return Math.Sqrt(Math.Pow(kuleKonum.X - dusmanKonum.X, 2) + Math.Pow(kuleKonum.Y - dusmanKonum.Y, 2));
        }
    }

    public class OkKulesi : Kule
    {
        public OkKulesi() : base(100, 15, 150, 800, Color.SeaGreen) { }
        public override void Saldir(List<Dusman> dusmanlar)
        {
            if ((DateTime.Now - SonAtisZamani).TotalMilliseconds < AtisHizi) return;
            var hedef = dusmanlar.FirstOrDefault(d => MesafeHesapla(Konum, d.Konum) <= Menzil);
            if (hedef != null) { hedef.HasarAl(Hasar); SonAtisZamani = DateTime.Now; }
        }
    }

    public class TopKulesi : Kule
    {
        public TopKulesi() : base(250, 40, 120, 2000, Color.Firebrick) { }
        public override void Saldir(List<Dusman> dusmanlar)
        {
            if ((DateTime.Now - SonAtisZamani).TotalMilliseconds < AtisHizi) return;
            var hedefler = dusmanlar.Where(d => MesafeHesapla(Konum, d.Konum) <= Menzil).ToList();
            if (hedefler.Any()) { hedefler.ForEach(h => h.HasarAl(Hasar)); SonAtisZamani = DateTime.Now; }
        }
    }

    public class BuyuKulesi : Kule
    {
        public BuyuKulesi() : base(200, 25, 130, 1200, Color.DarkViolet) { }
        public override void Saldir(List<Dusman> dusmanlar)
        {
            if ((DateTime.Now - SonAtisZamani).TotalMilliseconds < AtisHizi) return;
            var hedefler = dusmanlar.Where(d => MesafeHesapla(Konum, d.Konum) <= Menzil).Take(3).ToList();
            if (hedefler.Any()) { hedefler.ForEach(h => h.HasarAl(Hasar)); SonAtisZamani = DateTime.Now; }
        }
    }

    // --- ÖZEL KULELER ---

    // Buz Kulesi
    public class BuzKulesi : Kule
    {
        public BuzKulesi() : base(500, 2, 140, 50, Color.Cyan) { }

        public override void Saldir(List<Dusman> dusmanlar)
        {
            // Buz kulesi alan etkili olduğu için herkese vurmaya devam eder
            var hedefler = dusmanlar.Where(d => MesafeHesapla(Konum, d.Konum) <= Menzil).ToList();
            foreach (var h in hedefler)
            {
                h.HasarAl(0.2f);
                h.Yavaslat(0.5f);
            }
        }
    }

    // Lazer Kulesi
    public class IsinKulesi : Kule
    {
        public IsinKulesi() : base(1000, 3, 220, 30, Color.DodgerBlue) { }

        public override void Saldir(List<Dusman> dusmanlar)
        {
            if ((DateTime.Now - SonAtisZamani).TotalMilliseconds < AtisHizi) return;

            // Hedefimiz zaten varsa; hala canlı mı, menzilde mi ve oyun listesinde duruyor mu diye bakıyoruz.
            bool hedefGecerli = false;

            if (SonHedef != null)
            {
                bool yasiyor = SonHedef.Can > 0;
                bool menzilde = MesafeHesapla(Konum, SonHedef.Konum) <= Menzil;
                bool listedeVar = dusmanlar.Contains(SonHedef); // Bölüm bitip listeden silinmiş olabilir

                if (yasiyor && menzilde && listedeVar)
                {
                    hedefGecerli = true; // Hedef hayatta, değiştirmeye gerek yok
                }
            }

            // Sadece hedef geçerli değilse yenisini ara
            if (!hedefGecerli)
            {
                SonHedef = dusmanlar
                    .Where(d => MesafeHesapla(Konum, d.Konum) <= Menzil)
                    .OrderBy(d => MesafeHesapla(Konum, d.Konum)) // En yakındakini seç
                    .FirstOrDefault();
            }

            // Saldırı
            if (SonHedef != null)
            {
                SonHedef.HasarAl(Hasar);
                SonAtisZamani = DateTime.Now;
            }
        }
    }
}