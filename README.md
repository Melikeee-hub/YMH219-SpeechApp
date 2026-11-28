# YMH219-SpeechApp

C# Windows Forms (.NET Framework) ve `System.Speech` kütüphanesi kullanılarak geliştirilmiş **Sesli Okuma (Text-to-Speech)** ve **Mikrofon ile Konuşma Tanıma (Speech-to-Text)** uygulaması.

## Özellikler
- **Metin Seslendirme (`SpeechSynthesizer`):** Metin alanına girilen ifadeleri sesli okuma, duraklatma/devam ettirme ve metni temizleme.
- **Mikrofonla Konuşma Tanıma (`SpeechRecognitionEngine`):** Mikrofon dinleme sürecini başlatma, durdurma ve durum etiketini güncelleme.
- **Lacivert & Buz Mavisi Tema:** Kod üzerinden (`TemayiUygula` ve `ButonGrubunuStillendir`) uygulanan özel renk paleti ve buton stilleri.
- **Kaynak Yönetimi:** Pencere kapatılırken (`OnFormClosing`) konuşma ve tanıma nesnelerinin güvenli biçimde temizlenmesi.

## Depo Yapısı
- `YMH219_SpeechApp.slnx`: Visual Studio çözüm dosyası.
- `YMH219_KonusmaUygulamasi/`: Proje dosyaları ve `Form1.cs` kaynak kodu.
- `goruntu1.png` & `goruntu2.png`: Uygulama arayüzü ve kontrol durumlarına ait ekran görüntüleri.
- `.gitignore` & `.gitattributes`: Git sürüm kontrol yapılandırma dosyaları.

## Ekran Görüntüleri

### 1. Arayüz ve Metin Görünümü (`goruntu1.png`)
![Uygulama Arayüzü](goruntu1.png)

### 2. Buton Etkileşimi ve Durum Göstergesi (`goruntu2.png`)
![Buton Etkileşimi ve Durum](goruntu2.png)

## Gereksinimler ve Çalıştırma
1. Windows işletim sistemi ve Visual Studio (.NET Framework desteği ile).
2. Projede `System.Speech` referansının ekli olması.
3. Konuşma tanıma için Windows'ta konuşma tanıma dil paketi ve mikrofon erişim izni.
4. Repoyu klonlayıp `YMH219_SpeechApp.slnx` dosyasını Visual Studio ile açın ve **Derle > Çözümü Derle** (`Ctrl + Shift + B`) ile çalıştırın.

   
 ## Geliştirici Bilgileri
- **Ad Soyad:** Melike Keke
- **Öğrenci Numarası:** 250541003
- **Ders:** YMH219
