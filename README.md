# HumanType

Yapıştırdığın metni, atadığın tuşa bastığında insan gibi harf harf yazan küçük bir Windows uygulaması.

**Yapımcı:** Kalradia Team - berk0-07

## Özellikler

- Başlat, duraklat/devam ve durdur için ayrı ayrı tuş atama (Ctrl, Alt, Shift birleşimleri dahil)
- Ayarlanabilir hız (dakikada 60-1200 karakter)
- İnsanlaştırıcı: düzensiz hız ve noktalama sonrası duraklamalar
- İsteğe bağlı yazım hatası yapıp düzeltme
- Hedef pencere değişirse yazmayı durdurma
- Koyu tema, yönetici izni istemeyen kurulum

## Kurulum

1. [Releases](../../releases) sayfasından `HumanType-Setup.exe` dosyasını indir.
2. Çalıştır ve sihirbazı tamamla.

Gereksinim: Windows 10 veya 11 (.NET Framework 4).

Dosya imzasız olduğu için SmartScreen ya da antivirüs uyarı verebilir.

## Kullanım

1. Metni uygulamaya yapıştır.
2. Gerekirse "Tuş ata" düğmesine basıp yeni tuşu belirle.
3. Yazılacak yere tıkla ve başlatma tuşuna bas.

| İşlem | Varsayılan tuş |
|---|---|
| Başlat | F8 |
| Duraklat / Devam | F9 |
| Durdur | Esc |

## Kaynaktan derleme

`derle.bat` dosyasını çalıştır; Windows'taki C# derleyicisiyle `HumanType.exe` oluşur.

Setup dosyası için [NSIS](https://nsis.sourceforge.io) kurup `setup.nsi` dosyasını derle.

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `HumanType.cs` | Uygulamanın kodu |
| `setup.nsi` | Kurulum betiği |
| `derle.bat` | Derleme betiği |
| `logo.ico` | Uygulama simgesi |

## Sorumlu kullanım

Yalnızca otomatik yazmaya izin verilen yerlerde kullan.

## Lisans

MIT - ayrıntılar `LICENSE.txt` dosyasında.
