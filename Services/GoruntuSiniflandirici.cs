using Microsoft.ML.Transforms.Image;
using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219_ImageClassifier.Models;

namespace YMH219_ImageClassifier.Services
{
    public class GoruntuSiniflandirici
    {
        private readonly MLContext _mlContext;
        private ITransformer? _egitilmisModel;
        private PredictionEngine<GoruntuVerisi, GoruntuTahmini>? _tahminMotoru;
        private string[] _sinifEtiketleri = Array.Empty<string>();

        public bool ModelHazir => _tahminMotoru != null;
        public IReadOnlyList<string> SinifEtiketleri => _sinifEtiketleri;

        public GoruntuSiniflandirici()
        {
            _mlContext = new MLContext(seed: 42);
        }

        public (int GoruntuSayisi, List<string> Kategoriler, double SureSaniye) ModelEgit(string veriSetiKlasoru, string modelKayitYolu)
        {
            if (!Directory.Exists(veriSetiKlasoru))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı.");

            string[] desteklenenUzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };
            var goruntuListesi = new List<GoruntuVerisi>();
            var kategoriler = new List<string>();

            foreach (string altKlasor in Directory.GetDirectories(veriSetiKlasoru).OrderBy(k => k))
            {
                string kategoriAdi = Path.GetFileName(altKlasor);
                var dosyalar = Directory.GetFiles(altKlasor)
                    .Where(f => desteklenenUzantilar.Contains(Path.GetExtension(f).ToLowerInvariant()))
                    .ToList();

                if (dosyalar.Count > 0)
                {
                    kategoriler.Add(kategoriAdi);
                    foreach (string dosya in dosyalar)
                    {
                        goruntuListesi.Add(new GoruntuVerisi
                        {
                            ImagePath = Path.GetFullPath(dosya),
                            Label = kategoriAdi
                        });
                    }
                }
            }

            if (kategoriler.Count < 2)
                throw new InvalidOperationException("Model eğitimi için en az 2 farklı kategori klasörü gereklidir.");

            if (goruntuListesi.Count < 4)
                throw new InvalidOperationException("Eğitim için yeterli sayıda görüntü bulunamadı.");

            Stopwatch kronometre = Stopwatch.StartNew();

            IDataView egitimVerisi = _mlContext.Data.LoadFromEnumerable(goruntuListesi);

            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                    outputColumnName: "LabelKey",
                    inputColumnName: nameof(GoruntuVerisi.Label))
                .Append(_mlContext.Transforms.Images.LoadImages(
                    outputColumnName: "ImageObject",
                    imageFolder: "",
                    inputColumnName: nameof(GoruntuVerisi.ImagePath)))
                .Append(_mlContext.Transforms.Images.ResizeImages(
                    outputColumnName: "ResizedImage",
                    imageWidth: 32,
                    imageHeight: 32,
                    inputColumnName: "ImageObject"))
                .Append(_mlContext.Transforms.Images.ExtractPixels(
                    outputColumnName: "Features",
                    inputColumnName: "ResizedImage"))
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                    labelColumnName: "LabelKey",
                    featureColumnName: "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            _egitilmisModel = pipeline.Fit(egitimVerisi);
            _mlContext.Model.Save(_egitilmisModel, egitimVerisi.Schema, modelKayitYolu);

            ModelMotorunuGuncelle();
            kronometre.Stop();

            return (goruntuListesi.Count, kategoriler, kronometre.Elapsed.TotalSeconds);
        }

        public void ModelYukle(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Eğitilmiş model dosyası (model.zip) bulunamadı. Önce modeli eğitin.");

            _egitilmisModel = _mlContext.Model.Load(modelYolu, out _);
            ModelMotorunuGuncelle();
        }

        private void ModelMotorunuGuncelle()
        {
            if (_egitilmisModel == null) return;

            _tahminMotoru?.Dispose();
            _tahminMotoru = _mlContext.Model.CreatePredictionEngine<GoruntuVerisi, GoruntuTahmini>(_egitilmisModel);

            VBuffer<ReadOnlyMemory<char>> slotIsimleri = default;
            _tahminMotoru.OutputSchema["Score"].GetSlotNames(ref slotIsimleri);
            _sinifEtiketleri = slotIsimleri.DenseValues().Select(x => x.ToString()).ToArray();
        }

        public TahminSonucu TahminEt(string goruntuYolu)
        {
            if (_tahminMotoru == null)
                throw new InvalidOperationException("Tahmin yapabilmek için önce modeli eğitmeli veya yüklemelisiniz.");

            if (!File.Exists(goruntuYolu))
                throw new FileNotFoundException("Seçilen görüntü dosyası bulunamadı.");

            GoruntuTahmini hamTahmin = _tahminMotoru.Predict(new GoruntuVerisi
            {
                ImagePath = Path.GetFullPath(goruntuYolu)
            });

            var skorListesi = new List<SinifSkoru>();
            for (int i = 0; i < hamTahmin.Score.Length; i++)
            {
                string etiket = i < _sinifEtiketleri.Length ? _sinifEtiketleri[i] : $"Sinif_{i + 1}";
                skorListesi.Add(new SinifSkoru
                {
                    Kategori = etiket,
                    Olasilik = hamTahmin.Score[i]
                });
            }

            skorListesi = skorListesi.OrderByDescending(s => s.Olasilik).ToList();

            return new TahminSonucu
            {
                DosyaAdi = Path.GetFileName(goruntuYolu),
                DosyaYolu = goruntuYolu,
                TahminEdilenSinif = hamTahmin.PredictedLabel,
                EnYuksekGuven = skorListesi.FirstOrDefault()?.Olasilik ?? 0f,
                TumSkorlar = skorListesi
            };
        }

        public List<TahminSonucu> KlasorTahminEt(string klasorYolu)
        {
            if (!Directory.Exists(klasorYolu))
                throw new DirectoryNotFoundException("Seçilen klasör bulunamadı.");

            string[] uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };
            var dosyalar = Directory.GetFiles(klasorYolu)
                .Where(f => uzantilar.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToList();

            if (dosyalar.Count == 0)
                throw new InvalidOperationException("Seçilen klasörde desteklenen bir görüntü (.jpg, .png, .bmp) bulunamadı.");

            var sonuclar = new List<TahminSonucu>();
            foreach (string dosya in dosyalar)
            {
                sonuclar.Add(TahminEt(dosya));
            }
            return sonuclar;
        }
    }
}
