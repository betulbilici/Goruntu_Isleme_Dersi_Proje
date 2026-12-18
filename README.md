# Görüntü İşleme Dersi Ödev Projesi

Bu proje, Görüntü İşleme dersi kapsamında **Hafta 1 – Hafta 10** arasındaki tüm ödev ve araştırma uygulamalarını tek bir masaüstü arayüzünde toplayan C# Windows Forms uygulamasıdır.

## Teknoloji Yığını
- **.NET 8.0** (`net8.0-windows`, Windows Forms)
- **System.Drawing** (saf piksel ve matris tabanlı görüntü işleme)
- **OpenCvSharp4** (kamera/video yakalama ve belirli haftalardaki yardımcı işlemler)

## Derleme ve Çalıştırma
```powershell
cd GoruntuIsleme\GoruntuIsleme
dotnet build
dotnet run
```
*(Visual Studio üzerinden `GoruntuIsleme\GoruntuIsleme.slnx` dosyasını açarak da doğrudan çalıştırabilirsiniz.)*

## Proje Mimarisi
- **`Form1.cs`:** Ana menü ekranı. Hafta 1–10 başlıklarını ve alt ödevlere hızlı erişim menüsünü içerir.
- **`FormGezintiYardimcisi.cs`:** Ortak açık mavi-beyaz tema, üst gezinti barı, sağ kontrol paneli, form geçiş yönetimi (`FormGecisYap`, `AnaFormaDon`) ve pencere kapatma yaşam döngüsünü yönetir.
- **`BitmapYardimcisi.cs`:** Saf `Bitmap` tabanlı temel görüntü işleme yardımcıları (gri ton, Otsu eşikleme, Gaussian, morfoloji, Canny, Sobel, bağlı bileşen etiketleme) ve `OrnekGorseller` yükleyicisini barındırır.
- **`OrnekGorseller/`:** Ödevlerde kullanılan test görüntüleri (derleme sırasında çıktı dizinine otomatik kopyalanır).

## Hafta Kapsamı (Hafta 1 – Hafta 10)
- **Hafta 1:** Matris oluşturma, ikili daire, örnekleme/nicemleme, mozaik, yapay/gri kanal gösterimi, RGB sıralama, bit derinliği.
- **Hafta 2:** Parlaklık, çift/6 sürgülü eşikleme, histogram sıkıştırma ve kontrast germe, poligon ROI, renklendirme, gece görüş, 16M renk spektrumu.
- **Hafta 3:** Taşıma, aynalama, kaydırma (shear), büyütme/küçültme, kırpma, döndürme ve alias boşluk doldurma.
- **Hafta 4:** Perspektif düzeltme (Gauss-Jordan) ve alias giderme.
- **Hafta 5:** Mean, Median, Gauss, Conservative/Crimmins, buzlu cam, σ analizi, poligon odak, Blur Tool, Mod ve Piramit filtreleri.
- **Hafta 6:** Unsharp Masking (Mean/Median/Gauss), kademeli netleştirme, normalizasyonlu netleştirme, bölgesel ve otomatik netleştirme/bulanıklaştırma.
- **Hafta 7:** Sobel, Prewitt, Canny, bulanıklaştırma/aşındırma kenarları, Compass (Prewitt, Kirsch, Robinson) açı/yön analizi ve Seam Carving.
- **Hafta 8:** Ceviz/fındık tanıma ve sayma, arka plan çıkarma/montaj, 9'luk Kare vs 5'lik Artı morfoloji, madeni para sayma ve yazı/tura tespiti.
- **Hafta 9:** Gece görüş kamerası (+ Gamma), gölgeli belge okuma, ölçekli görüntü toplama, HIPR2 operatörleri (Logaritma, Histogram Eşitleme, Fourier, Frekans Filtreleri), bantta ürün ayırma, foto-kapan ve hareket/yansıma uygulamaları.
- **Hafta 10:** Mantıksal operatörler, bit dilimleme, bit sıfırlama ve bit kaydırma (Bit Shift).
