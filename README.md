# YMH219 — Not Defteri (File I/O + Serileştirme)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **Windows Forms** ile yapılmış, notları
bilgisayarda kalıcı olarak saklayan basit bir not defteri uygulamasıdır. Notlar **System.Text.Json** ile
**JSON** biçiminde dosyaya serileştirilir ve uygulama açılırken otomatik olarak yüklenir. Uygulama
kapatılıp açılsa bile kullanıcının notları korunur.

## Kullanılan Teknolojiler

- **C# / .NET 8** (`net8.0-windows`)
- **Windows Forms**: `TextBox`, `RichTextBox`, `ListBox`, `ComboBox`, `Button`, `MenuStrip`, `StatusStrip`
- **System.IO**: `File`, `StreamWriter`, `Directory`, `Path`
- **System.Text.Json** ile serileştirme / ters serileştirme
- Ek **NuGet paketi kullanılmamıştır** (yalnızca .NET'in yerleşik kütüphaneleri)

## Temel Özellikler

- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme** (silmeden önce onay)
- Her notta **oluşturma ve düzenleme tarihi**; liste en son düzenlenen not en üstte olacak şekilde sıralanır
- Notlar `List<Note>` koleksiyonunda tutulur ve **JSON dosyasına** kaydedilir
- Uygulama açılınca notlar **otomatik yüklenir**, her değişiklikte **otomatik kaydedilir**
- Seçili notu **.txt dosyası olarak dışa aktarma**
- Tüm notları istenen bir JSON dosyasına **kaydetme** ve bir JSON dosyasından **yükleme**
- **Arama:** başlıkta veya içerikte geçen kelimeye göre anlık süzme
- **Kategori:** her nota kategori verilebilir (Genel, Okul, İş, Kişisel veya yeni bir kategori); kategoriye göre filtreleme
- **Biçimlendirme:** RichTextBox'ta seçili yazıyı kalın / italik / altı çizili yapma (biçim notla birlikte saklanır)
- Kaydedilmemiş değişiklik varsa başka nota geçerken veya kapatırken **uyarı** (Evet / Hayır / İptal)
- Menü ve kısayol tuşları: **Ctrl+N** yeni not, **Ctrl+S** kaydet, **Ctrl+O** dosyadan yükle,
  **Ctrl+E** .txt dışa aktar, **Ctrl+B / Ctrl+I / Ctrl+U** kalın / italik / altı çizili

### Hata Yönetimi

- Not dosyası **yoksa** (ilk çalıştırma) boş bir listeyle başlanır
- Not dosyası **bozuksa** uygulama kapanmaz; dosyanın yedeği `notlar.json.bozuk` adıyla alınır ve kullanıcı uyarılır
- Dosya okunamaz/yazılamazsa (izin yok, dosya kullanımda vb.) **anlaşılır bir hata mesajı** gösterilir
- Yüklenmek istenen dosya geçerli bir not dosyası değilse mevcut notlar değişmez
- Başlığı boş bir not kaydedilemez

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows ve [.NET 8 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022).

**Komut satırı ile:**
```bash
dotnet run --project NotepadApp
```

**Visual Studio ile:** `NotepadApp.sln` dosyasını açıp **F5** ile çalıştırın.

Notlar şu dosyada saklanır: `%AppData%\YMH219-NotepadApp\notlar.json`

## Ekran Görüntüleri

**Ana ekran: not listesi ve biçimlendirilmiş not**
![Ana ekran](screenshots/1_ana_ekran.png)

**Kategoriye göre filtreleme**
![Kategori filtresi](screenshots/2_kategori_filtre.png)

**Arama**
![Arama](screenshots/3_arama.png)

## Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Sorumluluk |
|-------|------------|
| `Note.cs` | Tek bir not: `Id`, `Title`, `Content`, `Rtf`, `Category`, `CreatedAt`, `UpdatedAt` |
| `NoteManager.cs` | `List<Note>` koleksiyonu: ekleme, düzenleme, silme, arama, kategori listesi |
| `NoteStorage.cs` | Notları JSON dosyasına yazma / dosyadan okuma, bozuk dosyayı yedekleme |
| `NoteExporter.cs` | Bir notu `.txt` dosyasına yazma (`StreamWriter`) |
| `MainForm.cs` | Arayüz: liste, düzenleme alanı, butonlar, menü, arama ve filtre, hata mesajları |

## Bilinen Sınırlamalar

- Windows Forms kullandığı için yalnızca **Windows**'ta çalışır.
- "Dosyadan Yükle" mevcut notların **yerine** dosyadaki notları yükler (birleştirme yapmaz).
- Yalnızca biçim değişikliği (ör. bir kelimeyi kalın yapmak) "kaydedilmemiş değişiklik" uyarısı vermez; Kaydet'e basılmalıdır.
- Biçimlendirme kalın, italik ve altı çizili ile sınırlıdır; `.txt` dışa aktarmada biçim kaybolur (düz metin).

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
