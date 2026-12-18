#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class SatislarControl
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
        this.lblUye = new Label();
        this.cboUye = new ComboBox();
        this.lblPaket = new Label();
        this.cboPaket = new ComboBox();
        this.lblEgitmen = new Label();
        this.cboEgitmen = new ComboBox();
        this.lblAdet = new Label();
        this.numAdet = new NumericUpDown();
        this.lblBirimFiyat = new Label();
        this.numBirimFiyat = new NumericUpDown();
        this.lblIndirim = new Label();
        this.numIndirim = new NumericUpDown();
        this.lblOdeme = new Label();
        this.cboOdeme = new ComboBox();
        this.lblSatisTarihi = new Label();
        this.dtpSatisTarihi = new DateTimePicker();
        this.lblAciklama = new Label();
        this.txtAciklama = new TextBox();
        this.lblToplam = new Label();
        this.lblNot = new Label();
        this.pnlGrid = new Panel();
        this.dgv = new DataGridView();
        this.colSatisID = new DataGridViewTextBoxColumn();
        this.colSatisTarihi = new DataGridViewTextBoxColumn();
        this.colUyeAdSoyad = new DataGridViewTextBoxColumn();
        this.colPaketAdi = new DataGridViewTextBoxColumn();
        this.colAdet = new DataGridViewTextBoxColumn();
        this.colBirimFiyat = new DataGridViewTextBoxColumn();
        this.colIndirimTutar = new DataGridViewTextBoxColumn();
        this.colToplamTutar = new DataGridViewTextBoxColumn();
        this.colOdemeYontemi = new DataGridViewTextBoxColumn();

        this.pnlHeader.SuspendLayout();
        this.pnlGovde.SuspendLayout();
        this.tlpIcerik.SuspendLayout();
        this.pnlForm.SuspendLayout();
        this.tlpForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAdet)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBirimFiyat)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numIndirim)).BeginInit();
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
        this.lblBaslik.Text = "Satışlar";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 52);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Toplam tutar veritabanında hesaplanır; pasif üye/paket/eğitmen engeli ve silme arşivi trigger'larla denetlenir.";

        this.txtArama.BorderStyle = BorderStyle.FixedSingle;
        this.txtArama.Font = new Font("Segoe UI", 10F);
        this.txtArama.Location = new Point(28, 88);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Üye, paket, ödeme veya açıklama ara...";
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
        this.tlpForm.Padding = new Padding(18, 16, 18, 18);
        this.tlpForm.RowCount = 12;
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        this.tlpForm.Size = new Size(406, 540);
        this.tlpForm.TabIndex = 0;

        this.lblFormBaslik.BackColor = Color.FromArgb(236, 253, 245);
        this.lblFormBaslik.Dock = DockStyle.Fill;
        this.lblFormBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblFormBaslik.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblFormBaslik.Margin = new Padding(0, 0, 0, 12);
        this.lblFormBaslik.Name = "lblFormBaslik";
        this.lblFormBaslik.Padding = new Padding(10, 0, 0, 0);
        this.lblFormBaslik.Text = "Yeni Satış";
        this.lblFormBaslik.TextAlign = ContentAlignment.MiddleLeft;
        this.tlpForm.Controls.Add(this.lblFormBaslik, 0, 0);
        this.tlpForm.SetColumnSpan(this.lblFormBaslik, 2);

        this.lblUye.AutoSize = true;
        this.lblUye.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblUye.Margin = new Padding(0, 7, 6, 0);
        this.lblUye.Name = "lblUye";
        this.lblUye.Text = "Üye *";
        this.tlpForm.Controls.Add(this.lblUye, 0, 1);

        this.cboUye.Dock = DockStyle.Fill;
        this.cboUye.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboUye.Font = new Font("Segoe UI", 10F);
        this.cboUye.Margin = new Padding(0, 3, 0, 6);
        this.cboUye.Name = "cboUye";
        this.tlpForm.Controls.Add(this.cboUye, 1, 1);

        this.lblPaket.AutoSize = true;
        this.lblPaket.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblPaket.Margin = new Padding(0, 7, 6, 0);
        this.lblPaket.Name = "lblPaket";
        this.lblPaket.Text = "Paket *";
        this.tlpForm.Controls.Add(this.lblPaket, 0, 2);

        this.cboPaket.Dock = DockStyle.Fill;
        this.cboPaket.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboPaket.Font = new Font("Segoe UI", 10F);
        this.cboPaket.Margin = new Padding(0, 3, 0, 6);
        this.cboPaket.Name = "cboPaket";
        this.tlpForm.Controls.Add(this.cboPaket, 1, 2);

        this.lblEgitmen.AutoSize = true;
        this.lblEgitmen.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblEgitmen.Margin = new Padding(0, 7, 6, 0);
        this.lblEgitmen.Name = "lblEgitmen";
        this.lblEgitmen.Text = "Eğitmen";
        this.tlpForm.Controls.Add(this.lblEgitmen, 0, 3);

        this.cboEgitmen.Dock = DockStyle.Fill;
        this.cboEgitmen.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboEgitmen.Font = new Font("Segoe UI", 10F);
        this.cboEgitmen.Margin = new Padding(0, 3, 0, 6);
        this.cboEgitmen.Name = "cboEgitmen";
        this.tlpForm.Controls.Add(this.cboEgitmen, 1, 3);

        this.lblAdet.AutoSize = true;
        this.lblAdet.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAdet.Margin = new Padding(0, 7, 6, 0);
        this.lblAdet.Name = "lblAdet";
        this.lblAdet.Text = "Adet *";
        this.tlpForm.Controls.Add(this.lblAdet, 0, 4);

        this.numAdet.Dock = DockStyle.Fill;
        this.numAdet.Font = new Font("Segoe UI", 10F);
        this.numAdet.Location = new Point(140, 199);
        this.numAdet.Margin = new Padding(0, 3, 0, 6);
        this.numAdet.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
        this.numAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numAdet.Name = "numAdet";
        this.numAdet.Size = new Size(248, 30);
        this.numAdet.TabIndex = 4;
        this.numAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.tlpForm.Controls.Add(this.numAdet, 1, 4);

        this.lblBirimFiyat.AutoSize = true;
        this.lblBirimFiyat.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblBirimFiyat.Margin = new Padding(0, 7, 6, 0);
        this.lblBirimFiyat.Name = "lblBirimFiyat";
        this.lblBirimFiyat.Text = "Birim Fiyat (₺) *";
        this.tlpForm.Controls.Add(this.lblBirimFiyat, 0, 5);

        this.numBirimFiyat.DecimalPlaces = 2;
        this.numBirimFiyat.Dock = DockStyle.Fill;
        this.numBirimFiyat.Font = new Font("Segoe UI", 10F);
        this.numBirimFiyat.Increment = new decimal(new int[] { 50, 0, 0, 0 });
        this.numBirimFiyat.Location = new Point(140, 238);
        this.numBirimFiyat.Margin = new Padding(0, 3, 0, 6);
        this.numBirimFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numBirimFiyat.Name = "numBirimFiyat";
        this.numBirimFiyat.Size = new Size(248, 30);
        this.numBirimFiyat.TabIndex = 5;
        this.numBirimFiyat.ThousandsSeparator = true;
        this.tlpForm.Controls.Add(this.numBirimFiyat, 1, 5);

        this.lblIndirim.AutoSize = true;
        this.lblIndirim.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblIndirim.Margin = new Padding(0, 7, 6, 0);
        this.lblIndirim.Name = "lblIndirim";
        this.lblIndirim.Text = "İndirim (₺)";
        this.tlpForm.Controls.Add(this.lblIndirim, 0, 6);

        this.numIndirim.DecimalPlaces = 2;
        this.numIndirim.Dock = DockStyle.Fill;
        this.numIndirim.Font = new Font("Segoe UI", 10F);
        this.numIndirim.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        this.numIndirim.Location = new Point(140, 277);
        this.numIndirim.Margin = new Padding(0, 3, 0, 6);
        this.numIndirim.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numIndirim.Name = "numIndirim";
        this.numIndirim.Size = new Size(248, 30);
        this.numIndirim.TabIndex = 6;
        this.numIndirim.ThousandsSeparator = true;
        this.tlpForm.Controls.Add(this.numIndirim, 1, 6);

        this.lblOdeme.AutoSize = true;
        this.lblOdeme.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblOdeme.Margin = new Padding(0, 7, 6, 0);
        this.lblOdeme.Name = "lblOdeme";
        this.lblOdeme.Text = "Ödeme Yöntemi *";
        this.tlpForm.Controls.Add(this.lblOdeme, 0, 7);

        this.cboOdeme.Dock = DockStyle.Fill;
        this.cboOdeme.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboOdeme.Font = new Font("Segoe UI", 10F);
        this.cboOdeme.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale/EFT", "Diğer" });
        this.cboOdeme.Margin = new Padding(0, 3, 0, 6);
        this.cboOdeme.Name = "cboOdeme";
        this.tlpForm.Controls.Add(this.cboOdeme, 1, 7);

        this.lblSatisTarihi.AutoSize = true;
        this.lblSatisTarihi.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblSatisTarihi.Margin = new Padding(0, 7, 6, 0);
        this.lblSatisTarihi.Name = "lblSatisTarihi";
        this.lblSatisTarihi.Text = "Satış Tarihi";
        this.tlpForm.Controls.Add(this.lblSatisTarihi, 0, 8);

        this.dtpSatisTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
        this.dtpSatisTarihi.Dock = DockStyle.Fill;
        this.dtpSatisTarihi.Font = new Font("Segoe UI", 10F);
        this.dtpSatisTarihi.Format = DateTimePickerFormat.Custom;
        this.dtpSatisTarihi.Margin = new Padding(0, 3, 0, 6);
        this.dtpSatisTarihi.Name = "dtpSatisTarihi";
        this.dtpSatisTarihi.ShowCheckBox = true;
        this.tlpForm.Controls.Add(this.dtpSatisTarihi, 1, 8);

        this.lblAciklama.AutoSize = true;
        this.lblAciklama.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAciklama.Margin = new Padding(0, 7, 6, 0);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Açıklama";
        this.tlpForm.Controls.Add(this.lblAciklama, 0, 9);

        this.txtAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtAciklama.BorderStyle = BorderStyle.FixedSingle;
        this.txtAciklama.Font = new Font("Segoe UI", 10F);
        this.txtAciklama.Location = new Point(140, 417);
        this.txtAciklama.MaxLength = 300;
        this.txtAciklama.Multiline = true;
        this.txtAciklama.Name = "txtAciklama";
        this.txtAciklama.ScrollBars = ScrollBars.Vertical;
        this.txtAciklama.Size = new Size(248, 60);
        this.txtAciklama.TabIndex = 9;
        this.tlpForm.Controls.Add(this.txtAciklama, 1, 9);

        this.lblToplam.BackColor = Color.FromArgb(240, 253, 244);
        this.lblToplam.Dock = DockStyle.Fill;
        this.lblToplam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblToplam.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblToplam.Margin = new Padding(0, 4, 0, 8);
        this.lblToplam.Name = "lblToplam";
        this.lblToplam.Padding = new Padding(10, 0, 0, 0);
        this.lblToplam.Text = "Toplam Tutar: 0,00 ₺";
        this.lblToplam.TextAlign = ContentAlignment.MiddleLeft;
        this.tlpForm.Controls.Add(this.lblToplam, 0, 10);
        this.tlpForm.SetColumnSpan(this.lblToplam, 2);

        this.lblNot.AutoSize = false;
        this.lblNot.Dock = DockStyle.Fill;
        this.lblNot.Font = new Font("Segoe UI", 8.25F);
        this.lblNot.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblNot.Margin = new Padding(0, 2, 0, 0);
        this.lblNot.Name = "lblNot";
        this.lblNot.Text = "Birim fiyat, satış anındaki tarihsel fiyattır. Yeni kayıtta paket seçilince güncel paket fiyatı yüklenir; dilerseniz değiştirebilirsiniz.";
        this.tlpForm.Controls.Add(this.lblNot, 0, 11);
        this.tlpForm.SetColumnSpan(this.lblNot, 2);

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
            this.colSatisID, this.colSatisTarihi, this.colUyeAdSoyad, this.colPaketAdi, this.colAdet,
            this.colBirimFiyat, this.colIndirimTutar, this.colToplamTutar, this.colOdemeYontemi });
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

        this.colSatisID.DataPropertyName = "SatisID";
        this.colSatisID.FillWeight = 38F;
        this.colSatisID.HeaderText = "No";
        this.colSatisID.MinimumWidth = 38;
        this.colSatisID.Name = "colSatisID";
        this.colSatisID.ReadOnly = true;

        this.colSatisTarihi.DataPropertyName = "SatisTarihi";
        this.colSatisTarihi.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colSatisTarihi.FillWeight = 96F;
        this.colSatisTarihi.HeaderText = "Satış Tarihi";
        this.colSatisTarihi.MinimumWidth = 94;
        this.colSatisTarihi.Name = "colSatisTarihi";
        this.colSatisTarihi.ReadOnly = true;

        this.colUyeAdSoyad.DataPropertyName = "UyeAdSoyad";
        this.colUyeAdSoyad.FillWeight = 96F;
        this.colUyeAdSoyad.HeaderText = "Üye";
        this.colUyeAdSoyad.MinimumWidth = 90;
        this.colUyeAdSoyad.Name = "colUyeAdSoyad";
        this.colUyeAdSoyad.ReadOnly = true;

        this.colPaketAdi.DataPropertyName = "PaketAdi";
        this.colPaketAdi.FillWeight = 92F;
        this.colPaketAdi.HeaderText = "Paket";
        this.colPaketAdi.MinimumWidth = 86;
        this.colPaketAdi.Name = "colPaketAdi";
        this.colPaketAdi.ReadOnly = true;

        this.colAdet.DataPropertyName = "Adet";
        this.colAdet.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(0, 0, 8, 0) };
        this.colAdet.FillWeight = 46F;
        this.colAdet.HeaderText = "Adet";
        this.colAdet.MinimumWidth = 46;
        this.colAdet.Name = "colAdet";
        this.colAdet.ReadOnly = true;

        this.colBirimFiyat.DataPropertyName = "BirimFiyat";
        this.colBirimFiyat.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2", Padding = new Padding(0, 0, 8, 0) };
        this.colBirimFiyat.FillWeight = 72F;
        this.colBirimFiyat.HeaderText = "Birim Fiyat";
        this.colBirimFiyat.MinimumWidth = 72;
        this.colBirimFiyat.Name = "colBirimFiyat";
        this.colBirimFiyat.ReadOnly = true;

        this.colIndirimTutar.DataPropertyName = "IndirimTutar";
        this.colIndirimTutar.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2", Padding = new Padding(0, 0, 8, 0) };
        this.colIndirimTutar.FillWeight = 70F;
        this.colIndirimTutar.HeaderText = "İndirim";
        this.colIndirimTutar.MinimumWidth = 70;
        this.colIndirimTutar.Name = "colIndirimTutar";
        this.colIndirimTutar.ReadOnly = true;

        this.colToplamTutar.DataPropertyName = "ToplamTutar";
        this.colToplamTutar.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2", Padding = new Padding(0, 0, 8, 0) };
        this.colToplamTutar.FillWeight = 80F;
        this.colToplamTutar.HeaderText = "Toplam";
        this.colToplamTutar.MinimumWidth = 78;
        this.colToplamTutar.Name = "colToplamTutar";
        this.colToplamTutar.ReadOnly = true;

        this.colOdemeYontemi.DataPropertyName = "OdemeYontemi";
        this.colOdemeYontemi.FillWeight = 84F;
        this.colOdemeYontemi.HeaderText = "Ödeme";
        this.colOdemeYontemi.MinimumWidth = 80;
        this.colOdemeYontemi.Name = "colOdemeYontemi";
        this.colOdemeYontemi.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "SatislarControl";
        this.Size = new Size(1200, 780);

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlGovde.ResumeLayout(false);
        this.tlpIcerik.ResumeLayout(false);
        this.pnlForm.ResumeLayout(false);
        this.pnlForm.PerformLayout();
        this.tlpForm.ResumeLayout(false);
        this.tlpForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAdet)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBirimFiyat)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numIndirim)).EndInit();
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
    private Label lblUye;
    private ComboBox cboUye;
    private Label lblPaket;
    private ComboBox cboPaket;
    private Label lblEgitmen;
    private ComboBox cboEgitmen;
    private Label lblAdet;
    private NumericUpDown numAdet;
    private Label lblBirimFiyat;
    private NumericUpDown numBirimFiyat;
    private Label lblIndirim;
    private NumericUpDown numIndirim;
    private Label lblOdeme;
    private ComboBox cboOdeme;
    private Label lblSatisTarihi;
    private DateTimePicker dtpSatisTarihi;
    private Label lblAciklama;
    private TextBox txtAciklama;
    private Label lblToplam;
    private Label lblNot;
    private Panel pnlGrid;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colSatisID;
    private DataGridViewTextBoxColumn colSatisTarihi;
    private DataGridViewTextBoxColumn colUyeAdSoyad;
    private DataGridViewTextBoxColumn colPaketAdi;
    private DataGridViewTextBoxColumn colAdet;
    private DataGridViewTextBoxColumn colBirimFiyat;
    private DataGridViewTextBoxColumn colIndirimTutar;
    private DataGridViewTextBoxColumn colToplamTutar;
    private DataGridViewTextBoxColumn colOdemeYontemi;
}
