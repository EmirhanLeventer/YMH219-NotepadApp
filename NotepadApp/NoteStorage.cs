using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace NotepadApp;

/// <summary>
/// Notları JSON dosyasına yazar ve dosyadan okur (System.Text.Json ile serileştirme).
/// </summary>
public class NoteStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,                                // dosya alt alta, okunaklı yazılsın
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) // Türkçe harfler kaçış kodu olarak değil, olduğu gibi yazılsın
    };

    /// <summary>Varsayılan dosya: %AppData%\YMH219-NotepadApp\notlar.json</summary>
    public string FilePath { get; set; }

    public NoteStorage()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-NotepadApp");
        FilePath = Path.Combine(folder, "notlar.json");
    }

    /// <summary>Varsayılan dosyadan okur. Dosya yoksa boş liste döner.</summary>
    public List<Note> Load()
    {
        if (!File.Exists(FilePath))
            return new List<Note>();

        return LoadFrom(FilePath);
    }

    /// <summary>Varsayılan dosyaya yazar.</summary>
    public void Save(List<Note> notes)
    {
        SaveTo(FilePath, notes);
    }

    /// <summary>
    /// Verilen dosyadan notları okur.
    /// Dosya bozuksa JsonException, okunamıyorsa IOException fırlatır (form yakalar).
    /// </summary>
    public List<Note> LoadFrom(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? new List<Note>();
    }

    public void SaveTo(string path, List<Note> notes)
    {
        // Klasör yoksa oluşturulur (ilk çalıştırmada AppData altında klasör yoktur).
        string? folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        string json = JsonSerializer.Serialize(notes, JsonOptions);
        File.WriteAllText(path, json);
    }

    /// <summary>
    /// Bozuk dosyayı silmek yerine adını değiştirir (notlar.json.bozuk),
    /// böylece içindeki yazılar kaybolmaz ve uygulama boş bir dosyayla devam edebilir.
    /// Yedeğin yolunu döndürür.
    /// </summary>
    public string BackupCorruptFile()
    {
        string backupPath = FilePath + ".bozuk";
        File.Copy(FilePath, backupPath, true);   // true: eski yedek varsa üzerine yaz
        File.Delete(FilePath);
        return backupPath;
    }
}
