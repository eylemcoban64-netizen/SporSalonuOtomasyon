#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class UyelerControl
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
        this.lblDogum = new Label();
        this.dtpDogum = new DateTimePicker();
        this.lblCinsiyet = new Label();
        this.cboCinsiyet = new ComboBox();
        this.lblTelefon = new Label();
        this.txtTelefon = new TextBox();
        this.lblEposta = new Label();
        this.txtEposta = new TextBox();
        this.lblAdres = new Label();
        this.txtAdres = new TextBox();
        this.lblPaket = new Label();
        this.cboPaket = new ComboBox();
        this.lblEgitmen = new Label();
        this.cboEgitmen = new ComboBox();
        this.lblBaslangic = new Label();
        this.dtpBaslangic = new DateTimePicker();
        this.lblBitis = new Label();
        this.dtpBitis = new DateTimePicker();
        this.lblBitisNot = new Label();
        this.lblAktif = new Label();
        this.chkAktif = new CheckBox();
        this.pnlGrid = new Panel();
        this.dgv = new DataGridView();
        this.colUyeID = new DataGridViewTextBoxColumn();
        this.colTcKimlikNo = new DataGridViewTextBoxColumn();
        this.colAd = new DataGridViewTextBoxColumn();
        this.colSoyad = new DataGridViewTextBoxColumn();
        this.colTelefon = new DataGridViewTextBoxColumn();
        this.colPaketAdi = new DataGridViewTextBoxColumn();
        this.colEgitmenAdSoyad = new DataGridViewTextBoxColumn();
        this.colBaslangic = new DataGridViewTextBoxColumn();
        this.colBitis = new DataGridViewTextBoxColumn();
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
        this.lblBaslik.Text = "Üyeler";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 52);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Pasif paket/eğitmen seçimi ve silme arşivi trigger'larla denetlenir; üye pasife alınınca açık girişi kapatılır.";

        this.txtArama.BorderStyle = BorderStyle.FixedSingle;
        this.txtArama.Font = new Font("Segoe UI", 10F);
        this.txtArama.Location = new Point(28, 88);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Ad, soyad, T.C., telefon veya paket ara...";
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
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122F));
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        this.tlpForm.Dock = DockStyle.Top;
        this.tlpForm.Location = new Point(0, 0);
        this.tlpForm.Name = "tlpForm";
        this.tlpForm.Padding = new Padding(18, 12, 18, 12);
        this.tlpForm.RowCount = 15;
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.Size = new Size(406, 566);
        this.tlpForm.TabIndex = 0;

        this.lblFormBaslik.BackColor = Color.FromArgb(236, 253, 245);
        this.lblFormBaslik.Dock = DockStyle.Fill;
        this.lblFormBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblFormBaslik.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblFormBaslik.Margin = new Padding(0, 0, 0, 8);
        this.lblFormBaslik.Name = "lblFormBaslik";
        this.lblFormBaslik.Padding = new Padding(10, 0, 0, 0);
        this.lblFormBaslik.Text = "Yeni Üye";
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
        this.txtTcKimlikNo.Margin = new Padding(0, 3, 0, 3);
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
        this.txtAd.Margin = new Padding(0, 3, 0, 3);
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
        this.txtSoyad.Margin = new Padding(0, 3, 0, 3);
        this.txtSoyad.MaxLength = 50;
        this.txtSoyad.Name = "txtSoyad";
        this.tlpForm.Controls.Add(this.txtSoyad, 1, 3);

        this.lblDogum.AutoSize = true;
        this.lblDogum.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblDogum.Margin = new Padding(0, 7, 6, 0);
        this.lblDogum.Name = "lblDogum";
        this.lblDogum.Text = "Doğum Tarihi";
        this.tlpForm.Controls.Add(this.lblDogum, 0, 4);

        this.dtpDogum.Dock = DockStyle.Fill;
        this.dtpDogum.Font = new Font("Segoe UI", 10F);
        this.dtpDogum.Format = DateTimePickerFormat.Short;
        this.dtpDogum.Margin = new Padding(0, 3, 0, 3);
        this.dtpDogum.Name = "dtpDogum";
        this.dtpDogum.ShowCheckBox = true;
        this.tlpForm.Controls.Add(this.dtpDogum, 1, 4);

        this.lblCinsiyet.AutoSize = true;
        this.lblCinsiyet.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblCinsiyet.Margin = new Padding(0, 7, 6, 0);
        this.lblCinsiyet.Name = "lblCinsiyet";
        this.lblCinsiyet.Text = "Cinsiyet";
        this.tlpForm.Controls.Add(this.lblCinsiyet, 0, 5);

        this.cboCinsiyet.Dock = DockStyle.Fill;
        this.cboCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboCinsiyet.Font = new Font("Segoe UI", 10F);
        this.cboCinsiyet.Items.AddRange(new object[] { "Kadın", "Erkek", "Belirtilmedi" });
        this.cboCinsiyet.Margin = new Padding(0, 3, 0, 3);
        this.cboCinsiyet.Name = "cboCinsiyet";
        this.tlpForm.Controls.Add(this.cboCinsiyet, 1, 5);

        this.lblTelefon.AutoSize = true;
        this.lblTelefon.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblTelefon.Margin = new Padding(0, 7, 6, 0);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Text = "Telefon *";
        this.tlpForm.Controls.Add(this.lblTelefon, 0, 6);

        this.txtTelefon.BorderStyle = BorderStyle.FixedSingle;
        this.txtTelefon.Dock = DockStyle.Fill;
        this.txtTelefon.Font = new Font("Segoe UI", 10F);
        this.txtTelefon.Margin = new Padding(0, 3, 0, 3);
        this.txtTelefon.MaxLength = 20;
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.PlaceholderText = "05xx xxx xx xx";
        this.tlpForm.Controls.Add(this.txtTelefon, 1, 6);

        this.lblEposta.AutoSize = true;
        this.lblEposta.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblEposta.Margin = new Padding(0, 7, 6, 0);
        this.lblEposta.Name = "lblEposta";
        this.lblEposta.Text = "E-posta";
        this.tlpForm.Controls.Add(this.lblEposta, 0, 7);

        this.txtEposta.BorderStyle = BorderStyle.FixedSingle;
        this.txtEposta.Dock = DockStyle.Fill;
        this.txtEposta.Font = new Font("Segoe UI", 10F);
        this.txtEposta.Margin = new Padding(0, 3, 0, 3);
        this.txtEposta.MaxLength = 120;
        this.txtEposta.Name = "txtEposta";
        this.txtEposta.PlaceholderText = "ornek@eposta.com";
        this.tlpForm.Controls.Add(this.txtEposta, 1, 7);

        this.lblAdres.AutoSize = true;
        this.lblAdres.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAdres.Margin = new Padding(0, 7, 6, 0);
        this.lblAdres.Name = "lblAdres";
        this.lblAdres.Text = "Adres";
        this.tlpForm.Controls.Add(this.lblAdres, 0, 8);

        this.txtAdres.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtAdres.BorderStyle = BorderStyle.FixedSingle;
        this.txtAdres.Font = new Font("Segoe UI", 10F);
        this.txtAdres.Location = new Point(140, 316);
        this.txtAdres.Margin = new Padding(0, 3, 0, 4);
        this.txtAdres.MaxLength = 300;
        this.txtAdres.Multiline = true;
        this.txtAdres.Name = "txtAdres";
        this.txtAdres.ScrollBars = ScrollBars.Vertical;
        this.txtAdres.Size = new Size(248, 52);
        this.txtAdres.TabIndex = 8;
        this.tlpForm.Controls.Add(this.txtAdres, 1, 8);

        this.lblPaket.AutoSize = true;
        this.lblPaket.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblPaket.Margin = new Padding(0, 7, 6, 0);
        this.lblPaket.Name = "lblPaket";
        this.lblPaket.Text = "Üyelik Paketi *";
        this.tlpForm.Controls.Add(this.lblPaket, 0, 9);

        this.cboPaket.Dock = DockStyle.Fill;
        this.cboPaket.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboPaket.Font = new Font("Segoe UI", 10F);
        this.cboPaket.Margin = new Padding(0, 3, 0, 3);
        this.cboPaket.Name = "cboPaket";
        this.tlpForm.Controls.Add(this.cboPaket, 1, 9);

        this.lblEgitmen.AutoSize = true;
        this.lblEgitmen.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblEgitmen.Margin = new Padding(0, 7, 6, 0);
        this.lblEgitmen.Name = "lblEgitmen";
        this.lblEgitmen.Text = "Eğitmen";
        this.tlpForm.Controls.Add(this.lblEgitmen, 0, 10);

        this.cboEgitmen.Dock = DockStyle.Fill;
        this.cboEgitmen.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboEgitmen.Font = new Font("Segoe UI", 10F);
        this.cboEgitmen.Margin = new Padding(0, 3, 0, 3);
        this.cboEgitmen.Name = "cboEgitmen";
        this.tlpForm.Controls.Add(this.cboEgitmen, 1, 10);

        this.lblBaslangic.AutoSize = true;
        this.lblBaslangic.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblBaslangic.Margin = new Padding(0, 7, 6, 0);
        this.lblBaslangic.Name = "lblBaslangic";
        this.lblBaslangic.Text = "Üyelik Başlangıcı *";
        this.tlpForm.Controls.Add(this.lblBaslangic, 0, 11);

        this.dtpBaslangic.Dock = DockStyle.Fill;
        this.dtpBaslangic.Font = new Font("Segoe UI", 10F);
        this.dtpBaslangic.Format = DateTimePickerFormat.Short;
        this.dtpBaslangic.Margin = new Padding(0, 3, 0, 3);
        this.dtpBaslangic.Name = "dtpBaslangic";
        this.tlpForm.Controls.Add(this.dtpBaslangic, 1, 11);

        this.lblBitis.AutoSize = true;
        this.lblBitis.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblBitis.Margin = new Padding(0, 7, 6, 0);
        this.lblBitis.Name = "lblBitis";
        this.lblBitis.Text = "Üyelik Bitişi";
        this.tlpForm.Controls.Add(this.lblBitis, 0, 12);

        this.dtpBitis.Dock = DockStyle.Fill;
        this.dtpBitis.Font = new Font("Segoe UI", 10F);
        this.dtpBitis.Format = DateTimePickerFormat.Short;
        this.dtpBitis.Margin = new Padding(0, 3, 0, 2);
        this.dtpBitis.Name = "dtpBitis";
        this.dtpBitis.ShowCheckBox = true;
        this.tlpForm.Controls.Add(this.dtpBitis, 1, 12);

        this.lblBitisNot.AutoSize = false;
        this.lblBitisNot.Dock = DockStyle.Fill;
        this.lblBitisNot.Font = new Font("Segoe UI", 8.25F);
        this.lblBitisNot.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblBitisNot.Margin = new Padding(0, 0, 0, 2);
        this.lblBitisNot.Name = "lblBitisNot";
        this.lblBitisNot.Text = "İşaretli değilse bitiş tarihi, paket süresine göre veritabanında otomatik hesaplanır.";
        this.tlpForm.Controls.Add(this.lblBitisNot, 1, 13);

        this.lblAktif.AutoSize = true;
        this.lblAktif.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAktif.Margin = new Padding(0, 7, 6, 0);
        this.lblAktif.Name = "lblAktif";
        this.lblAktif.Text = "Durum";
        this.tlpForm.Controls.Add(this.lblAktif, 0, 14);

        this.chkAktif.AutoSize = true;
        this.chkAktif.Checked = true;
        this.chkAktif.CheckState = CheckState.Checked;
        this.chkAktif.Font = new Font("Segoe UI", 10F);
        this.chkAktif.Margin = new Padding(0, 5, 0, 2);
        this.chkAktif.Name = "chkAktif";
        this.chkAktif.Text = "Aktif (satış ve girişe açık)";
        this.tlpForm.Controls.Add(this.chkAktif, 1, 14);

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
            this.colUyeID, this.colTcKimlikNo, this.colAd, this.colSoyad, this.colTelefon,
            this.colPaketAdi, this.colEgitmenAdSoyad, this.colBaslangic, this.colBitis, this.colAktif });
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

        this.colUyeID.DataPropertyName = "UyeID";
        this.colUyeID.FillWeight = 36F;
        this.colUyeID.HeaderText = "ID";
        this.colUyeID.MinimumWidth = 36;
        this.colUyeID.Name = "colUyeID";
        this.colUyeID.ReadOnly = true;

        this.colTcKimlikNo.DataPropertyName = "TcKimlikNo";
        this.colTcKimlikNo.FillWeight = 82F;
        this.colTcKimlikNo.HeaderText = "T.C. Kimlik No";
        this.colTcKimlikNo.MinimumWidth = 82;
        this.colTcKimlikNo.Name = "colTcKimlikNo";
        this.colTcKimlikNo.ReadOnly = true;

        this.colAd.DataPropertyName = "Ad";
        this.colAd.FillWeight = 62F;
        this.colAd.HeaderText = "Ad";
        this.colAd.MinimumWidth = 58;
        this.colAd.Name = "colAd";
        this.colAd.ReadOnly = true;

        this.colSoyad.DataPropertyName = "Soyad";
        this.colSoyad.FillWeight = 66F;
        this.colSoyad.HeaderText = "Soyad";
        this.colSoyad.MinimumWidth = 60;
        this.colSoyad.Name = "colSoyad";
        this.colSoyad.ReadOnly = true;

        this.colTelefon.DataPropertyName = "Telefon";
        this.colTelefon.FillWeight = 88F;
        this.colTelefon.HeaderText = "Telefon";
        this.colTelefon.MinimumWidth = 86;
        this.colTelefon.Name = "colTelefon";
        this.colTelefon.ReadOnly = true;

        this.colPaketAdi.DataPropertyName = "PaketAdi";
        this.colPaketAdi.FillWeight = 96F;
        this.colPaketAdi.HeaderText = "Paket";
        this.colPaketAdi.MinimumWidth = 88;
        this.colPaketAdi.Name = "colPaketAdi";
        this.colPaketAdi.ReadOnly = true;

        this.colEgitmenAdSoyad.DataPropertyName = "EgitmenAdSoyad";
        this.colEgitmenAdSoyad.FillWeight = 96F;
        this.colEgitmenAdSoyad.HeaderText = "Eğitmen";
        this.colEgitmenAdSoyad.MinimumWidth = 88;
        this.colEgitmenAdSoyad.Name = "colEgitmenAdSoyad";
        this.colEgitmenAdSoyad.ReadOnly = true;

        this.colBaslangic.DataPropertyName = "UyelikBaslangicTarihi";
        this.colBaslangic.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" };
        this.colBaslangic.FillWeight = 80F;
        this.colBaslangic.HeaderText = "Başlangıç";
        this.colBaslangic.MinimumWidth = 78;
        this.colBaslangic.Name = "colBaslangic";
        this.colBaslangic.ReadOnly = true;

        this.colBitis.DataPropertyName = "UyelikBitisTarihi";
        this.colBitis.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" };
        this.colBitis.FillWeight = 80F;
        this.colBitis.HeaderText = "Bitiş";
        this.colBitis.MinimumWidth = 78;
        this.colBitis.Name = "colBitis";
        this.colBitis.ReadOnly = true;

        this.colAktif.DataPropertyName = "Aktif";
        this.colAktif.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        this.colAktif.FillWeight = 48F;
        this.colAktif.HeaderText = "Aktif";
        this.colAktif.MinimumWidth = 48;
        this.colAktif.Name = "colAktif";
        this.colAktif.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "UyelerControl";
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
    private Label lblDogum;
    private DateTimePicker dtpDogum;
    private Label lblCinsiyet;
    private ComboBox cboCinsiyet;
    private Label lblTelefon;
    private TextBox txtTelefon;
    private Label lblEposta;
    private TextBox txtEposta;
    private Label lblAdres;
    private TextBox txtAdres;
    private Label lblPaket;
    private ComboBox cboPaket;
    private Label lblEgitmen;
    private ComboBox cboEgitmen;
    private Label lblBaslangic;
    private DateTimePicker dtpBaslangic;
    private Label lblBitis;
    private DateTimePicker dtpBitis;
    private Label lblBitisNot;
    private Label lblAktif;
    private CheckBox chkAktif;
    private Panel pnlGrid;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colUyeID;
    private DataGridViewTextBoxColumn colTcKimlikNo;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colSoyad;
    private DataGridViewTextBoxColumn colTelefon;
    private DataGridViewTextBoxColumn colPaketAdi;
    private DataGridViewTextBoxColumn colEgitmenAdSoyad;
    private DataGridViewTextBoxColumn colBaslangic;
    private DataGridViewTextBoxColumn colBitis;
    private DataGridViewTextBoxColumn colAktif;
}
