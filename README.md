# YMH 219 - ML.NET ile Görüntü Sınıflandırma (ImageClassifier)

**Ders:** YMH 219 - Nesne Tabanlı Programlama (C# .NET 8.0 WinForms)  
**Öğrenci:** Abdullah Gümüş (`agumusfu`)  
**Öğrenci Numarası:** 250542016

---

## Proje Hakkında

Bu proje, **Microsoft.ML (ML.NET)** kullanılarak etiketli görüntü veri seti üzerinde çoklu sınıf görüntü sınıflandırma modeli eğiten ve eğitilen model üzerinden tekli/toplu görüntü tahmini gerçekleştiren bir Windows Forms masaüstü uygulamasıdır.

---

## Ekran Görüntüleri

### Tekli Görüntü Tahmini ve Sınıf Olasılık Skorları
![Tekli Görüntü Tahmini](docs/screenshots/single_prediction.png)

### Klasör Toplu Tahmin ve Sonuç Geçmişi
![Toplu Görüntü Tahmini](docs/screenshots/batch_prediction.png)

---

## Kullanılan Teknoloji ve NuGet Paketleri

- **Platform:** C# / .NET 8.0 (`net8.0-windows`) Windows Forms
- **NuGet Paketi:** `Microsoft.ML` (`3.0.1`)
- **Algoritma:** `LbfgsMaximumEntropy` çoklu sınıf sınıflandırıcı (`16x16` normalize parlaklık, şekil silüeti ve kenar gradyanı 768 boyutlu öznitelik vektörü)
- **Dosya İşlemleri:** `System.IO.StreamWriter` (tahmin sonuçlarını `.txt` dosyasına kaydetme)

---

## Kullanılan Veri Seti ve Eğitim Ortamı

- **Veri Seti:** Uygulama ile birlikte gelen `ImageClassifier/Dataset/` klasöründe **4 kategori** (`Daire`, `Kare`, `Ucgen`, `Yildiz`) ve her kategoride 15 adet olmak üzere toplam **60 adet** etiketli görüntü bulunmaktadır. Ayrıca `Modeli Eğit` butonu ile kullanıcı kendi etiketli klasör veri setini seçip modeli yeniden eğitebilir.
- **Eğitim Ortamı:** CPU üzerinde (`MLContext`) %80 eğitim / %20 doğrulama ayrımıyla 1 saniyenin altında eğitilir ve eğitilen model `%LocalAppData%\YMH219-ImageClassifier\image_classifier_model.zip` olarak kaydedilir.

---

## Proje Yapısı

```text
YMH219-ImageClassifier/
├── .gitignore
├── README.md
├── docs/
│   └── screenshots/
│       ├── single_prediction.png
│       └── batch_prediction.png
└── ImageClassifier/
    ├── ImageClassifier.csproj
    ├── app.ico
    ├── Program.cs
    ├── MainForm.cs
    ├── MainForm.Designer.cs
    ├── Dataset/                         # 4 kategorili (Daire, Kare, Ucgen, Yildiz) 60 etiketli görüntü
    ├── Models/
    │   ├── ImageInput.cs                # 768 boyutlu ML.NET görüntü öznitelik modeli
    │   └── ImagePrediction.cs           # Tahmin çıktısı ve güven skorları modeli
    └── Services/
        ├── ImageClassifierService.cs    # ML.NET model eğitimi, yükleme, tekli/toplu tahmin
        └── ResultExportService.cs       # Tahmin sonuçlarını .txt dosyasına aktarma servisi
```

---

## Uygulamanın Temel Özellikleri

- **Otomatik Model Eğitimi & Yükleme:** Uygulama ilk açılışta yerleşik veri setiyle ML.NET modelini eğitir ve diske kaydeder; sonraki açılışlarda doğrudan eğitilmiş modeli yükler.
- **Görüntü Seç & Tahmin Et:** Seçilen görüntüyü `PictureBox` içinde gösterir, tahmin edilen kategoriyi ve yüzde güven skorunu ekrana yansıtır.
- **Tüm Sınıfların Güven Skorları:** Her kategori için Softmax olasılık dağılımını listeler.
- **Klasör Toplu Tahmin:** Seçilen bir klasördeki tüm görüntüleri analiz edip sonuç listesine ekler.
- **Sonuçları Kaydetme:** Tekli veya toplu tahmin sonuçlarını tüm sınıf skorlarıyla birlikte `.txt` dosyasına aktarır.
- **Hata Yönetimi:** Geçersiz/bozuk görüntü dosyaları, eksik model veya yetersiz veri seti klasörleri için kullanıcıya anlaşılır hata mesajları gösterir.

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10/11
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Derleme ve Çalıştırma

```powershell
dotnet build ImageClassifier/ImageClassifier.csproj
dotnet run --project ImageClassifier/ImageClassifier.csproj
```

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- Model CPU üzerinde hafif ve hızlı çalışacak şekilde `16x16` RGB piksel öznitelikleri ve `LbfgsMaximumEntropy` kullanır; yüksek çözünürlüklü karmaşık fotoğraflarda doğruluk için `Modeli Eğit` üzerinden daha fazla örnek eklenmesi önerilir.
- Eğitim ve model dosyaları yerel olarak işlenir ve `%LocalAppData%\YMH219-ImageClassifier\` dizininde saklanır.
