namespace YMH219_ImageClassifier.Models
{
    public class GoruntuVerisi
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class GoruntuTahmini
    {
        public string PredictedLabel { get; set; } = string.Empty;
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    public class SinifSkoru
    {
        public string Kategori { get; set; } = string.Empty;
        public float Olasilik { get; set; }
        public string YuzdeMetin => $"%{Olasilik * 100:F2}";
    }

    public class TahminSonucu
    {
        public string DosyaAdi { get; set; } = string.Empty;
        public string DosyaYolu { get; set; } = string.Empty;
        public string TahminEdilenSinif { get; set; } = string.Empty;
        public float EnYuksekGuven { get; set; }
        public List<SinifSkoru> TumSkorlar { get; set; } = new();
    }
}
