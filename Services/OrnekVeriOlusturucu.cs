using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace YMH219_ImageClassifier.Services
{
    public static class OrnekVeriOlusturucu
    {
        public static int VeriSetiOlustur(string anaKlasor, int kategoriBasinaAdet = 15)
        {
            string[] kategoriler = { "Elma", "Muz", "Portakal" };
            Random rnd = new Random(42);
            int toplamUretilen = 0;

            foreach (string kategori in kategoriler)
            {
                string kategoriKlasoru = Path.Combine(anaKlasor, kategori);
                Directory.CreateDirectory(kategoriKlasoru);

                for (int i = 1; i <= kategoriBasinaAdet; i++)
                {
                    string dosyaYolu = Path.Combine(kategoriKlasoru, $"{kategori.ToLower()}_{i:D2}.png");
                    using Bitmap bmp = new Bitmap(128, 128);
                    using Graphics g = Graphics.FromImage(bmp);
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    int arkaTon = rnd.Next(232, 252);
                    g.Clear(Color.FromArgb(arkaTon, arkaTon, rnd.Next(228, 248)));

                    int kaymaX = rnd.Next(-10, 11);
                    int kaymaY = rnd.Next(-10, 11);
                    int boyutFarki = rnd.Next(-8, 9);

                    if (kategori == "Elma")
                    {
                        using var firca = new SolidBrush(Color.FromArgb(rnd.Next(195, 245), rnd.Next(20, 55), rnd.Next(20, 50)));
                        g.FillEllipse(firca, 28 + kaymaX, 34 + kaymaY, 72 + boyutFarki, 68 + boyutFarki);
                        using var yaprakFirca = new SolidBrush(Color.FromArgb(40, 165, 55));
                        g.FillEllipse(yaprakFirca, 62 + kaymaX, 20 + kaymaY, 22, 12);
                    }
                    else if (kategori == "Muz")
                    {
                        using var kalem = new Pen(Color.FromArgb(rnd.Next(230, 255), rnd.Next(200, 235), rnd.Next(15, 55)), 18 + boyutFarki / 3);
                        kalem.StartCap = LineCap.Round;
                        kalem.EndCap = LineCap.Round;
                        g.DrawArc(kalem, 22 + kaymaX, 24 + kaymaY, 84 + boyutFarki, 80 + boyutFarki, 25, 135);
                    }
                    else
                    {
                        using var firca = new SolidBrush(Color.FromArgb(rnd.Next(235, 255), rnd.Next(125, 165), rnd.Next(10, 40)));
                        g.FillEllipse(firca, 26 + kaymaX, 28 + kaymaY, 76 + boyutFarki, 76 + boyutFarki);
                        using var noktaFirca = new SolidBrush(Color.FromArgb(200, 95, 15));
                        for (int n = 0; n < 12; n++)
                        {
                            g.FillEllipse(noktaFirca, 42 + kaymaX + rnd.Next(0, 42), 42 + kaymaY + rnd.Next(0, 42), 3, 3);
                        }
                    }

                    bmp.Save(dosyaYolu, ImageFormat.Png);
                    toplamUretilen++;
                }
            }

            return toplamUretilen;
        }
    }
}
