# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

Seçilen bir görüntünün hangi kategoriye ait olduğunu tahmin eden Windows Forms uygulaması. Model, ML.NET'in
`ImageClassification` eğiticisiyle (ResNet v2 50 üzerinde transfer learning) **kodla** eğitilir, `.zip` olarak
kaydedilir ve uygulama içinden yüklenip `Predict` ile kullanılır.

**Öğrenci:** Murat Hilaloğlu — Öğrenci No: XXXXXXXXX

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Windows Forms masaüstü uygulaması |
| `Microsoft.ML` 3.0.1 | ML.NET çekirdek kütüphanesi |
| `Microsoft.ML.ImageAnalytics` 3.0.1 | Görüntü yükleme dönüşümleri (`LoadRawImageBytes`) |
| `Microsoft.ML.Vision` 3.0.1 | `ImageClassificationTrainer` (transfer learning) |
| `SciSharp.TensorFlow.Redist` 2.3.1 | Eğitim için TensorFlow çalışma zamanı (CPU) |

## Proje Yapısı

```
ImageClassifier/
├── Models/
│   ├── ImageData.cs            # Model girdisi (ImagePath, Label)
│   ├── ImagePrediction.cs      # Model çıktısı (PredictedLabel, Score[])
│   └── PredictionResult.cs     # Arayüze gösterilen yorumlanmış sonuç
├── Services/
│   ├── DatasetLoader.cs        # Klasör yapısından etiketli veri seti okuma
│   ├── ModelTrainer.cs         # Eğitim pipeline'ı, değerlendirme, model kaydı
│   └── ImageClassifierService.cs # Model yükleme, tekli/toplu tahmin, CSV
├── MainForm.cs / MainForm.Designer.cs  # Arayüz
└── Program.cs
scripts/download-dataset.ps1    # Örnek veri setini indirir
```

Sorumluluklar ayrılmıştır: arayüz (`MainForm`) yalnızca kullanıcı etkileşimini yönetir; veri okuma, eğitim ve
tahmin ayrı servis sınıflarındadır.

## Kurulum ve Çalıştırma

1. **Gereksinimler:** Windows 10/11 (x64), Visual Studio 2022 (.NET masaüstü geliştirme iş yükü), .NET 10 SDK.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/murathilaloglu/YMH219-ImageClassifier.git
   ```
3. Veri setini indirin (repo kök klasöründe PowerShell):
   ```
   powershell -ExecutionPolicy Bypass -File scripts\download-dataset.ps1
   ```
   Görüntüler `Data\flower_photos\<kategori>\*.jpg` yapısına iner. Kendi veri setinizi de aynı yapıda
   (her kategori bir alt klasör, en az 2 kategori) kullanabilirsiniz.
4. `YMH219-ImageClassifier.sln` dosyasını Visual Studio ile açın, NuGet paketleri otomatik geri yüklenir. **F5** ile çalıştırın.
5. Uygulamada:
   1. **Veri seti klasörü** olarak `Data\flower_photos` seçin, sınıf başına görüntü sayısını ve epoch'u ayarlayıp **Modeli Eğit**'e basın.
      Model `bin\...\MLModel\model.zip` olarak kaydedilir ve otomatik yüklenir.
   2. **Görüntü Seç** ile bir görüntü seçin: görüntü PictureBox'ta, tahmin edilen kategori, güven skoru ve tüm sınıfların skorları sağda görünür.
   3. **Klasörü Toplu Tahmin** ile bir klasördeki tüm görüntüleri sınıflandırın, **Sonuçları CSV Kaydet** ile dosyaya yazın.

> Not: İlk eğitimde ML.NET, ResNet ön-eğitimli modelini (~100 MB) internetten indirir. Eğitilmiş `model.zip`
> dosyası ve veri seti boyutları nedeniyle repoya eklenmemiştir (`.gitignore`).

## Temel Özellikler

- En az 2 kategorili etiketli veri setiyle kodla model eğitimi (%80 eğitim / %20 test ayrımı)
- Eğitim sonunda test doğruluğu (micro/macro accuracy) raporu ve canlı eğitim logu
- Görüntü seçme ve PictureBox'ta gösterme
- Tahmin edilen etiket + güven skoru (olasılık) ve güven çubuğu
- **Tüm sınıfların güven skorlarını** listeleme *(isteğe bağlı geliştirme)*
- **Klasördeki tüm görüntüleri toplu tahmin** *(isteğe bağlı geliştirme)*
- **Sonuçları CSV dosyasına kaydetme** *(isteğe bağlı geliştirme)*
- **3+ kategori** desteği — örnek veri setinde 5 kategori *(isteğe bağlı geliştirme)*
- Hata yönetimi: bulunamayan / bozuk model, geçersiz veya desteklenmeyen görüntü, eksik veri seti, < 2 kategori
- Eğitim ve tahmin arka planda (`Task.Run`) çalışır, arayüz donmaz

## Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|---|---|
| Veri seti | TensorFlow `flower_photos` (daisy, dandelion, roses, sunflowers, tulips) |
| Kategori sayısı | 5 |
| Kullanılan görüntü | Sınıf başına 100 (toplam 500) — arayüzden değiştirilebilir |
| Mimari | ResNet v2 50 (transfer learning) |
| Epoch / Batch | 20 / 10 |
| Eğitim ortamı | CPU — Intel Core i7-13620H, 16 GB RAM, Windows 11 (GPU kullanılmadı) |
| Test doğruluğu | **%85,85** (micro) / %85,35 (macro) — 106 test görüntüsü |
| Eğitim süresi | ~3 dakika |

## Ekran Görüntüleri

**Eğitim tamamlandı — test doğruluğu ve eğitim logu:**

![Eğitim ekranı](docs/screenshots/egitim.png)

**Tekli tahmin (güven skorları) ve eğitimde kullanılmamış 5 görüntü üzerinde toplu tahmin:**

![Tahmin ekranı](docs/screenshots/tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Eğitim yalnızca Windows x64'te çalışır (TensorFlow yerel kütüphanesi). CPU'da eğitim, görüntü sayısına göre birkaç dakika sürebilir.
- Model yalnızca eğitildiği kategorileri tanır; alakasız bir görüntü de en yakın kategoriye atanır.
- Örnek klasördeki 5 görüntüden 4'ü doğru sınıflandı; bir gül fotoğrafı %40,9 güvenle *dandelion* tahmin edildi. Benzer renk/doku içeren sınıflar karışabiliyor.
- Küçük veri setinde doğruluk sınırlıdır; sınıf başına görüntü sayısı artırılarak iyileştirilebilir.
- Geliştirme fikirleri: GPU desteği (`SciSharp.TensorFlow.Redist-Windows-GPU`), veri artırma (augmentation), sürükle-bırak ile görüntü seçme.
