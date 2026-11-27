namespace NotepadApp;

/// <summary>
/// Tek bir not: başlık, içerik, kategori ve tarih bilgileri.
/// </summary>
public class Note
{
    /// <summary>Her notun benzersiz numarası (listeden seçince doğru notu bulmak için).</summary>
    public int Id { get; set; }
    public string Title { get; set; } = "";
    /// <summary>İçeriğin düz metin hâli (arama ve .txt dışa aktarma için).</summary>
    public string Content { get; set; } = "";
    /// <summary>İçeriğin biçimli hâli (kalın, italik...) RTF olarak. Eski notlarda boş olabilir.</summary>
    public string Rtf { get; set; } = "";
    public string Category { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    /// <summary>JSON'dan geri okurken System.Text.Json parametresiz kurucuyu kullanır.</summary>
    public Note()
    {
    }

    public Note(string title, string content, string category)
    {
        Title = title;
        Content = content;
        Category = category;
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
    }

    /// <summary>Listede görünecek hâli, ör: Alışveriş listesi (26.11.2026 18:40)</summary>
    public override string ToString()
    {
        return $"{Title} ({UpdatedAt:dd.MM.yyyy HH:mm})";
    }
}
