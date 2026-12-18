#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class SilinenKayitArsiviControl
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle altStyle = new DataGridViewCellStyle();

        this.pnlHeader = new Panel();
        this.lblBaslik = new Label();
        this.lblAltBaslik = new Label();
        this.txtArama = new TextBox();
        this.cboTabloFiltre = new ComboBox();
        this.btnAra = new Button();
        this.btnTemizle = new Button();
        this.btnYenile = new Button();
        this.btnSil = new Button();
        this.btnKaydet = new Button();
        this.btnYeni = new Button();
        this.pnlHeaderCizgi = new Panel();
        this.pnlGovde = new Panel();
        this.tlpIcerik = new TableLayoutPanel();
        this.pnlForm = new Panel();
        this.tlpForm = new TableLayoutPanel();
        this.lblFormBaslik = new Label();
        this.lblTablo = new Label();
        this.cboTablo = new ComboBox();
        this.lblKayitID = new Label();
        this.numKayitID = new NumericUpDown();
        this.lblIslemTuru = new Label();
        this.cboIslemTuru = new ComboBox();
        this.lblOzet = new Label();
        this.txtKayitOzeti = new TextBox();
        this.lblSilinmeTarihi = new Label();
        this.dtpSilinmeTarihi = new DateTimePicker();
        this.lblSilenKullanici = new Label();
        this.txtSilenKullanici = new TextBox();
        this.lblKayitVerisi = new Label();
        this.txtKayitVerisi = new TextBox();
        this.btnJson = new Button();
        this.pnlGrid = new Panel();
        this.dgv = new DataGridView();
        this.colArsivID = new DataGridViewTextBoxColumn();
        this.colTabloAdi = new DataGridViewTextBoxColumn();
        this.colKayitID = new DataGridViewTextBoxColumn();
        this.colIslemTuru = new DataGridViewTextBoxColumn();
        this.colKayitOzeti = new DataGridViewTextBoxColumn();
        this.colSilinmeTarihi = new DataGridViewTextBoxColumn();
        this.colSilenKullanici = new DataGridViewTextBoxColumn();

        this.pnlHeader.SuspendLayout();
        this.pnlGovde.SuspendLayout();
        this.tlpIcerik.SuspendLayout();
        this.pnlForm.SuspendLayout();
        this.tlpForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numKayitID)).BeginInit();
        this.pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
        this.SuspendLayout();

        this.pnlHeader.BackColor = Color.White;
        this.pnlHeader.Controls.Add(this.lblBaslik);
        this.pnlHeader.Controls.Add(this.lblAltBaslik);
        this.pnlHeader.Controls.Add(this.txtArama);
        this.pnlHeader.Controls.Add(this.cboTabloFiltre);
        this.pnlHeader.Controls.Add(this.btnAra);
        this.pnlHeader.Controls.Add(this.btnTemizle);
        this.pnlHeader.Controls.Add(this.btnYenile);
        this.pnlHeader.Controls.Add(this.btnSil);
        this.pnlHeader.Controls.Add(this.btnKaydet);
        this.pnlHeader.Controls.Add(this.btnYeni);
        this.pnlHeader.Controls.Add(this.pnlHeaderCizgi);
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Location = new Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(1200, 136);
        this.pnlHeader.TabIndex = 0;

        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        this.lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblBaslik.Location = new Point(26, 16);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Text = "Silinen Kayıtlar (Arşiv)";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 52);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Silme trigger'larının oluşturduğu JSON arşiv kayıtları; manuel arşiv ekleyebilir, düzenleyebilir veya silebilirsiniz.";

        this.txtArama.BorderStyle = BorderStyle.FixedSingle;
        this.txtArama.Font = new Font("Segoe UI", 10F);
        this.txtArama.Location = new Point(28, 88);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Özet, tablo veya JSON ara...";
        this.txtArama.Size = new Size(250, 30);
        this.txtArama.TabIndex = 1;

        this.cboTabloFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboTabloFiltre.Font = new Font("Segoe UI", 10F);
        this.cboTabloFiltre.Items.AddRange(new object[] { "Tümü", "Uyeler", "Egitmenler", "Satislar", "GirisLogları", "UyelikPaketleri" });
        this.cboTabloFiltre.Location = new Point(288, 88);
        this.cboTabloFiltre.Name = "cboTabloFiltre";
        this.cboTabloFiltre.Size = new Size(170, 30);
        this.cboTabloFiltre.TabIndex = 2;

        this.btnAra.BackColor = Color.FromArgb(17, 24, 39);
        this.btnAra.Cursor = Cursors.Hand;
        this.btnAra.FlatAppearance.BorderSize = 0;
        this.btnAra.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnAra.FlatStyle = FlatStyle.Flat;
        this.btnAra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnAra.ForeColor = Color.White;
        this.btnAra.Location = new Point(466, 86);
        this.btnAra.Name = "btnAra";
        this.btnAra.Size = new Size(80, 32);
        this.btnAra.TabIndex = 3;
        this.btnAra.Text = "Ara";
        this.btnAra.UseVisualStyleBackColor = false;

        this.btnTemizle.BackColor = Color.White;
        this.btnTemizle.Cursor = Cursors.Hand;
        this.btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        this.btnTemizle.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
        this.btnTemizle.FlatStyle = FlatStyle.Flat;
        this.btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnTemizle.ForeColor = Color.FromArgb(55, 65, 81);
        this.btnTemizle.Location = new Point(552, 86);
        this.btnTemizle.Name = "btnTemizle";
        this.btnTemizle.Size = new Size(92, 32);
        this.btnTemizle.TabIndex = 4;
        this.btnTemizle.Text = "Temizle";
        this.btnTemizle.UseVisualStyleBackColor = false;

        this.btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnYenile.BackColor = Color.White;
        this.btnYenile.Cursor = Cursors.Hand;
        this.btnYenile.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        this.btnYenile.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
        this.btnYenile.FlatStyle = FlatStyle.Flat;
        this.btnYenile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnYenile.ForeColor = Color.FromArgb(55, 65, 81);
        this.btnYenile.Location = new Point(760, 86);
        this.btnYenile.Name = "btnYenile";
        this.btnYenile.Size = new Size(92, 32);
        this.btnYenile.TabIndex = 6;
        this.btnYenile.Text = "Yenile";
        this.btnYenile.UseVisualStyleBackColor = false;

        this.btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnSil.BackColor = Color.FromArgb(220, 38, 38);
        this.btnSil.Cursor = Cursors.Hand;
        this.btnSil.FlatAppearance.BorderSize = 0;
        this.btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
        this.btnSil.FlatStyle = FlatStyle.Flat;
        this.btnSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnSil.ForeColor = Color.White;
        this.btnSil.Location = new Point(860, 86);
        this.btnSil.Name = "btnSil";
        this.btnSil.Size = new Size(88, 32);
        this.btnSil.TabIndex = 7;
        this.btnSil.Text = "Sil";
        this.btnSil.UseVisualStyleBackColor = false;

        this.btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnKaydet.BackColor = Color.FromArgb(5, 150, 105);
        this.btnKaydet.Cursor = Cursors.Hand;
        this.btnKaydet.FlatAppearance.BorderSize = 0;
        this.btnKaydet.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
        this.btnKaydet.FlatStyle = FlatStyle.Flat;
        this.btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnKaydet.ForeColor = Color.White;
        this.btnKaydet.Location = new Point(956, 86);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new Size(104, 32);
        this.btnKaydet.TabIndex = 8;
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.UseVisualStyleBackColor = false;

        this.btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnYeni.BackColor = Color.FromArgb(37, 99, 235);
        this.btnYeni.Cursor = Cursors.Hand;
        this.btnYeni.FlatAppearance.BorderSize = 0;
        this.btnYeni.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
        this.btnYeni.FlatStyle = FlatStyle.Flat;
        this.btnYeni.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnYeni.ForeColor = Color.White;
        this.btnYeni.Location = new Point(1068, 86);
        this.btnYeni.Name = "btnYeni";
        this.btnYeni.Size = new Size(104, 32);
        this.btnYeni.TabIndex = 9;
        this.btnYeni.Text = "+ Yeni Kayıt";
        this.btnYeni.UseVisualStyleBackColor = false;

        this.pnlHeaderCizgi.BackColor = Color.FromArgb(229, 231, 235);
        this.pnlHeaderCizgi.Dock = DockStyle.Bottom;
        this.pnlHeaderCizgi.Location = new Point(0, 135);
        this.pnlHeaderCizgi.Name = "pnlHeaderCizgi";
        this.pnlHeaderCizgi.Size = new Size(1200, 1);

        this.pnlGovde.BackColor = Color.FromArgb(243, 244, 246);
        this.pnlGovde.Controls.Add(this.tlpIcerik);
        this.pnlGovde.Dock = DockStyle.Fill;
        this.pnlGovde.Location = new Point(0, 136);
        this.pnlGovde.Name = "pnlGovde";
        this.pnlGovde.Padding = new Padding(22, 18, 22, 22);
        this.pnlGovde.Size = new Size(1200, 644);
        this.pnlGovde.TabIndex = 1;

        this.tlpIcerik.BackColor = Color.FromArgb(243, 244, 246);
        this.tlpIcerik.ColumnCount = 2;
        this.tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440F));
        this.tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        this.tlpIcerik.Controls.Add(this.pnlForm, 0, 0);
        this.tlpIcerik.Controls.Add(this.pnlGrid, 1, 0);
        this.tlpIcerik.Dock = DockStyle.Fill;
        this.tlpIcerik.Location = new Point(22, 18);
        this.tlpIcerik.Margin = new Padding(0);
        this.tlpIcerik.Name = "tlpIcerik";
        this.tlpIcerik.RowCount = 1;
        this.tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        this.tlpIcerik.Size = new Size(1156, 604);
        this.tlpIcerik.TabIndex = 0;

        this.pnlForm.AutoScroll = true;
        this.pnlForm.BackColor = Color.White;
        this.pnlForm.Controls.Add(this.tlpForm);
        this.pnlForm.Dock = DockStyle.Fill;
        this.pnlForm.Location = new Point(0, 0);
        this.pnlForm.Margin = new Padding(0, 0, 14, 0);
        this.pnlForm.Name = "pnlForm";
        this.pnlForm.Size = new Size(426, 604);
        this.pnlForm.TabIndex = 0;

        this.tlpForm.AutoSize = true;
        this.tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        this.tlpForm.BackColor = Color.White;
        this.tlpForm.ColumnCount = 2;
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        this.tlpForm.Dock = DockStyle.Top;
        this.tlpForm.Location = new Point(0, 0);
        this.tlpForm.Name = "tlpForm";
        this.tlpForm.Padding = new Padding(18, 16, 18, 18);
        this.tlpForm.RowCount = 9;
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        this.tlpForm.Size = new Size(426, 560);
        this.tlpForm.TabIndex = 0;

        this.lblFormBaslik.BackColor = Color.FromArgb(236, 253, 245);
        this.lblFormBaslik.Dock = DockStyle.Fill;
        this.lblFormBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblFormBaslik.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblFormBaslik.Margin = new Padding(0, 0, 0, 12);
        this.lblFormBaslik.Name = "lblFormBaslik";
        this.lblFormBaslik.Padding = new Padding(10, 0, 0, 0);
        this.lblFormBaslik.Text = "Yeni Arşiv Kaydı";
        this.lblFormBaslik.TextAlign = ContentAlignment.MiddleLeft;
        this.tlpForm.Controls.Add(this.lblFormBaslik, 0, 0);
        this.tlpForm.SetColumnSpan(this.lblFormBaslik, 2);

        this.lblTablo.AutoSize = true;
        this.lblTablo.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblTablo.Margin = new Padding(0, 7, 6, 0);
        this.lblTablo.Name = "lblTablo";
        this.lblTablo.Text = "Tablo Adı *";
        this.tlpForm.Controls.Add(this.lblTablo, 0, 1);

        this.cboTablo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        this.cboTablo.AutoCompleteSource = AutoCompleteSource.ListItems;
        this.cboTablo.Dock = DockStyle.Fill;
        this.cboTablo.Font = new Font("Segoe UI", 10F);
        this.cboTablo.Items.AddRange(new object[] { "Uyeler", "Egitmenler", "Satislar", "GirisLogları", "UyelikPaketleri" });
        this.cboTablo.Margin = new Padding(0, 3, 0, 6);
        this.cboTablo.Name = "cboTablo";
        this.tlpForm.Controls.Add(this.cboTablo, 1, 1);

        this.lblKayitID.AutoSize = true;
        this.lblKayitID.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblKayitID.Margin = new Padding(0, 7, 6, 0);
        this.lblKayitID.Name = "lblKayitID";
        this.lblKayitID.Text = "Kayıt ID *";
        this.tlpForm.Controls.Add(this.lblKayitID, 0, 2);

        this.numKayitID.Dock = DockStyle.Fill;
        this.numKayitID.Font = new Font("Segoe UI", 10F);
        this.numKayitID.Location = new Point(144, 93);
        this.numKayitID.Margin = new Padding(0, 3, 0, 6);
        this.numKayitID.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
        this.numKayitID.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numKayitID.Name = "numKayitID";
        this.numKayitID.Size = new Size(264, 30);
        this.numKayitID.TabIndex = 2;
        this.numKayitID.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.tlpForm.Controls.Add(this.numKayitID, 1, 2);

        this.lblIslemTuru.AutoSize = true;
        this.lblIslemTuru.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblIslemTuru.Margin = new Padding(0, 7, 6, 0);
        this.lblIslemTuru.Name = "lblIslemTuru";
        this.lblIslemTuru.Text = "İşlem Türü *";
        this.tlpForm.Controls.Add(this.lblIslemTuru, 0, 3);

        this.cboIslemTuru.Dock = DockStyle.Fill;
        this.cboIslemTuru.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboIslemTuru.Font = new Font("Segoe UI", 10F);
        this.cboIslemTuru.Items.AddRange(new object[] { "SILME", "INSTEAD_OF_DELETE", "MANUEL" });
        this.cboIslemTuru.Margin = new Padding(0, 3, 0, 6);
        this.cboIslemTuru.Name = "cboIslemTuru";
        this.tlpForm.Controls.Add(this.cboIslemTuru, 1, 3);

        this.lblOzet.AutoSize = true;
        this.lblOzet.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblOzet.Margin = new Padding(0, 7, 6, 0);
        this.lblOzet.Name = "lblOzet";
        this.lblOzet.Text = "Kayıt Özeti *";
        this.tlpForm.Controls.Add(this.lblOzet, 0, 4);

        this.txtKayitOzeti.BorderStyle = BorderStyle.FixedSingle;
        this.txtKayitOzeti.Dock = DockStyle.Fill;
        this.txtKayitOzeti.Font = new Font("Segoe UI", 10F);
        this.txtKayitOzeti.Margin = new Padding(0, 3, 0, 6);
        this.txtKayitOzeti.MaxLength = 400;
        this.txtKayitOzeti.Name = "txtKayitOzeti";
        this.txtKayitOzeti.PlaceholderText = "Örn. Uyeler #9 — Ahmet Yılmaz silindi";
        this.tlpForm.Controls.Add(this.txtKayitOzeti, 1, 4);

        this.lblSilinmeTarihi.AutoSize = true;
        this.lblSilinmeTarihi.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblSilinmeTarihi.Margin = new Padding(0, 7, 6, 0);
        this.lblSilinmeTarihi.Name = "lblSilinmeTarihi";
        this.lblSilinmeTarihi.Text = "Silinme Tarihi";
        this.tlpForm.Controls.Add(this.lblSilinmeTarihi, 0, 5);

        this.dtpSilinmeTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
        this.dtpSilinmeTarihi.Dock = DockStyle.Fill;
        this.dtpSilinmeTarihi.Font = new Font("Segoe UI", 10F);
        this.dtpSilinmeTarihi.Format = DateTimePickerFormat.Custom;
        this.dtpSilinmeTarihi.Margin = new Padding(0, 3, 0, 6);
        this.dtpSilinmeTarihi.Name = "dtpSilinmeTarihi";
        this.dtpSilinmeTarihi.ShowCheckBox = true;
        this.tlpForm.Controls.Add(this.dtpSilinmeTarihi, 1, 5);

        this.lblSilenKullanici.AutoSize = true;
        this.lblSilenKullanici.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblSilenKullanici.Margin = new Padding(0, 7, 6, 0);
        this.lblSilenKullanici.Name = "lblSilenKullanici";
        this.lblSilenKullanici.Text = "Silen Kullanıcı";
        this.tlpForm.Controls.Add(this.lblSilenKullanici, 0, 6);

        this.txtSilenKullanici.BorderStyle = BorderStyle.FixedSingle;
        this.txtSilenKullanici.Dock = DockStyle.Fill;
        this.txtSilenKullanici.Font = new Font("Segoe UI", 10F);
        this.txtSilenKullanici.Margin = new Padding(0, 3, 0, 6);
        this.txtSilenKullanici.MaxLength = 128;
        this.txtSilenKullanici.Name = "txtSilenKullanici";
        this.txtSilenKullanici.PlaceholderText = "Boşsa SQL oturum kullanıcısı";
        this.tlpForm.Controls.Add(this.txtSilenKullanici, 1, 6);

        this.lblKayitVerisi.AutoSize = true;
        this.lblKayitVerisi.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblKayitVerisi.Margin = new Padding(0, 7, 6, 0);
        this.lblKayitVerisi.Name = "lblKayitVerisi";
        this.lblKayitVerisi.Text = "Kayıt Verisi *";
        this.tlpForm.Controls.Add(this.lblKayitVerisi, 0, 7);

        this.txtKayitVerisi.AcceptsReturn = true;
        this.txtKayitVerisi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtKayitVerisi.BorderStyle = BorderStyle.FixedSingle;
        this.txtKayitVerisi.Font = new Font("Consolas", 9.5F);
        this.txtKayitVerisi.Location = new Point(144, 388);
        this.txtKayitVerisi.MaxLength = 0;
        this.txtKayitVerisi.Multiline = true;
        this.txtKayitVerisi.Name = "txtKayitVerisi";
        this.txtKayitVerisi.PlaceholderText = "{ \"Ornek\": \"Gecerli JSON\" }";
        this.txtKayitVerisi.ScrollBars = ScrollBars.Both;
        this.txtKayitVerisi.Size = new Size(264, 160);
        this.txtKayitVerisi.TabIndex = 7;
        this.txtKayitVerisi.WordWrap = false;
        this.tlpForm.Controls.Add(this.txtKayitVerisi, 1, 7);

        this.btnJson.BackColor = Color.FromArgb(243, 244, 246);
        this.btnJson.Cursor = Cursors.Hand;
        this.btnJson.Dock = DockStyle.Fill;
        this.btnJson.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        this.btnJson.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
        this.btnJson.FlatStyle = FlatStyle.Flat;
        this.btnJson.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnJson.ForeColor = Color.FromArgb(55, 65, 81);
        this.btnJson.Margin = new Padding(0, 4, 0, 8);
        this.btnJson.Name = "btnJson";
        this.btnJson.Text = "{ }  JSON'u Doğrula ve Biçimlendir";
        this.btnJson.UseVisualStyleBackColor = false;
        this.tlpForm.Controls.Add(this.btnJson, 0, 8);
        this.tlpForm.SetColumnSpan(this.btnJson, 2);

        this.pnlGrid.BackColor = Color.White;
        this.pnlGrid.Controls.Add(this.dgv);
        this.pnlGrid.Dock = DockStyle.Fill;
        this.pnlGrid.Location = new Point(440, 0);
        this.pnlGrid.Margin = new Padding(0);
        this.pnlGrid.Name = "pnlGrid";
        this.pnlGrid.Padding = new Padding(10);
        this.pnlGrid.Size = new Size(716, 604);
        this.pnlGrid.TabIndex = 1;

        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(17, 24, 39);
        headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        headerStyle.ForeColor = Color.White;
        headerStyle.Padding = new Padding(6, 0, 6, 0);
        headerStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
        headerStyle.SelectionForeColor = Color.White;
        headerStyle.WrapMode = DataGridViewTriState.True;

        cellStyle.BackColor = Color.White;
        cellStyle.ForeColor = Color.FromArgb(17, 24, 39);
        cellStyle.Padding = new Padding(6, 0, 6, 0);
        cellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
        cellStyle.SelectionForeColor = Color.FromArgb(6, 95, 70);

        altStyle.BackColor = Color.FromArgb(249, 250, 251);

        this.dgv.AllowUserToAddRows = false;
        this.dgv.AllowUserToDeleteRows = false;
        this.dgv.AllowUserToResizeRows = false;
        this.dgv.AutoGenerateColumns = false;
        this.dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgv.BackgroundColor = Color.White;
        this.dgv.BorderStyle = BorderStyle.None;
        this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        this.dgv.ColumnHeadersDefaultCellStyle = headerStyle;
        this.dgv.ColumnHeadersHeight = 42;
        this.dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgv.Columns.AddRange(new DataGridViewColumn[] {
            this.colArsivID, this.colTabloAdi, this.colKayitID, this.colIslemTuru,
            this.colKayitOzeti, this.colSilinmeTarihi, this.colSilenKullanici });
        this.dgv.DefaultCellStyle = cellStyle;
        this.dgv.AlternatingRowsDefaultCellStyle = altStyle;
        this.dgv.Dock = DockStyle.Fill;
        this.dgv.EnableHeadersVisualStyles = false;
        this.dgv.GridColor = Color.FromArgb(229, 231, 235);
        this.dgv.Location = new Point(10, 10);
        this.dgv.MultiSelect = false;
        this.dgv.Name = "dgv";
        this.dgv.ReadOnly = true;
        this.dgv.RowHeadersVisible = false;
        this.dgv.RowTemplate.Height = 38;
        this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgv.Size = new Size(696, 584);
        this.dgv.TabIndex = 0;

        this.colArsivID.DataPropertyName = "ArsivID";
        this.colArsivID.FillWeight = 45F;
        this.colArsivID.HeaderText = "ID";
        this.colArsivID.MinimumWidth = 45;
        this.colArsivID.Name = "colArsivID";
        this.colArsivID.ReadOnly = true;

        this.colTabloAdi.DataPropertyName = "TabloAdi";
        this.colTabloAdi.FillWeight = 100F;
        this.colTabloAdi.HeaderText = "Tablo";
        this.colTabloAdi.MinimumWidth = 95;
        this.colTabloAdi.Name = "colTabloAdi";
        this.colTabloAdi.ReadOnly = true;

        this.colKayitID.DataPropertyName = "KayitID";
        this.colKayitID.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(0, 0, 8, 0) };
        this.colKayitID.FillWeight = 55F;
        this.colKayitID.HeaderText = "Kayıt No";
        this.colKayitID.MinimumWidth = 58;
        this.colKayitID.Name = "colKayitID";
        this.colKayitID.ReadOnly = true;

        this.colIslemTuru.DataPropertyName = "IslemTuru";
        this.colIslemTuru.FillWeight = 115F;
        this.colIslemTuru.HeaderText = "İşlem Türü";
        this.colIslemTuru.MinimumWidth = 108;
        this.colIslemTuru.Name = "colIslemTuru";
        this.colIslemTuru.ReadOnly = true;

        this.colKayitOzeti.DataPropertyName = "KayitOzeti";
        this.colKayitOzeti.FillWeight = 180F;
        this.colKayitOzeti.HeaderText = "Kayıt Özeti";
        this.colKayitOzeti.MinimumWidth = 130;
        this.colKayitOzeti.Name = "colKayitOzeti";
        this.colKayitOzeti.ReadOnly = true;

        this.colSilinmeTarihi.DataPropertyName = "SilinmeTarihi";
        this.colSilinmeTarihi.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colSilinmeTarihi.FillWeight = 100F;
        this.colSilinmeTarihi.HeaderText = "Silinme Tarihi";
        this.colSilinmeTarihi.MinimumWidth = 98;
        this.colSilinmeTarihi.Name = "colSilinmeTarihi";
        this.colSilinmeTarihi.ReadOnly = true;

        this.colSilenKullanici.DataPropertyName = "SilenKullanici";
        this.colSilenKullanici.FillWeight = 105F;
        this.colSilenKullanici.HeaderText = "Silen Kullanıcı";
        this.colSilenKullanici.MinimumWidth = 95;
        this.colSilenKullanici.Name = "colSilenKullanici";
        this.colSilenKullanici.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "SilinenKayitArsiviControl";
        this.Size = new Size(1200, 780);

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlGovde.ResumeLayout(false);
        this.tlpIcerik.ResumeLayout(false);
        this.pnlForm.ResumeLayout(false);
        this.pnlForm.PerformLayout();
        this.tlpForm.ResumeLayout(false);
        this.tlpForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numKayitID)).EndInit();
        this.pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
        this.ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblBaslik;
    private Label lblAltBaslik;
    private TextBox txtArama;
    private ComboBox cboTabloFiltre;
    private Button btnAra;
    private Button btnTemizle;
    private Button btnYenile;
    private Button btnSil;
    private Button btnKaydet;
    private Button btnYeni;
    private Panel pnlHeaderCizgi;
    private Panel pnlGovde;
    private TableLayoutPanel tlpIcerik;
    private Panel pnlForm;
    private TableLayoutPanel tlpForm;
    private Label lblFormBaslik;
    private Label lblTablo;
    private ComboBox cboTablo;
    private Label lblKayitID;
    private NumericUpDown numKayitID;
    private Label lblIslemTuru;
    private ComboBox cboIslemTuru;
    private Label lblOzet;
    private TextBox txtKayitOzeti;
    private Label lblSilinmeTarihi;
    private DateTimePicker dtpSilinmeTarihi;
    private Label lblSilenKullanici;
    private TextBox txtSilenKullanici;
    private Label lblKayitVerisi;
    private TextBox txtKayitVerisi;
    private Button btnJson;
    private Panel pnlGrid;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colArsivID;
    private DataGridViewTextBoxColumn colTabloAdi;
    private DataGridViewTextBoxColumn colKayitID;
    private DataGridViewTextBoxColumn colIslemTuru;
    private DataGridViewTextBoxColumn colKayitOzeti;
    private DataGridViewTextBoxColumn colSilinmeTarihi;
    private DataGridViewTextBoxColumn colSilenKullanici;
}
