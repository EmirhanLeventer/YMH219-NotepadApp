namespace NotepadApp;

/// <summary>
/// Ana pencere. Yalnızca arayüz işleri yapar; notların listesi NoteManager sınıfındadır.
/// </summary>
public partial class MainForm : Form
{
    private readonly NoteManager _manager = new NoteManager();
    private readonly NoteStorage _storage = new NoteStorage();

    /// <summary>Düzenleme alanında açık olan not. Yeni not yazılıyorsa null.</summary>
    private Note? _currentNote;

    /// <summary>Liste yenilenirken SelectedIndexChanged olayının çalışmaması için.</summary>
    private bool _isRefreshing;

    public MainForm()
    {
        InitializeComponent();

        cmbCategory.Items.AddRange(new object[] { "Genel", "Okul", "İş", "Kişisel" });
        ClearEditor();
    }

    /// <summary>Uygulama açılınca notlar dosyadan otomatik yüklenir.</summary>
    private void MainForm_Load(object? sender, EventArgs e)
    {
        _manager.SetNotes(_storage.Load());
        RefreshList();
        SetStatus($"{_manager.Count} not yüklendi.");
    }

    /// <summary>Her değişiklikten sonra çağrılır; notlar hemen dosyaya yazılır (otomatik kaydetme).</summary>
    private void SaveToFile()
    {
        _storage.Save(_manager.Notes);
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        ClearEditor();
        lstNotes.ClearSelected();
        txtTitle.Focus();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        string category = cmbCategory.Text.Trim();

        if (title == "")
        {
            MessageBox.Show("Lütfen notun başlığını yazın.", "Başlık boş",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return;
        }

        if (category == "")
            category = "Genel";

        if (_currentNote == null)
        {
            _currentNote = _manager.Add(title, txtContent.Text, category);
            SetStatus("Yeni not eklendi: " + title);
        }
        else
        {
            _manager.Update(_currentNote, title, txtContent.Text, category);
            SetStatus("Not güncellendi: " + title);
        }

        SaveToFile();
        RefreshList();
        ShowNote(_currentNote);
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_currentNote == null)
        {
            MessageBox.Show("Silmek için listeden bir not seçin.", "Not seçilmedi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult answer = MessageBox.Show($"\"{_currentNote.Title}\" notu silinsin mi?", "Silme onayı",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        _manager.Delete(_currentNote);
        SaveToFile();
        SetStatus("Not silindi: " + _currentNote.Title);
        ClearEditor();
        RefreshList();
    }

    private void lstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isRefreshing)
            return;

        if (lstNotes.SelectedItem is Note note)
            ShowNote(note);
    }

    /// <summary>Seçilen notu düzenleme alanına yazar.</summary>
    private void ShowNote(Note note)
    {
        _currentNote = note;
        txtTitle.Text = note.Title;
        cmbCategory.Text = note.Category;
        txtContent.Text = note.Content;
        lblDates.Text = $"Oluşturma: {note.CreatedAt:dd.MM.yyyy HH:mm}    Düzenleme: {note.UpdatedAt:dd.MM.yyyy HH:mm}";
    }

    /// <summary>Düzenleme alanını yeni not için boşaltır.</summary>
    private void ClearEditor()
    {
        _currentNote = null;
        txtTitle.Clear();
        cmbCategory.Text = "Genel";
        txtContent.Clear();
        lblDates.Text = "Yeni not";
    }

    /// <summary>Not listesini yeniden doldurur, açık olan not seçili kalır.</summary>
    private void RefreshList()
    {
        _isRefreshing = true;

        lstNotes.Items.Clear();
        foreach (Note note in _manager.Notes)
            lstNotes.Items.Add(note);

        if (_currentNote != null)
            lstNotes.SelectedItem = _currentNote;

        _isRefreshing = false;
        lblCount.Text = $"Toplam: {_manager.Count} not";
    }

    private void SetStatus(string text)
    {
        lblStatus.Text = $"{DateTime.Now:HH:mm:ss} - {text}";
    }
}
