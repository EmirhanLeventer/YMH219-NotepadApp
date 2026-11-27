using System.Text;

namespace NotepadApp;

/// <summary>
/// Bir notu düz metin (.txt) dosyası olarak dışa aktarır.
/// Dosya hatalarını yakalamaz; çağıran form yakalayıp kullanıcıya gösterir.
/// </summary>
public static class NoteExporter
{
    public static void ExportToText(Note note, string path)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);

        writer.WriteLine(note.Title);
        writer.WriteLine(new string('=', note.Title.Length));
        writer.WriteLine("Kategori : " + note.Category);
        writer.WriteLine("Oluşturma: " + note.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
        writer.WriteLine("Düzenleme: " + note.UpdatedAt.ToString("dd.MM.yyyy HH:mm"));
        writer.WriteLine();
        writer.WriteLine(note.Content);
    }
}
