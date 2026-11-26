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

    /// <summary>
    /// Notları dosyadan okur. Dosya yoksa boş liste döner.
    /// </summary>
    public List<Note> Load()
    {
        if (!File.Exists(FilePath))
            return new List<Note>();

        string json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? new List<Note>();
    }

    public void Save(List<Note> notes)
    {
        // Klasör yoksa oluşturulur (ilk çalıştırmada AppData altında klasör yoktur).
        string? folder = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        string json = JsonSerializer.Serialize(notes, JsonOptions);
        File.WriteAllText(FilePath, json);
    }
}
