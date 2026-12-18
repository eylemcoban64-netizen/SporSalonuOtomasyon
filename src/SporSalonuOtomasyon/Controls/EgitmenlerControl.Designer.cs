#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class EgitmenlerControl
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
        this.lblTc = new Label();
        this.txtTcKimlikNo = new TextBox();
        this.lblAd = new Label();
        this.txtAd = new TextBox();
        this.lblSoyad = new Label();
        this.txtSoyad = new TextBox();
        this.lblUzmanlik = new Label();
        this.cboUzmanlik = new ComboBox();
        this.lblTelefon = new Label();
        this.txtTelefon = new TextBox();
        this.lblEposta = new Label();
        this.txtEposta = new TextBox();
        this.lblIseBaslama = new Label();
        this.dtpIseBaslama = new DateTimePicker();
        this.lblAktif = new Label();
        this.chkAktif = new CheckBox();
        this.pnlGrid = new Panel();
        this.dgv = new DataGridView();
        this.colEgitmenID = new DataGridViewTextBoxColumn();
        this.colTcKimlikNo = new DataGridViewTextBoxColumn();
        this.colAd = new DataGridViewTextBoxColumn();
        this.colSoyad = new DataGridViewTextBoxColumn();
        this.colUzmanlik = new DataGridViewTextBoxColumn();
        this.colTelefon = new DataGridViewTextBoxColumn();
        this.colEposta = new DataGridViewTextBoxColumn();
        this.colIseBaslama = new DataGridViewTextBoxColumn();
        this.colAktif = new DataGridViewTextBoxColumn();

        this.pnlHeader.SuspendLayout();
        this.pnlGovde.SuspendLayout();
        this.tlpIcerik.SuspendLayout();
        this.pnlForm.SuspendLayout();
        this.tlpForm.SuspendLayout();
        this.pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
        this.SuspendLayout();

        this.pnlHeader.BackColor = Color.White;
        this.pnlHeader.Controls.Add(this.lblBaslik);
        this.pnlHeader.Controls.Add(this.lblAltBaslik);
        this.pnlHeader.Controls.Add(this.txtArama);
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
        this.lblBaslik.Text = "Eğitmenler";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 52);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Silme işlemi fiziksel silmez: INSTEAD OF DELETE trigger'ı eğitmeni pasife alır ve arşivler.";

        this.txtArama.BorderStyle = BorderStyle.FixedSingle;
        this.txtArama.Font = new Font("Segoe UI", 10F);
        this.txtArama.Location = new Point(28, 88);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Ad, soyad, T.C. veya uzmanlık ara...";
        this.txtArama.Size = new Size(280, 30);
        this.txtArama.TabIndex = 1;

        this.btnAra.BackColor = Color.FromArgb(17, 24, 39);
        this.btnAra.Cursor = Cursors.Hand;
        this.btnAra.FlatAppearance.BorderSize = 0;
        this.btnAra.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnAra.FlatStyle = FlatStyle.Flat;
        this.btnAra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnAra.ForeColor = Color.White;
        this.btnAra.Location = new Point(316, 86);
        this.btnAra.Name = "btnAra";
        this.btnAra.Size = new Size(80, 32);
        this.btnAra.TabIndex = 2;
        this.btnAra.Text = "Ara";
        this.btnAra.UseVisualStyleBackColor = false;

        this.btnTemizle.BackColor = Color.White;
        this.btnTemizle.Cursor = Cursors.Hand;
        this.btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        this.btnTemizle.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
        this.btnTemizle.FlatStyle = FlatStyle.Flat;
        this.btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnTemizle.ForeColor = Color.FromArgb(55, 65, 81);
        this.btnTemizle.Location = new Point(402, 86);
        this.btnTemizle.Name = "btnTemizle";
        this.btnTemizle.Size = new Size(92, 32);
        this.btnTemizle.TabIndex = 3;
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
        this.tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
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
        this.pnlForm.Size = new Size(406, 604);
        this.pnlForm.TabIndex = 0;

        this.tlpForm.AutoSize = true;
        this.tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        this.tlpForm.BackColor = Color.White;
        this.tlpForm.ColumnCount = 2;
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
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
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.Size = new Size(406, 460);
        this.tlpForm.TabIndex = 0;

        this.lblFormBaslik.BackColor = Color.FromArgb(236, 253, 245);
        this.lblFormBaslik.Dock = DockStyle.Fill;
        this.lblFormBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblFormBaslik.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblFormBaslik.Margin = new Padding(0, 0, 0, 12);
        this.lblFormBaslik.Name = "lblFormBaslik";
        this.lblFormBaslik.Padding = new Padding(10, 0, 0, 0);
        this.lblFormBaslik.Text = "Yeni Eğitmen";
        this.lblFormBaslik.TextAlign = ContentAlignment.MiddleLeft;
        this.tlpForm.Controls.Add(this.lblFormBaslik, 0, 0);
        this.tlpForm.SetColumnSpan(this.lblFormBaslik, 2);

        this.lblTc.AutoSize = true;
        this.lblTc.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblTc.Margin = new Padding(0, 7, 6, 0);
        this.lblTc.Name = "lblTc";
        this.lblTc.Text = "T.C. Kimlik No *";
        this.tlpForm.Controls.Add(this.lblTc, 0, 1);

        this.txtTcKimlikNo.BorderStyle = BorderStyle.FixedSingle;
        this.txtTcKimlikNo.Dock = DockStyle.Fill;
        this.txtTcKimlikNo.Font = new Font("Segoe UI", 10F);
        this.txtTcKimlikNo.Margin = new Padding(0, 3, 0, 9);
        this.txtTcKimlikNo.MaxLength = 11;
        this.txtTcKimlikNo.Name = "txtTcKimlikNo";
        this.tlpForm.Controls.Add(this.txtTcKimlikNo, 1, 1);

        this.lblAd.AutoSize = true;
        this.lblAd.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAd.Margin = new Padding(0, 7, 6, 0);
        this.lblAd.Name = "lblAd";
        this.lblAd.Text = "Ad *";
        this.tlpForm.Controls.Add(this.lblAd, 0, 2);

        this.txtAd.BorderStyle = BorderStyle.FixedSingle;
        this.txtAd.Dock = DockStyle.Fill;
        this.txtAd.Font = new Font("Segoe UI", 10F);
        this.txtAd.Margin = new Padding(0, 3, 0, 9);
        this.txtAd.MaxLength = 50;
        this.txtAd.Name = "txtAd";
        this.tlpForm.Controls.Add(this.txtAd, 1, 2);

        this.lblSoyad.AutoSize = true;
        this.lblSoyad.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblSoyad.Margin = new Padding(0, 7, 6, 0);
        this.lblSoyad.Name = "lblSoyad";
        this.lblSoyad.Text = "Soyad *";
        this.tlpForm.Controls.Add(this.lblSoyad, 0, 3);

        this.txtSoyad.BorderStyle = BorderStyle.FixedSingle;
        this.txtSoyad.Dock = DockStyle.Fill;
        this.txtSoyad.Font = new Font("Segoe UI", 10F);
        this.txtSoyad.Margin = new Padding(0, 3, 0, 9);
        this.txtSoyad.MaxLength = 50;
        this.txtSoyad.Name = "txtSoyad";
        this.tlpForm.Controls.Add(this.txtSoyad, 1, 3);

        this.lblUzmanlik.AutoSize = true;
        this.lblUzmanlik.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblUzmanlik.Margin = new Padding(0, 7, 6, 0);
        this.lblUzmanlik.Name = "lblUzmanlik";
        this.lblUzmanlik.Text = "Uzmanlık Alanı *";
        this.tlpForm.Controls.Add(this.lblUzmanlik, 0, 4);

        this.cboUzmanlik.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        this.cboUzmanlik.AutoCompleteSource = AutoCompleteSource.ListItems;
        this.cboUzmanlik.Dock = DockStyle.Fill;
        this.cboUzmanlik.Font = new Font("Segoe UI", 10F);
        this.cboUzmanlik.Items.AddRange(new object[] {
            "Fitness", "Kuvvet Antrenmanı", "Fonksiyonel Antrenman", "Pilates", "Yoga", "Cardio", "Kick Boks", "Beslenme Danışmanlığı" });
        this.cboUzmanlik.Margin = new Padding(0, 3, 0, 9);
        this.cboUzmanlik.Name = "cboUzmanlik";
        this.tlpForm.Controls.Add(this.cboUzmanlik, 1, 4);

        this.lblTelefon.AutoSize = true;
        this.lblTelefon.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblTelefon.Margin = new Padding(0, 7, 6, 0);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Text = "Telefon *";
        this.tlpForm.Controls.Add(this.lblTelefon, 0, 5);

        this.txtTelefon.BorderStyle = BorderStyle.FixedSingle;
        this.txtTelefon.Dock = DockStyle.Fill;
        this.txtTelefon.Font = new Font("Segoe UI", 10F);
        this.txtTelefon.Margin = new Padding(0, 3, 0, 9);
        this.txtTelefon.MaxLength = 20;
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.PlaceholderText = "05xx xxx xx xx";
        this.tlpForm.Controls.Add(this.txtTelefon, 1, 5);

        this.lblEposta.AutoSize = true;
        this.lblEposta.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblEposta.Margin = new Padding(0, 7, 6, 0);
        this.lblEposta.Name = "lblEposta";
        this.lblEposta.Text = "E-posta";
        this.tlpForm.Controls.Add(this.lblEposta, 0, 6);

        this.txtEposta.BorderStyle = BorderStyle.FixedSingle;
        this.txtEposta.Dock = DockStyle.Fill;
        this.txtEposta.Font = new Font("Segoe UI", 10F);
        this.txtEposta.Margin = new Padding(0, 3, 0, 9);
        this.txtEposta.MaxLength = 120;
        this.txtEposta.Name = "txtEposta";
        this.txtEposta.PlaceholderText = "ornek@eposta.com";
        this.tlpForm.Controls.Add(this.txtEposta, 1, 6);

        this.lblIseBaslama.AutoSize = true;
        this.lblIseBaslama.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblIseBaslama.Margin = new Padding(0, 7, 6, 0);
        this.lblIseBaslama.Name = "lblIseBaslama";
        this.lblIseBaslama.Text = "İşe Başlama Tarihi *";
        this.tlpForm.Controls.Add(this.lblIseBaslama, 0, 7);

        this.dtpIseBaslama.Dock = DockStyle.Fill;
        this.dtpIseBaslama.Font = new Font("Segoe UI", 10F);
        this.dtpIseBaslama.Format = DateTimePickerFormat.Short;
        this.dtpIseBaslama.Margin = new Padding(0, 3, 0, 9);
        this.dtpIseBaslama.Name = "dtpIseBaslama";
        this.tlpForm.Controls.Add(this.dtpIseBaslama, 1, 7);

        this.lblAktif.AutoSize = true;
        this.lblAktif.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAktif.Margin = new Padding(0, 8, 6, 0);
        this.lblAktif.Name = "lblAktif";
        this.lblAktif.Text = "Durum";
        this.tlpForm.Controls.Add(this.lblAktif, 0, 8);

        this.chkAktif.AutoSize = true;
        this.chkAktif.Checked = true;
        this.chkAktif.CheckState = CheckState.Checked;
        this.chkAktif.Font = new Font("Segoe UI", 10F);
        this.chkAktif.Margin = new Padding(0, 8, 0, 8);
        this.chkAktif.Name = "chkAktif";
        this.chkAktif.Text = "Aktif (üye ve satışta)";
        this.tlpForm.Controls.Add(this.chkAktif, 1, 8);

        this.pnlGrid.BackColor = Color.White;
        this.pnlGrid.Controls.Add(this.dgv);
        this.pnlGrid.Dock = DockStyle.Fill;
        this.pnlGrid.Location = new Point(420, 0);
        this.pnlGrid.Margin = new Padding(0);
        this.pnlGrid.Name = "pnlGrid";
        this.pnlGrid.Padding = new Padding(10);
        this.pnlGrid.Size = new Size(736, 604);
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
            this.colEgitmenID, this.colTcKimlikNo, this.colAd, this.colSoyad, this.colUzmanlik,
            this.colTelefon, this.colEposta, this.colIseBaslama, this.colAktif });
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
        this.dgv.Size = new Size(716, 584);
        this.dgv.TabIndex = 0;

        this.colEgitmenID.DataPropertyName = "EgitmenID";
        this.colEgitmenID.FillWeight = 36F;
        this.colEgitmenID.HeaderText = "ID";
        this.colEgitmenID.MinimumWidth = 40;
        this.colEgitmenID.Name = "colEgitmenID";
        this.colEgitmenID.ReadOnly = true;

        this.colTcKimlikNo.DataPropertyName = "TcKimlikNo";
        this.colTcKimlikNo.FillWeight = 85F;
        this.colTcKimlikNo.HeaderText = "T.C. Kimlik No";
        this.colTcKimlikNo.MinimumWidth = 85;
        this.colTcKimlikNo.Name = "colTcKimlikNo";
        this.colTcKimlikNo.ReadOnly = true;

        this.colAd.DataPropertyName = "Ad";
        this.colAd.FillWeight = 70F;
        this.colAd.HeaderText = "Ad";
        this.colAd.MinimumWidth = 65;
        this.colAd.Name = "colAd";
        this.colAd.ReadOnly = true;

        this.colSoyad.DataPropertyName = "Soyad";
        this.colSoyad.FillWeight = 75F;
        this.colSoyad.HeaderText = "Soyad";
        this.colSoyad.MinimumWidth = 70;
        this.colSoyad.Name = "colSoyad";
        this.colSoyad.ReadOnly = true;

        this.colUzmanlik.DataPropertyName = "UzmanlikAlani";
        this.colUzmanlik.FillWeight = 110F;
        this.colUzmanlik.HeaderText = "Uzmanlık Alanı";
        this.colUzmanlik.MinimumWidth = 100;
        this.colUzmanlik.Name = "colUzmanlik";
        this.colUzmanlik.ReadOnly = true;

        this.colTelefon.DataPropertyName = "Telefon";
        this.colTelefon.FillWeight = 95F;
        this.colTelefon.HeaderText = "Telefon";
        this.colTelefon.MinimumWidth = 90;
        this.colTelefon.Name = "colTelefon";
        this.colTelefon.ReadOnly = true;

        this.colEposta.DataPropertyName = "Eposta";
        this.colEposta.FillWeight = 125F;
        this.colEposta.HeaderText = "E-posta";
        this.colEposta.MinimumWidth = 110;
        this.colEposta.Name = "colEposta";
        this.colEposta.ReadOnly = true;

        this.colIseBaslama.DataPropertyName = "IseBaslamaTarihi";
        this.colIseBaslama.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" };
        this.colIseBaslama.FillWeight = 85F;
        this.colIseBaslama.HeaderText = "İşe Başlama";
        this.colIseBaslama.MinimumWidth = 85;
        this.colIseBaslama.Name = "colIseBaslama";
        this.colIseBaslama.ReadOnly = true;

        this.colAktif.DataPropertyName = "Aktif";
        this.colAktif.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        this.colAktif.FillWeight = 50F;
        this.colAktif.HeaderText = "Aktif";
        this.colAktif.MinimumWidth = 50;
        this.colAktif.Name = "colAktif";
        this.colAktif.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "EgitmenlerControl";
        this.Size = new Size(1200, 780);

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlGovde.ResumeLayout(false);
        this.tlpIcerik.ResumeLayout(false);
        this.pnlForm.ResumeLayout(false);
        this.pnlForm.PerformLayout();
        this.tlpForm.ResumeLayout(false);
        this.tlpForm.PerformLayout();
        this.pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
        this.ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblBaslik;
    private Label lblAltBaslik;
    private TextBox txtArama;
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
    private Label lblTc;
    private TextBox txtTcKimlikNo;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblSoyad;
    private TextBox txtSoyad;
    private Label lblUzmanlik;
    private ComboBox cboUzmanlik;
    private Label lblTelefon;
    private TextBox txtTelefon;
    private Label lblEposta;
    private TextBox txtEposta;
    private Label lblIseBaslama;
    private DateTimePicker dtpIseBaslama;
    private Label lblAktif;
    private CheckBox chkAktif;
    private Panel pnlGrid;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colEgitmenID;
    private DataGridViewTextBoxColumn colTcKimlikNo;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colSoyad;
    private DataGridViewTextBoxColumn colUzmanlik;
    private DataGridViewTextBoxColumn colTelefon;
    private DataGridViewTextBoxColumn colEposta;
    private DataGridViewTextBoxColumn colIseBaslama;
    private DataGridViewTextBoxColumn colAktif;
}
