# LessonProject — InLesson9

C# ve Windows Forms ile hazırlanmış iki ders uygulaması: toplu taşıma aracı yönetimi ve hayvan ses dosyalarının seçilip çalınması. İki uygulama aynı `InLesson9.csproj` projesinde, farklı formlar üzerinden çalışır.

## Ödevin Amacı

Nesne yönelimli programlamada ortak özellikleri ve zorunlu davranışları tanımlamak; oluşturulan sınıfları Windows Forms arayüzüyle haberleştirmek.

| Soru | Konu | Ödevde istenen tasarım |
| --- | --- | --- |
| 1 | Otobüs ve metro yönetimi | Ortak özellik ve davranışları interface ile tanımlamak |
| 2 | Köpek ve ördek sesleri | Ortak `Hayvan` abstract sınıfı ve zorunlu `SesCikar()` metodu kullanmak |

## 1. Toplu Taşıma Uygulaması

**Ekran:** `Form1`

Mevcut arayüzde metro veya otobüs seçilerek kapasite, güzergâh ve ücret bilgileriyle araç oluşturulur. Metro ve otobüs nesneleri ayrı listelerde tutulur; listeleme işlemiyle araç bilgileri ekranda gösterilir. Bu ekrandan hayvan uygulamasına geçilebilir.

### Kullanım

1. Araç türünü **Metro** veya **Otobüs** olarak seçin.
2. Kapasite, ücret ve güzergâh bilgilerini girin. Kapasite tam sayı, ücret sayısal bir değer olmalıdır.
3. Araç ekleme işlemini çalıştırın.
4. Listeleme işlemiyle eklenen araçları görüntüleyin.

### Ödevde İstenen Davranışlar

- Ortak bir interface, kapasite ve güzergâh bilgilerini ve zorunlu metotları tanımlamalıdır.
- `Otobus` ve `Metro`, `YolcuAl()` ve `UcretTahsilEt()` metotlarını kendi davranışlarıyla uygulamalıdır.
- Otobüste kart okuma, metroda turnike kullanımı temsil edilmelidir.
- Arayüz, seçilen aracın metotlarını ortak interface üzerinden çağırabilmelidir.
- Doğrudan genel bir `TasimaAraci` nesnesi oluşturulmamalıdır.

## 2. Hayvan Ses Uygulaması

**Ekran:** `Form2`

Mevcut arayüzde hayvanın türü ve adı girilir, bilgisayardan bir WAV dosyası seçilir ve hayvan listeye eklenir. Listeden seçilen hayvana ait ses dosyası `SoundPlayer` ile çalınır.

### Kullanım

1. Hayvan türünü seçin ve adını yazın.
2. Ses dosyası seçme işlemiyle bir **`.wav`** dosyası belirleyin.
3. Hayvanı listeye ekleyin.
4. Listeden bir hayvan seçin.
5. Ses çalma işlemini çalıştırın.

Ses çalınmadan önce listeden hayvan seçilip seçilmediği ve kayıtlı ses yolunun boş olup olmadığı kontrol edilir.

### Ses Dosyaları ve Kayıtlar

- Mevcut oynatıcı WAV dosyaları içindir; MP3 dosyaları desteklenmez.
- Dosya seçme işlemi mikrofon kaydı yapmaz; mevcut ses dosyasının yolunu hayvan bilgisine ekler.
- Seçilen dosyanın bilgisayarda erişilebilir konumda bulunması gerekir.
- Hayvan ve araç listeleri bellekte tutulur. Veritabanına veya dosyaya kalıcı kayıt yapılmaz.

### Ödevde İstenen Davranışlar

- `Hayvan`, doğrudan nesnesi oluşturulamayan bir abstract sınıf olmalıdır.
- `SesCikar()`, abstract bir metot olarak tanımlanmalıdır.
- `Kopek` ve `Ordek`, bu sınıftan türemeli ve `SesCikar()` metodunu `override` etmelidir.
- Arayüz, seçilen hayvana `Hayvan` referansı üzerinden `SesCikar()` komutunu verebilmelidir.

## Ödev Gereksinimlerinin Mevcut Durumu

| Gereksinim | Depodaki mevcut yapı |
| --- | --- |
| Taşıma araçlarında interface | `TasimaAraci` şu anda abstract sınıftır; interface henüz tanımlanmamıştır. |
| Araca özgü zorunlu metotlar | `YolcuAl()` ve `UcretTahsil()` metotları bulunur. Interface sözleşmesine bağlanmaları, ücret metodunun ödevdeki `UcretTahsilEt()` adıyla düzenlenmesi ve UI üzerinden çağrılmaları gerekir. |
| Hayvanlarda abstract sınıf | `Hayvan` şu anda normal bir sınıftır. `Kopek` ve `Ordek` alt sınıfları henüz bulunmaz. |
| Polimorfik ses çalma | Mevcut `Sescikar()` metodu mesaj gösterir. Dosya çalma işlemi doğrudan `Form2` içinde yapılır; abstract `SesCikar()` ve alt sınıf uygulamalarına bağlanması gerekir. |

## Kullanılan Teknolojiler

- C#
- .NET 10 — `net10.0-windows`
- Windows Forms
- `System.Media.SoundPlayer`
- `OpenFileDialog`
- `List<T>`

## Proje Dosyaları

| Dosya | Görevi |
| --- | --- |
| `InLesson9.csproj` | Proje ayarları ve hedef framework |
| `Program.cs` | Uygulamayı `Form1` ile başlatır |
| `Form1.cs` | Taşıma araçlarını ekleme ve listeleme işlemleri |
| `TasimaAraci.cs` | Taşıma aracı, metro ve otobüs sınıfları |
| `Form2.cs` | Hayvan ekleme, ses dosyası seçme ve çalma işlemleri |
| `Hayvan.cs` | Hayvan türü, adı ve ses dosyası yolu |
| `Form1.Designer.cs`, `Form2.Designer.cs` | Formların arayüz bileşenleri ve olay bağlantıları |
| `Form1.resx`, `Form2.resx` | Form kaynakları |

## Çalıştırma

Windows üzerinde .NET 10 SDK ve bu hedefi destekleyen, **.NET masaüstü geliştirme** iş yükü kurulu bir Visual Studio sürümü gerekir.

1. Depoyu indirin veya klonlayın.
2. Visual Studio'da `InLesson9.csproj` dosyasını açın.
3. Projeyi derleyin ve **F5** ile çalıştırın.
4. Uygulama `Form1` ile açılır; ilgili geçiş butonuyla `Form2` açılabilir.

Alternatif olarak, proje klasöründe terminalden çalıştırılabilir:

```powershell
dotnet run --project InLesson9.csproj
```

## Teslim ve Ekran Görüntüleri

Her iki uygulamanın GitHub bağlantıları ve gerçek çalışma ekranlarının görüntüleri ders sistemine yüklenmelidir.

- [Toplu taşıma uygulaması — Form1.cs](https://github.com/ManRooster/LessonProject/blob/master/Form1.cs)
- [Hayvan ses uygulaması — Form2.cs](https://github.com/ManRooster/LessonProject/blob/master/Form2.cs)

Ekran görüntülerinde taşıma aracının eklenip listelenmesi ve hayvanın ses dosyasıyla birlikte eklenip seçilmesi gösterilebilir. Ses çalma işlemi ayrıca uygulama çalıştırılarak kontrol edilmelidir. Ekran görüntüleri henüz depoya eklenmemiştir.
