using System.Text.Json;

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

    private const string AllCategoriesText = "Tümü";
    private static readonly string[] DefaultCategories = { "Genel", "Okul", "İş", "Kişisel" };

    /// <summary>
    /// İçerik kutusunda yazmaya başlandı mı? false iken Tab bir sonraki kontrole geçer (gezinme),
    /// true iken metne sekme ekler (yazma).
    /// </summary>
    private bool _isWritingContent;

    public MainForm()
    {
        InitializeComponent();

        ClearEditor();
    }

    // İçerik kutusuna (Tab ile veya fareyle) her girişte önce "gezinme" kabul edilir.
    private void txtContent_Enter(object? sender, EventArgs e)
    {
        _isWritingContent = false;
    }

    // Fareyle metnin içine tıklandıysa veya bir harf yazıldıysa artık "yazma" durumundayız.
    private void txtContent_MouseDown(object? sender, MouseEventArgs e)
    {
        _isWritingContent = true;
    }

    private void txtContent_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != '\t')
            _isWritingContent = true;
    }

    /// <summary>Gezinirken gelen Tab sekme eklemez, odağı sonraki (Shift+Tab ile önceki) kontrole taşır.</summary>
    private void txtContent_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Tab && !e.Control && !_isWritingContent)
        {
            SelectNextControl(txtContent, !e.Shift, true, true, true);
            e.SuppressKeyPress = true;   // sekme karakteri metne eklenmesin
        }
    }

    /// <summary>Uygulama açılınca notlar dosyadan otomatik yüklenir.</summary>
    private void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _manager.SetNotes(_storage.Load());
            SetStatus($"{_manager.Count} not yüklendi.");
        }
        catch (JsonException)
        {
            // Dosya bozuk (ör. elle değiştirilmiş): yedeğini al, boş listeyle devam et.
            string message = "Not dosyası bozuk olduğu için okunamadı. Boş bir not listesiyle başlanıyor.";
            try
            {
                message += "\n\nBozuk dosyanın yedeği: " + _storage.BackupCorruptFile();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                message += "\n\nBozuk dosyanın yedeği alınamadı: " + ex.Message;
            }
            MessageBox.Show(message, "Bozuk dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetStatus("Bozuk dosya yedeklendi, boş listeyle başlandı.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Not dosyası okunamadı: " + ex.Message);
        }

        RefreshList();
    }

    /// <summary>
    /// Her değişiklikten sonra çağrılır; notlar hemen dosyaya yazılır (otomatik kaydetme).
    /// Yazılamazsa kullanıcıya bildirir, notlar bellekte kalır.
    /// </summary>
    private void SaveToFile()
    {
        try
        {
            _storage.Save(_manager.Notes);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Notlar dosyaya kaydedilemedi: " + ex.Message);
        }
    }

    /// <summary>Tüm notları kullanıcının seçtiği bir JSON dosyasına kaydeder (yedek almak için).</summary>
    private void btnSaveFile_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog();
        dialog.Filter = "JSON dosyası (*.json)|*.json";
        dialog.FileName = "notlar_yedek.json";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _storage.SaveTo(dialog.FileName, _manager.Notes);
            SetStatus($"{_manager.Count} not kaydedildi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Dosya kaydedilemedi: " + ex.Message);
        }
    }

    /// <summary>Seçilen JSON dosyasındaki notları yükler (mevcut notların yerine).</summary>
    private void btnLoadFile_Click(object? sender, EventArgs e)
    {
        if (!ConfirmUnsavedChanges())
            return;

        using var dialog = new OpenFileDialog();
        dialog.Filter = "JSON dosyası (*.json)|*.json";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        List<Note> notes;
        try
        {
            notes = _storage.LoadFrom(dialog.FileName);
        }
        catch (JsonException)
        {
            ShowError("Seçilen dosya geçerli bir not dosyası değil (bozuk veya farklı biçimde).");
            return;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Dosya okunamadı: " + ex.Message);
            return;
        }

        DialogResult answer = MessageBox.Show($"Dosyada {notes.Count} not var. Mevcut notların yerine bunlar yüklensin mi?",
                                              "Yükleme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        _manager.SetNotes(notes);
        SaveToFile();
        ClearEditor();
        RefreshList();
        SetStatus($"{notes.Count} not yüklendi: {Path.GetFileName(dialog.FileName)}");
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        if (!ConfirmUnsavedChanges())
            return;

        ClearEditor();
        lstNotes.ClearSelected();
        txtTitle.Focus();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        SaveCurrentNote();
    }

    /// <summary>
    /// Düzenleme alanındaki notu kaydeder (yeni ise ekler, değilse günceller).
    /// Başlık boşsa kaydetmez ve false döndürür.
    /// </summary>
    private bool SaveCurrentNote()
    {
        string title = txtTitle.Text.Trim();
        string category = cmbCategory.Text.Trim();

        if (title == "")
        {
            MessageBox.Show("Lütfen notun başlığını yazın.", "Başlık boş",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return false;
        }

        if (category == "")
            category = "Genel";

        if (_currentNote == null)
        {
            _currentNote = _manager.Add(title, txtContent.Text, category, txtContent.Rtf ?? "");
            SetStatus("Yeni not eklendi: " + title);
        }
        else
        {
            _manager.Update(_currentNote, title, txtContent.Text, category, txtContent.Rtf ?? "");
            SetStatus("Not güncellendi: " + title);
        }

        SaveToFile();
        RefreshList();
        ShowNote(_currentNote);
        return true;
    }

    /// <summary>Düzenleme alanında kaydedilmemiş bir değişiklik var mı?</summary>
    private bool HasUnsavedChanges()
    {
        string title = txtTitle.Text.Trim();

        // Yeni not: bir şey yazıldıysa değişiklik var demektir.
        if (_currentNote == null)
            return title != "" || txtContent.Text.Trim() != "";

        return title != _currentNote.Title
            || txtContent.Text != _currentNote.Content
            || cmbCategory.Text.Trim() != _currentNote.Category;
    }

    /// <summary>
    /// Kaydedilmemiş değişiklik varsa kullanıcıya sorar.
    /// Evet: kaydet ve devam et, Hayır: kaydetmeden devam et, İptal: devam etme (false).
    /// </summary>
    private bool ConfirmUnsavedChanges()
    {
        if (!HasUnsavedChanges())
            return true;

        DialogResult answer = MessageBox.Show("Bu notta kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
                                              "Kaydedilmemiş değişiklik",
                                              MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
        if (answer == DialogResult.Yes)
            return SaveCurrentNote();

        return answer == DialogResult.No;
    }

    /// <summary>Pencere kapanırken kaydedilmemiş değişiklik varsa sorulur; İptal denirse kapanmaz.</summary>
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmUnsavedChanges())
            e.Cancel = true;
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

    private void menuExit_Click(object? sender, EventArgs e)
    {
        Close();
    }

    /// <summary>Seçili notu .txt dosyası olarak dışa aktarır.</summary>
    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (_currentNote == null)
        {
            MessageBox.Show("Dışa aktarmak için listeden bir not seçin.", "Not seçilmedi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog();
        dialog.Filter = "Metin dosyası (*.txt)|*.txt";
        dialog.FileName = MakeFileName(_currentNote.Title) + ".txt";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            NoteExporter.ExportToText(_currentNote, dialog.FileName);
            SetStatus("Dışa aktarıldı: " + Path.GetFileName(dialog.FileName));
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Dosya yazılamadı: " + ex.Message);
        }
    }

    /// <summary>Başlıktaki dosya adında kullanılamayan karakterleri (\ / : * ? " vb.) alt çizgiyle değiştirir.</summary>
    private static string MakeFileName(string title)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            title = title.Replace(c, '_');
        return title;
    }

    // Arama kutusuna her harf yazıldığında veya kategori seçildiğinde liste süzülür.
    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        RefreshList();
    }

    private void cmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isRefreshing)
            RefreshList();
    }

    private void lstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isRefreshing)
            return;

        if (lstNotes.SelectedItem is not Note note || note == _currentNote)
            return;

        // Açık notta kaydedilmemiş değişiklik varsa önce sorulur.
        // İptal denirse eski not seçili kalır.
        if (!ConfirmUnsavedChanges())
        {
            RefreshList();
            return;
        }

        ShowNote(note);
        RefreshList();   // kaydedildiyse sıralama değişmiş olabilir, seçim yeni notta kalır
    }

    /// <summary>Seçilen notu düzenleme alanına yazar.</summary>
    private void ShowNote(Note note)
    {
        _currentNote = note;
        txtTitle.Text = note.Title;
        cmbCategory.Text = note.Category;
        ShowContent(note);
        lblDates.Text = $"Oluşturma: {note.CreatedAt:dd.MM.yy HH:mm}   Düzenleme: {note.UpdatedAt:dd.MM.yy HH:mm}";
    }

    /// <summary>Not biçimliyse RTF hâli, değilse düz metni gösterilir.</summary>
    private void ShowContent(Note note)
    {
        if (string.IsNullOrEmpty(note.Rtf))
        {
            txtContent.Text = note.Content;
            return;
        }

        try
        {
            txtContent.Rtf = note.Rtf;
        }
        catch (ArgumentException)
        {
            // RTF bozuksa (ör. dosya elle değiştirilmiş) en azından düz metin gösterilir.
            txtContent.Text = note.Content;
        }
    }

    // Biçim menüsü: seçili yazıya kalın / italik / altı çizili uygular veya kaldırır.
    private void menuBold_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Bold);
    private void menuItalic_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Italic);
    private void menuUnderline_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Underline);

    private void ToggleStyle(FontStyle style)
    {
        // Seçimde farklı yazı tipleri karışıksa SelectionFont null olur; o zaman kutunun yazı tipi esas alınır.
        Font current = txtContent.SelectionFont ?? txtContent.Font;

        // ^ (XOR): stil varsa kaldırır, yoksa ekler. Diğer stiller (ör. kalın + italik) korunur.
        txtContent.SelectionFont = new Font(current, current.Style ^ style);
        txtContent.Focus();
    }

    /// <summary>Düzenleme alanını yeni not için boşaltır.</summary>
    private void ClearEditor()
    {
        _currentNote = null;
        txtTitle.Clear();
        cmbCategory.Text = "Genel";
        txtContent.Clear();
        txtContent.SelectionFont = txtContent.Font;   // önceki notun kalın/italik ayarı kalmasın
        lblDates.Text = "Yeni not";
    }

    /// <summary>
    /// Not listesini arama metni ve kategori filtresine göre yeniden doldurur.
    /// Açık olan not listede varsa seçili kalır.
    /// </summary>
    private void RefreshList()
    {
        _isRefreshing = true;

        RefreshCategories();

        string category = cmbFilter.SelectedIndex > 0 ? cmbFilter.Text : "";
        List<Note> notes = _manager.Search(txtSearch.Text, category);

        lstNotes.Items.Clear();
        foreach (Note note in notes)
            lstNotes.Items.Add(note);

        if (_currentNote != null && notes.Contains(_currentNote))
            lstNotes.SelectedItem = _currentNote;

        _isRefreshing = false;

        if (notes.Count == _manager.Count)
            lblCount.Text = $"Toplam: {_manager.Count} not";
        else
            lblCount.Text = $"Gösterilen: {notes.Count} / {_manager.Count} not";
    }

    /// <summary>
    /// Kategori listelerini günceller: filtre listesi = "Tümü" + kullanılan kategoriler,
    /// düzenleme listesi = varsayılan kategoriler + kullanıcının eklediği yeni kategoriler.
    /// </summary>
    private void RefreshCategories()
    {
        List<string> used = _manager.GetCategories();

        string selectedFilter = cmbFilter.Text;
        cmbFilter.Items.Clear();
        cmbFilter.Items.Add(AllCategoriesText);
        foreach (string c in used)
            cmbFilter.Items.Add(c);
        int index = cmbFilter.Items.IndexOf(selectedFilter);
        cmbFilter.SelectedIndex = index >= 0 ? index : 0;

        string editorText = cmbCategory.Text;
        cmbCategory.Items.Clear();
        cmbCategory.Items.AddRange(DefaultCategories);
        foreach (string c in used)
        {
            if (!cmbCategory.Items.Contains(c))
                cmbCategory.Items.Add(c);
        }
        cmbCategory.Text = editorText;
    }

    private void ShowError(string text)
    {
        MessageBox.Show(text, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void SetStatus(string text)
    {
        lblStatus.Text = $"{DateTime.Now:HH:mm:ss} - {text}";
    }
}
