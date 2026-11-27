namespace NotepadApp;

/// <summary>
/// Notların listesini (List&lt;Note&gt;) tutar; ekleme, düzenleme ve silme işlemlerini yapar.
/// Form ve dosya bilmez.
/// </summary>
public class NoteManager
{
    private List<Note> _notes = new List<Note>();

    /// <summary>Tüm notlar, en son düzenlenen en üstte.</summary>
    public List<Note> Notes => _notes.OrderByDescending(n => n.UpdatedAt).ToList();

    public int Count => _notes.Count;

    public Note Add(string title, string content, string category, string rtf)
    {
        var note = new Note(title, content, category);
        note.Rtf = rtf;
        note.Id = NextId();
        _notes.Add(note);
        return note;
    }

    /// <summary>Notun alanlarını değiştirir ve düzenleme tarihini günceller.</summary>
    public void Update(Note note, string title, string content, string category, string rtf)
    {
        note.Title = title;
        note.Content = content;
        note.Rtf = rtf;
        note.Category = category;
        note.UpdatedAt = DateTime.Now;
    }

    public void Delete(Note note)
    {
        _notes.Remove(note);
    }

    /// <summary>
    /// Başlığında veya içeriğinde aranan metin geçen notları döndürür.
    /// category boşsa tüm kategoriler, doluysa yalnızca o kategori.
    /// </summary>
    public List<Note> Search(string text, string category)
    {
        text = text.Trim();

        return Notes.Where(n =>
                (text == "" ||
                 n.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                 n.Content.Contains(text, StringComparison.CurrentCultureIgnoreCase)) &&
                (category == "" || n.Category == category))
            .ToList();
    }

    /// <summary>Notlarda kullanılan kategoriler, alfabetik ve tekrarsız.</summary>
    public List<string> GetCategories()
    {
        return _notes.Select(n => n.Category)
                     .Where(c => c != "")
                     .Distinct()
                     .OrderBy(c => c)
                     .ToList();
    }

    /// <summary>Var olan listeyi tamamen değiştirir (dosyadan yüklerken kullanılır).</summary>
    public void SetNotes(List<Note> notes)
    {
        _notes = notes;
    }

    /// <summary>En büyük Id'nin bir fazlası; liste boşsa 1.</summary>
    private int NextId()
    {
        if (_notes.Count == 0)
            return 1;

        return _notes.Max(n => n.Id) + 1;
    }
}
