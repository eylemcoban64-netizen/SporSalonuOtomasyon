#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class OverviewControl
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
        this.lblGuncelleme = new Label();
        this.btnYenile = new Button();
        this.pnlHeaderCizgi = new Panel();
        this.pnlGovde = new Panel();
        this.tlpKartlar = new TableLayoutPanel();
        this.pnlAlt = new Panel();
        this.tlpAltlik = new TableLayoutPanel();
        this.pnlSatis = new Panel();
        this.lblSatisBaslik = new Label();
        this.dgvSonSatislar = new DataGridView();
        this.colSatisTarihi = new DataGridViewTextBoxColumn();
        this.colSatisUye = new DataGridViewTextBoxColumn();
        this.colSatisPaket = new DataGridViewTextBoxColumn();
        this.colSatisToplam = new DataGridViewTextBoxColumn();
        this.colSatisOdeme = new DataGridViewTextBoxColumn();
        this.pnlGiris = new Panel();
        this.lblGirisBaslik = new Label();
        this.dgvSonGirisler = new DataGridView();
        this.colGirisZamani = new DataGridViewTextBoxColumn();
        this.colGirisUye = new DataGridViewTextBoxColumn();
        this.colGirisYontem = new DataGridViewTextBoxColumn();
        this.colGirisCikis = new DataGridViewTextBoxColumn();
        this.colGirisSure = new DataGridViewTextBoxColumn();

        this.pnlHeader.SuspendLayout();
        this.pnlGovde.SuspendLayout();
        this.pnlAlt.SuspendLayout();
        this.tlpAltlik.SuspendLayout();
        this.pnlSatis.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSonSatislar)).BeginInit();
        this.pnlGiris.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSonGirisler)).BeginInit();
        this.SuspendLayout();

        this.pnlHeader.BackColor = Color.White;
        this.pnlHeader.Controls.Add(this.lblBaslik);
        this.pnlHeader.Controls.Add(this.lblAltBaslik);
        this.pnlHeader.Controls.Add(this.lblGuncelleme);
        this.pnlHeader.Controls.Add(this.btnYenile);
        this.pnlHeader.Controls.Add(this.pnlHeaderCizgi);
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Location = new Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(1200, 92);
        this.pnlHeader.TabIndex = 0;

        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        this.lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblBaslik.Location = new Point(26, 14);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Text = "Genel Bakış";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 50);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Spor salonu otomasyonunun anlık özeti — tüm veriler stored procedure'ler ile tazelenir.";

        this.lblGuncelleme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.lblGuncelleme.AutoSize = false;
        this.lblGuncelleme.BackColor = Color.White;
        this.lblGuncelleme.Font = new Font("Segoe UI", 8.5F);
        this.lblGuncelleme.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblGuncelleme.Location = new Point(796, 38);
        this.lblGuncelleme.Name = "lblGuncelleme";
        this.lblGuncelleme.Size = new Size(260, 20);
        this.lblGuncelleme.Text = "Son güncelleme: —";
        this.lblGuncelleme.TextAlign = ContentAlignment.MiddleRight;

        this.btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnYenile.BackColor = Color.FromArgb(17, 24, 39);
        this.btnYenile.Cursor = Cursors.Hand;
        this.btnYenile.FlatAppearance.BorderSize = 0;
        this.btnYenile.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnYenile.FlatStyle = FlatStyle.Flat;
        this.btnYenile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnYenile.ForeColor = Color.White;
        this.btnYenile.Location = new Point(1068, 28);
        this.btnYenile.Name = "btnYenile";
        this.btnYenile.Size = new Size(104, 34);
        this.btnYenile.TabIndex = 1;
        this.btnYenile.Text = "Yenile";
        this.btnYenile.UseVisualStyleBackColor = false;

        this.pnlHeaderCizgi.BackColor = Color.FromArgb(229, 231, 235);
        this.pnlHeaderCizgi.Dock = DockStyle.Bottom;
        this.pnlHeaderCizgi.Location = new Point(0, 91);
        this.pnlHeaderCizgi.Name = "pnlHeaderCizgi";
        this.pnlHeaderCizgi.Size = new Size(1200, 1);

        this.pnlGovde.BackColor = Color.FromArgb(243, 244, 246);
        this.pnlGovde.Controls.Add(this.pnlAlt);
        this.pnlGovde.Controls.Add(this.tlpKartlar);
        this.pnlGovde.Dock = DockStyle.Fill;
        this.pnlGovde.Location = new Point(0, 92);
        this.pnlGovde.Name = "pnlGovde";
        this.pnlGovde.Padding = new Padding(22, 18, 22, 22);
        this.pnlGovde.Size = new Size(1200, 688);
        this.pnlGovde.TabIndex = 1;

        /* ---------- Özet kartları (içerikleri kodda eklenir) ---------- */
        this.tlpKartlar.BackColor = Color.FromArgb(243, 244, 246);
        this.tlpKartlar.ColumnCount = 4;
        this.tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        this.tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        this.tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        this.tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        this.tlpKartlar.Dock = DockStyle.Top;
        this.tlpKartlar.Location = new Point(22, 18);
        this.tlpKartlar.Name = "tlpKartlar";
        this.tlpKartlar.RowCount = 2;
        this.tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        this.tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        this.tlpKartlar.Size = new Size(1156, 212);
        this.tlpKartlar.TabIndex = 0;

        /* ---------- Alt paneller ---------- */
        this.pnlAlt.BackColor = Color.FromArgb(243, 244, 246);
        this.pnlAlt.Controls.Add(this.tlpAltlik);
        this.pnlAlt.Dock = DockStyle.Fill;
        this.pnlAlt.Location = new Point(22, 230);
        this.pnlAlt.Name = "pnlAlt";
        this.pnlAlt.Size = new Size(1156, 436);
        this.pnlAlt.TabIndex = 1;

        this.tlpAltlik.BackColor = Color.FromArgb(243, 244, 246);
        this.tlpAltlik.ColumnCount = 2;
        this.tlpAltlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        this.tlpAltlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        this.tlpAltlik.Controls.Add(this.pnlSatis, 0, 0);
        this.tlpAltlik.Controls.Add(this.pnlGiris, 1, 0);
        this.tlpAltlik.Dock = DockStyle.Fill;
        this.tlpAltlik.Location = new Point(0, 0);
        this.tlpAltlik.Name = "tlpAltlik";
        this.tlpAltlik.RowCount = 1;
        this.tlpAltlik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        this.tlpAltlik.Size = new Size(1156, 436);
        this.tlpAltlik.TabIndex = 0;

        this.pnlSatis.BackColor = Color.White;
        this.pnlSatis.Controls.Add(this.dgvSonSatislar);
        this.pnlSatis.Controls.Add(this.lblSatisBaslik);
        this.pnlSatis.Dock = DockStyle.Fill;
        this.pnlSatis.Location = new Point(0, 0);
        this.pnlSatis.Margin = new Padding(0, 0, 14, 0);
        this.pnlSatis.Name = "pnlSatis";
        this.pnlSatis.Padding = new Padding(14, 8, 14, 14);
        this.pnlSatis.Size = new Size(656, 436);
        this.pnlSatis.TabIndex = 0;

        this.lblSatisBaslik.Dock = DockStyle.Top;
        this.lblSatisBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        this.lblSatisBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblSatisBaslik.Location = new Point(14, 8);
        this.lblSatisBaslik.Name = "lblSatisBaslik";
        this.lblSatisBaslik.Size = new Size(628, 36);
        this.lblSatisBaslik.Text = "Son Satışlar";
        this.lblSatisBaslik.TextAlign = ContentAlignment.MiddleLeft;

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

        this.dgvSonSatislar.AllowUserToAddRows = false;
        this.dgvSonSatislar.AllowUserToDeleteRows = false;
        this.dgvSonSatislar.AllowUserToResizeRows = false;
        this.dgvSonSatislar.AutoGenerateColumns = false;
        this.dgvSonSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvSonSatislar.BackgroundColor = Color.White;
        this.dgvSonSatislar.BorderStyle = BorderStyle.None;
        this.dgvSonSatislar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        this.dgvSonSatislar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        this.dgvSonSatislar.ColumnHeadersDefaultCellStyle = headerStyle;
        this.dgvSonSatislar.ColumnHeadersHeight = 38;
        this.dgvSonSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvSonSatislar.Columns.AddRange(new DataGridViewColumn[] {
            this.colSatisTarihi, this.colSatisUye, this.colSatisPaket, this.colSatisToplam, this.colSatisOdeme });
        this.dgvSonSatislar.DefaultCellStyle = cellStyle;
        this.dgvSonSatislar.AlternatingRowsDefaultCellStyle = altStyle;
        this.dgvSonSatislar.Dock = DockStyle.Fill;
        this.dgvSonSatislar.EnableHeadersVisualStyles = false;
        this.dgvSonSatislar.GridColor = Color.FromArgb(229, 231, 235);
        this.dgvSonSatislar.Location = new Point(14, 44);
        this.dgvSonSatislar.MultiSelect = false;
        this.dgvSonSatislar.Name = "dgvSonSatislar";
        this.dgvSonSatislar.ReadOnly = true;
        this.dgvSonSatislar.RowHeadersVisible = false;
        this.dgvSonSatislar.RowTemplate.Height = 36;
        this.dgvSonSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvSonSatislar.Size = new Size(628, 378);
        this.dgvSonSatislar.TabIndex = 0;

        this.colSatisTarihi.DataPropertyName = "SatisTarihi";
        this.colSatisTarihi.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colSatisTarihi.FillWeight = 105F;
        this.colSatisTarihi.HeaderText = "Tarih";
        this.colSatisTarihi.MinimumWidth = 104;
        this.colSatisTarihi.Name = "colSatisTarihi";
        this.colSatisTarihi.ReadOnly = true;

        this.colSatisUye.DataPropertyName = "UyeAdSoyad";
        this.colSatisUye.FillWeight = 105F;
        this.colSatisUye.HeaderText = "Üye";
        this.colSatisUye.MinimumWidth = 95;
        this.colSatisUye.Name = "colSatisUye";
        this.colSatisUye.ReadOnly = true;

        this.colSatisPaket.DataPropertyName = "PaketAdi";
        this.colSatisPaket.FillWeight = 100F;
        this.colSatisPaket.HeaderText = "Paket";
        this.colSatisPaket.MinimumWidth = 90;
        this.colSatisPaket.Name = "colSatisPaket";
        this.colSatisPaket.ReadOnly = true;

        this.colSatisToplam.DataPropertyName = "ToplamTutar";
        this.colSatisToplam.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2", Padding = new Padding(0, 0, 8, 0) };
        this.colSatisToplam.FillWeight = 82F;
        this.colSatisToplam.HeaderText = "Toplam";
        this.colSatisToplam.MinimumWidth = 80;
        this.colSatisToplam.Name = "colSatisToplam";
        this.colSatisToplam.ReadOnly = true;

        this.colSatisOdeme.DataPropertyName = "OdemeYontemi";
        this.colSatisOdeme.FillWeight = 85F;
        this.colSatisOdeme.HeaderText = "Ödeme";
        this.colSatisOdeme.MinimumWidth = 82;
        this.colSatisOdeme.Name = "colSatisOdeme";
        this.colSatisOdeme.ReadOnly = true;

        this.pnlGiris.BackColor = Color.White;
        this.pnlGiris.Controls.Add(this.dgvSonGirisler);
        this.pnlGiris.Controls.Add(this.lblGirisBaslik);
        this.pnlGiris.Dock = DockStyle.Fill;
        this.pnlGiris.Location = new Point(670, 0);
        this.pnlGiris.Margin = new Padding(0);
        this.pnlGiris.Name = "pnlGiris";
        this.pnlGiris.Padding = new Padding(14, 8, 14, 14);
        this.pnlGiris.Size = new Size(486, 436);
        this.pnlGiris.TabIndex = 1;

        this.lblGirisBaslik.Dock = DockStyle.Top;
        this.lblGirisBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        this.lblGirisBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblGirisBaslik.Location = new Point(14, 8);
        this.lblGirisBaslik.Name = "lblGirisBaslik";
        this.lblGirisBaslik.Size = new Size(458, 36);
        this.lblGirisBaslik.Text = "Son Giriş Hareketleri";
        this.lblGirisBaslik.TextAlign = ContentAlignment.MiddleLeft;

        this.dgvSonGirisler.AllowUserToAddRows = false;
        this.dgvSonGirisler.AllowUserToDeleteRows = false;
        this.dgvSonGirisler.AllowUserToResizeRows = false;
        this.dgvSonGirisler.AutoGenerateColumns = false;
        this.dgvSonGirisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvSonGirisler.BackgroundColor = Color.White;
        this.dgvSonGirisler.BorderStyle = BorderStyle.None;
        this.dgvSonGirisler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        this.dgvSonGirisler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        this.dgvSonGirisler.ColumnHeadersDefaultCellStyle = headerStyle;
        this.dgvSonGirisler.ColumnHeadersHeight = 38;
        this.dgvSonGirisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvSonGirisler.Columns.AddRange(new DataGridViewColumn[] {
            this.colGirisZamani, this.colGirisUye, this.colGirisYontem, this.colGirisCikis, this.colGirisSure });
        this.dgvSonGirisler.DefaultCellStyle = cellStyle;
        this.dgvSonGirisler.AlternatingRowsDefaultCellStyle = altStyle;
        this.dgvSonGirisler.Dock = DockStyle.Fill;
        this.dgvSonGirisler.EnableHeadersVisualStyles = false;
        this.dgvSonGirisler.GridColor = Color.FromArgb(229, 231, 235);
        this.dgvSonGirisler.Location = new Point(14, 44);
        this.dgvSonGirisler.MultiSelect = false;
        this.dgvSonGirisler.Name = "dgvSonGirisler";
        this.dgvSonGirisler.ReadOnly = true;
        this.dgvSonGirisler.RowHeadersVisible = false;
        this.dgvSonGirisler.RowTemplate.Height = 36;
        this.dgvSonGirisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvSonGirisler.Size = new Size(458, 378);
        this.dgvSonGirisler.TabIndex = 0;

        this.colGirisZamani.DataPropertyName = "GirisZamani";
        this.colGirisZamani.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colGirisZamani.FillWeight = 110F;
        this.colGirisZamani.HeaderText = "Giriş";
        this.colGirisZamani.MinimumWidth = 102;
        this.colGirisZamani.Name = "colGirisZamani";
        this.colGirisZamani.ReadOnly = true;

        this.colGirisUye.DataPropertyName = "UyeAdSoyad";
        this.colGirisUye.FillWeight = 105F;
        this.colGirisUye.HeaderText = "Üye";
        this.colGirisUye.MinimumWidth = 92;
        this.colGirisUye.Name = "colGirisUye";
        this.colGirisUye.ReadOnly = true;

        this.colGirisYontem.DataPropertyName = "GirisYontemi";
        this.colGirisYontem.FillWeight = 70F;
        this.colGirisYontem.HeaderText = "Yöntem";
        this.colGirisYontem.MinimumWidth = 66;
        this.colGirisYontem.Name = "colGirisYontem";
        this.colGirisYontem.ReadOnly = true;

        this.colGirisCikis.DataPropertyName = "CikisZamani";
        this.colGirisCikis.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colGirisCikis.FillWeight = 105F;
        this.colGirisCikis.HeaderText = "Çıkış";
        this.colGirisCikis.MinimumWidth = 100;
        this.colGirisCikis.Name = "colGirisCikis";
        this.colGirisCikis.ReadOnly = true;

        this.colGirisSure.DataPropertyName = "KalisDakika";
        this.colGirisSure.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(0, 0, 8, 0) };
        this.colGirisSure.FillWeight = 55F;
        this.colGirisSure.HeaderText = "Süre";
        this.colGirisSure.MinimumWidth = 54;
        this.colGirisSure.Name = "colGirisSure";
        this.colGirisSure.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "OverviewControl";
        this.Size = new Size(1200, 780);

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlGovde.ResumeLayout(false);
        this.pnlAlt.ResumeLayout(false);
        this.tlpAltlik.ResumeLayout(false);
        this.pnlSatis.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvSonSatislar)).EndInit();
        this.pnlGiris.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvSonGirisler)).EndInit();
        this.ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblBaslik;
    private Label lblAltBaslik;
    private Label lblGuncelleme;
    private Button btnYenile;
    private Panel pnlHeaderCizgi;
    private Panel pnlGovde;
    private TableLayoutPanel tlpKartlar;
    private Panel pnlAlt;
    private TableLayoutPanel tlpAltlik;
    private Panel pnlSatis;
    private Label lblSatisBaslik;
    private DataGridView dgvSonSatislar;
    private DataGridViewTextBoxColumn colSatisTarihi;
    private DataGridViewTextBoxColumn colSatisUye;
    private DataGridViewTextBoxColumn colSatisPaket;
    private DataGridViewTextBoxColumn colSatisToplam;
    private DataGridViewTextBoxColumn colSatisOdeme;
    private Panel pnlGiris;
    private Label lblGirisBaslik;
    private DataGridView dgvSonGirisler;
    private DataGridViewTextBoxColumn colGirisZamani;
    private DataGridViewTextBoxColumn colGirisUye;
    private DataGridViewTextBoxColumn colGirisYontem;
    private DataGridViewTextBoxColumn colGirisCikis;
    private DataGridViewTextBoxColumn colGirisSure;
}
