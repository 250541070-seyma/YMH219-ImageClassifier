# YMH219 - ML.NET ile Görüntü Sınıflandırma Uygulaması

## 1. Proje Açıklaması
Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi Ek Uygulama Ödevi kapsamında C# Windows Forms ve **Microsoft.ML (ML.NET)** kütüphanesi kullanılarak geliştirilmiş bir görüntü sınıflandırma uygulamasıdır. Uygulama, etiketli görüntü veri seti üzerinden çok sınıflı bir makine öğrenmesi modeli eğitir (`model.zip`), seçilen tekil veya toplu görüntülerin hangi kategoriye ait olduğunu güven skorlarıyla birlikte tahmin eder.

## 2. Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Platform:** C# / .NET 8.0 Windows Forms
- **Makine Öğrenmesi:** `Microsoft.ML` (v3.0.1), `Microsoft.ML.ImageAnalytics` (v3.0.1)
- **İşlem Hattı ve Algoritma:** `LoadImages` -> `ResizeImages (32x32)` -> `ExtractPixels` -> `SdcaMaximumEntropy`
- **Arayüz ve Dosya İşlemleri:** `PictureBox`, `DataGridView`, `OpenFileDialog`, `FolderBrowserDialog`, `SaveFileDialog`

## 3. Veri Seti ve Eğitim Ortamı Bilgisi
- **Kategori Sayısı ve Sınıflar:** 3 Kategori (`Elma`, `Muz`, `Portakal`)
- **Örnek Sayısı:** Kategori başına 15 etiketli görüntü olmak üzere toplam 45 PNG görüntüsü
- **Eğitim Ortamı:** CPU tabanlı yerel ML.NET eğitim hattı (`MLContext`)

## 4. Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `YMH219-ImageClassifier.csproj` dosyasını Visual Studio ile açın ve **F5** tuşuna basın.
3. Üst menüden sırasıyla **1. Örnek Veri Seti Oluştur**, **2. Modeli Eğit (model.zip)** ve **3. Görüntü Seç ve Tahmin Et** adımlarını çalıştırın.

## 5. Uygulamanın Temel ve Ek Özellikleri
- **Kod Tabanlı ML.NET Eğitimi:** Harici araç gerektirmeden C# koduyla model eğitimi ve `model.zip` kaydı.
- **Tüm Sınıfların Güven Skorları:** Tahmin edilen sınıfın yanında tüm kategorilerin olasılık yüzdelerini listeleme.
- **Klasörden Toplu Tahmin:** Seçilen klasördeki tüm görüntüleri tek seferde sınıflandırma.
- **Rapor Dışa Aktarma:** Tahmin geçmişini zaman damgasıyla `.txt` dosyasına kaydetme.
- **Hata Yönetimi:** Eksik model, geçersiz dosya veya boş klasör durumları için `try-catch` tabanlı uyarılar.

## 6. Ekran Görüntüleri
![Model Eğitimi ve Tekil Görüntü Tahmini](ekran1.png)
![Tüm Sınıf Skorları ve Toplu Tahmin](ekran2.png)

## 7. Bilinen Sınırlamalar ve Geliştirme Notları
- Görüntüler hızlı CPU eğitimi için `32x32` piksel boyutuna ölçeklenerek piksel öznitelikleri çıkarılmaktadır; daha büyük gerçek fotoğraf veri setlerinde `Microsoft.ML.Vision` (ResNet50 transfer öğrenme) mimarisine geçiş yapılabilir.
-  Ham `0–255` piksel değerleri ölçeklenmeden `SdcaMaximumEntropy` eğitici kullanıldığında model sınıflara eşit (`%33,33`) olasılık dağılımı üretmektedir; `ExtractPixels` aşamasında `1/255` ölçeklemesi ve `LbfgsMaximumEntropy` kullanılarak sınıf ayrımı keskinleştirilebilir.

## 8. Öğrenci Bilgileri
- **Ad Soyad:** Şeyma Nur Katar
- **Öğrenci No:** 250541070
