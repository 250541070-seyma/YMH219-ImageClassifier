using System.Text;
using YMH219_ImageClassifier.Models;
using YMH219_ImageClassifier.Services;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly GoruntuSiniflandirici _siniflandirici = new();
        private readonly string _veriSetiKlasoru;
        private readonly string _modelDosyaYolu;
        private readonly List<string> _kayitSatirlari = new();

        public Form1()
        {
            InitializeComponent();
            _veriSetiKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VeriSeti");
            _modelDosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model.zip");
            MevcutModeliKontrolEt();
        }

        private void MevcutModeliKontrolEt()
        {
            try
            {
                if (File.Exists(_modelDosyaYolu))
                {
                    _siniflandirici.ModelYukle(_modelDosyaYolu);
                    lblModelDurum.Text = $"Model Hazır ({_siniflandirici.SinifEtiketleri.Count} sınıf: {string.Join(", ", _siniflandirici.SinifEtiketleri)})";
                    lblModelDurum.ForeColor = Color.FromArgb(25, 135, 84);
                    lblDurum.Text = "Kayıtlı model.zip başarıyla yüklendi.";
                }
                else
                {
                    lblModelDurum.Text = "Model henüz eğitilmedi (Önce Veri Seti oluşturup Modeli Eğitin)";
                    lblModelDurum.ForeColor = Color.FromArgb(180, 60, 20);
                }
            }
            catch (Exception ex)
            {
                lblModelDurum.Text = "Model yükleme hatası!";
                lblDurum.Text = ex.Message;
            }
        }

        private void BtnOrnekVeri_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                int uretilen = OrnekVeriOlusturucu.VeriSetiOlustur(_veriSetiKlasoru, 15);
                lblDurum.Text = $"VeriSeti klasöründe 3 kategori (Elma, Muz, Portakal) için toplam {uretilen} görüntü oluşturuldu.";
                MessageBox.Show(
                    $"3 kategori (Elma, Muz, Portakal) için toplam {uretilen} adet eğitim görüntüsü oluşturuldu.\n\nKonum: {_veriSetiKlasoru}\n\nŞimdi '2. Modeli Eğit' butonuna basabilirsiniz.",
                    "Veri Seti Hazır",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri seti oluşturulurken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnModelEgit_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!Directory.Exists(_veriSetiKlasoru))
                {
                    OrnekVeriOlusturucu.VeriSetiOlustur(_veriSetiKlasoru, 15);
                }

                Cursor = Cursors.WaitCursor;
                lblDurum.Text = "ML.NET modeli eğitiliyor, lütfen bekleyin...";
                Application.DoEvents();

                var sonuc = _siniflandirici.ModelEgit(_veriSetiKlasoru, _modelDosyaYolu);

                lblModelDurum.Text = $"Model Hazır ({sonuc.Kategoriler.Count} sınıf: {string.Join(", ", sonuc.Kategoriler)})";
                lblModelDurum.ForeColor = Color.FromArgb(25, 135, 84);
                lblDurum.Text = $"Eğitim tamamlandı: {sonuc.GoruntuSayisi} görüntü, {sonuc.SureSaniye:F2} sn -> model.zip kaydedildi.";

                MessageBox.Show(
                    $"ML.NET modeli başarıyla eğitildi ve kaydedildi!\n\nToplam Görüntü: {sonuc.GoruntuSayisi}\nKategoriler: {string.Join(", ", sonuc.Kategoriler)}\nEğitim Süresi: {sonuc.SureSaniye:F2} saniye",
                    "Eğitim Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Model eğitimi sırasında hata oluştu:\n{ex.Message}", "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnTekTahmin_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!_siniflandirici.ModelHazir)
                {
                    MessageBox.Show("Tahmin yapmadan önce '2. Modeli Eğit' butonuna basarak modeli eğitin.", "Model Hazır Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using OpenFileDialog ofd = new()
                {
                    Title = "Sınıflandırılacak Görüntüyü Seçin",
                    Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
                };

                if (Directory.Exists(_veriSetiKlasoru))
                    ofd.InitialDirectory = _veriSetiKlasoru;

                if (ofd.ShowDialog() != DialogResult.OK) return;

                GoruntuOnizlemeGoster(ofd.FileName);
                TahminSonucu sonuc = _siniflandirici.TahminEt(ofd.FileName);

                lblTahminDeger.Text = sonuc.TahminEdilenSinif.ToUpperInvariant();
                lblGuvenDeger.Text = $"Güven Skoru: %{sonuc.EnYuksekGuven * 100:F2}  ({sonuc.DosyaAdi})";

                dgvSonuclar.DataSource = null;
                dgvSonuclar.DataSource = sonuc.TumSkorlar.Select(s => new
                {
                    Kategori = s.Kategori,
                    OlasilikOrani = s.YuzdeMetin
                }).ToList();

                _kayitSatirlari.Add($"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] Dosya: {sonuc.DosyaAdi} -> Tahmin: {sonuc.TahminEdilenSinif} (%{sonuc.EnYuksekGuven * 100:F2})");
                lblDurum.Text = $"Tahmin tamamlandı: {sonuc.DosyaAdi} -> {sonuc.TahminEdilenSinif} (%{sonuc.EnYuksekGuven * 100:F2})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Görüntü tahmin edilirken hata oluştu:\n{ex.Message}", "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTopluTahmin_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!_siniflandirici.ModelHazir)
                {
                    MessageBox.Show("Toplu tahmin yapmadan önce modeli eğitin.", "Model Hazır Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using FolderBrowserDialog fbd = new()
                {
                    Description = "İçindeki tüm görüntülerin tahmin edileceği klasörü seçin"
                };

                if (Directory.Exists(_veriSetiKlasoru))
                    fbd.SelectedPath = _veriSetiKlasoru;

                if (fbd.ShowDialog() != DialogResult.OK) return;

                List<TahminSonucu> sonuclar = _siniflandirici.KlasorTahminEt(fbd.SelectedPath);
                GoruntuOnizlemeGoster(sonuclar[0].DosyaYolu);

                lblTahminDeger.Text = $"Toplu Tahmin ({sonuclar.Count} Görüntü)";
                lblGuvenDeger.Text = $"Klasör: {Path.GetFileName(fbd.SelectedPath)}";

                dgvSonuclar.DataSource = null;
                dgvSonuclar.DataSource = sonuclar.Select(s => new
                {
                    DosyaAdi = s.DosyaAdi,
                    Tahmin = s.TahminEdilenSinif,
                    Guven = $"%{s.EnYuksekGuven * 100:F2}"
                }).ToList();

                foreach (var s in sonuclar)
                {
                    _kayitSatirlari.Add($"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [Toplu] {s.DosyaAdi} -> {s.TahminEdilenSinif} (%{s.EnYuksekGuven * 100:F2})");
                }

                lblDurum.Text = $"Klasördeki {sonuclar.Count} görüntü başarıyla sınıflandırıldı.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Toplu tahmin sırasında hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSonucKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_kayitSatirlari.Count == 0)
                {
                    MessageBox.Show("Kaydedilecek tahmin sonucu bulunmuyor. Önce bir görüntü tahmin edin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using SaveFileDialog sfd = new()
                {
                    Title = "Tahmin Sonuçlarını Kaydet",
                    Filter = "Metin Dosyası (*.txt)|*.txt",
                    FileName = "tahmin_sonuclari.txt"
                };

                if (sfd.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder();
                sb.AppendLine("YMH 219 - ML.NET Görüntü Sınıflandırma Sonuç Raporu");
                sb.AppendLine("--------------------------------------------------");
                foreach (string satir in _kayitSatirlari)
                {
                    sb.AppendLine(satir);
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                lblDurum.Text = $"Sonuçlar kaydedildi: {sfd.FileName}";
                MessageBox.Show("Tahmin sonuçları başarıyla kaydedildi.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GoruntuOnizlemeGoster(string dosyaYolu)
        {
            using var fs = new FileStream(dosyaYolu, FileMode.Open, FileAccess.Read);
            using var geciciResim = Image.FromStream(fs);
            pbGoruntu.Image?.Dispose();
            pbGoruntu.Image = new Bitmap(geciciResim);
        }
    }
}
