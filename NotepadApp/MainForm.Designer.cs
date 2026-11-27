namespace NotepadApp;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblFilter = new Label();
        cmbFilter = new ComboBox();
        lstNotes = new ListBox();
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        lblDates = new Label();
        txtContent = new RichTextBox();
        btnNew = new Button();
        btnSave = new Button();
        btnDelete = new Button();
        btnExport = new Button();
        btnSaveFile = new Button();
        btnLoadFile = new Button();
        statusStrip = new StatusStrip();
        lblCount = new ToolStripStatusLabel();
        lblStatus = new ToolStripStatusLabel();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // lblSearch
        //
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 15);
        lblSearch.Name = "lblSearch";
        lblSearch.Text = "Ara:";
        //
        // txtSearch
        //
        txtSearch.Location = new Point(76, 12);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "başlık veya içerik";
        txtSearch.Size = new Size(186, 23);
        txtSearch.TabIndex = 10;
        txtSearch.TextChanged += txtSearch_TextChanged;
        //
        // lblFilter
        //
        lblFilter.AutoSize = true;
        lblFilter.Location = new Point(12, 44);
        lblFilter.Name = "lblFilter";
        lblFilter.Text = "Kategori:";
        //
        // cmbFilter
        //
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.Location = new Point(76, 41);
        cmbFilter.Name = "cmbFilter";
        cmbFilter.Size = new Size(186, 23);
        cmbFilter.TabIndex = 11;
        cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
        //
        // lstNotes
        //
        lstNotes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lstNotes.IntegralHeight = false;
        lstNotes.Location = new Point(12, 72);
        lstNotes.Name = "lstNotes";
        lstNotes.Size = new Size(250, 392);
        lstNotes.TabIndex = 0;
        lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(276, 15);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Başlık:";
        //
        // txtTitle
        //
        txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTitle.Location = new Point(346, 12);
        txtTitle.MaxLength = 100;
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(462, 23);
        txtTitle.TabIndex = 1;
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(276, 44);
        lblCategory.Name = "lblCategory";
        lblCategory.Text = "Kategori:";
        //
        // cmbCategory
        //
        cmbCategory.Location = new Point(346, 41);
        cmbCategory.MaxLength = 30;
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(160, 23);
        cmbCategory.TabIndex = 2;
        //
        // lblDates
        //
        lblDates.AutoSize = true;
        lblDates.ForeColor = Color.DimGray;
        lblDates.Location = new Point(520, 44);
        lblDates.Name = "lblDates";
        lblDates.Text = "Yeni not";
        //
        // txtContent
        //
        txtContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtContent.Font = new Font("Segoe UI", 10.5F);
        txtContent.Location = new Point(276, 72);
        txtContent.Name = "txtContent";
        txtContent.Size = new Size(532, 392);
        txtContent.TabIndex = 3;
        txtContent.Text = "";
        //
        // btnNew
        //
        btnNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnNew.Location = new Point(276, 471);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(90, 27);
        btnNew.TabIndex = 4;
        btnNew.Text = "Yeni Not";
        btnNew.UseVisualStyleBackColor = true;
        btnNew.Click += btnNew_Click;
        //
        // btnSave
        //
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSave.Location = new Point(372, 471);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(90, 27);
        btnSave.TabIndex = 5;
        btnSave.Text = "Kaydet";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        //
        // btnDelete
        //
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Location = new Point(468, 471);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 27);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "Sil";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // btnExport
        //
        btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExport.Location = new Point(564, 471);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(120, 27);
        btnExport.TabIndex = 7;
        btnExport.Text = "TXT Dışa Aktar...";
        btnExport.UseVisualStyleBackColor = true;
        btnExport.Click += btnExport_Click;
        //
        // btnSaveFile
        //
        btnSaveFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSaveFile.Location = new Point(12, 471);
        btnSaveFile.Name = "btnSaveFile";
        btnSaveFile.Size = new Size(122, 27);
        btnSaveFile.TabIndex = 8;
        btnSaveFile.Text = "Dosyaya Kaydet...";
        btnSaveFile.UseVisualStyleBackColor = true;
        btnSaveFile.Click += btnSaveFile_Click;
        //
        // btnLoadFile
        //
        btnLoadFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLoadFile.Location = new Point(140, 471);
        btnLoadFile.Name = "btnLoadFile";
        btnLoadFile.Size = new Size(122, 27);
        btnLoadFile.TabIndex = 9;
        btnLoadFile.Text = "Dosyadan Yükle...";
        btnLoadFile.UseVisualStyleBackColor = true;
        btnLoadFile.Click += btnLoadFile_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblCount, lblStatus });
        statusStrip.Location = new Point(0, 508);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(820, 22);
        //
        // lblCount
        //
        lblCount.Name = "lblCount";
        lblCount.Text = "Toplam: 0 not";
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Spring = true;
        lblStatus.TextAlign = ContentAlignment.MiddleRight;
        lblStatus.Text = "Hazır";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 530);
        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblFilter);
        Controls.Add(cmbFilter);
        Controls.Add(lstNotes);
        Controls.Add(lblTitle);
        Controls.Add(txtTitle);
        Controls.Add(lblCategory);
        Controls.Add(cmbCategory);
        Controls.Add(lblDates);
        Controls.Add(txtContent);
        Controls.Add(btnNew);
        Controls.Add(btnSave);
        Controls.Add(btnDelete);
        Controls.Add(btnExport);
        Controls.Add(btnSaveFile);
        Controls.Add(btnLoadFile);
        Controls.Add(statusStrip);
        MinimumSize = new Size(760, 420);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Not Defteri";
        Load += MainForm_Load;
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSearch;
    private TextBox txtSearch;
    private Label lblFilter;
    private ComboBox cmbFilter;
    private ListBox lstNotes;
    private Label lblTitle;
    private TextBox txtTitle;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private Label lblDates;
    private RichTextBox txtContent;
    private Button btnNew;
    private Button btnSave;
    private Button btnDelete;
    private Button btnExport;
    private Button btnSaveFile;
    private Button btnLoadFile;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblCount;
    private ToolStripStatusLabel lblStatus;
}
