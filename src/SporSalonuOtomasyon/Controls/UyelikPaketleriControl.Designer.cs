#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class UyelikPaketleriControl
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
        this.lblPaketAdi = new Label();
        this.txtPaketAdi = new TextBox();
        this.lblSureAy = new Label();
        this.numSureAy = new NumericUpDown();
        this.lblFiyat = new Label();
        this.numFiyat = new NumericUpDown();
        this.lblAciklama = new Label();
        this.txtAciklama = new TextBox();
        this.lblAktif = new Label();
        this.chkAktif = new CheckBox();
        this.pnlGrid = new Panel();
        this.dgv = new DataGridView();
        this.colPaketID = new DataGridViewTextBoxColumn();
        this.colPaketAdi = new DataGridViewTextBoxColumn();
        this.colAciklama = new DataGridViewTextBoxColumn();
        this.colSureAy = new DataGridViewTextBoxColumn();
        this.colFiyat = new DataGridViewTextBoxColumn();
        this.colAktif = new DataGridViewTextBoxColumn();
        this.colOlusturmaTarihi = new DataGridViewTextBoxColumn();

        this.pnlHeader.SuspendLayout();
        this.pnlGovde.SuspendLayout();
        this.tlpIcerik.SuspendLayout();
        this.pnlForm.SuspendLayout();
        this.tlpForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numSureAy)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numFiyat)).BeginInit();
        this.pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
        this.SuspendLayout();

        /* ---------- Üst başlık ve araç çubuğu ---------- */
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
        this.lblBaslik.Text = "Üyelik Paketleri";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 52);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Paket tanımlarını yönetin; fiyat ve süre bilgileri sp_UyelikPaketleri_* prosedürleri ile kaydedilir.";

        this.txtArama.BorderStyle = BorderStyle.FixedSingle;
        this.txtArama.Font = new Font("Segoe UI", 10F);
        this.txtArama.Location = new Point(28, 88);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Paket adı veya açıklamada ara...";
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

        /* ---------- Gövde ---------- */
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
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        this.tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        this.tlpForm.Dock = DockStyle.Top;
        this.tlpForm.Location = new Point(0, 0);
        this.tlpForm.Name = "tlpForm";
        this.tlpForm.Padding = new Padding(18, 16, 18, 18);
        this.tlpForm.RowCount = 6;
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.Size = new Size(406, 340);
        this.tlpForm.TabIndex = 0;

        this.lblFormBaslik.BackColor = Color.FromArgb(236, 253, 245);
        this.lblFormBaslik.Dock = DockStyle.Fill;
        this.lblFormBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblFormBaslik.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblFormBaslik.Margin = new Padding(0, 0, 0, 12);
        this.lblFormBaslik.Name = "lblFormBaslik";
        this.lblFormBaslik.Padding = new Padding(10, 0, 0, 0);
        this.lblFormBaslik.Text = "Yeni Paket";
        this.lblFormBaslik.TextAlign = ContentAlignment.MiddleLeft;
        this.tlpForm.Controls.Add(this.lblFormBaslik, 0, 0);
        this.tlpForm.SetColumnSpan(this.lblFormBaslik, 2);

        this.lblPaketAdi.AutoSize = true;
        this.lblPaketAdi.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblPaketAdi.Margin = new Padding(0, 7, 6, 0);
        this.lblPaketAdi.Name = "lblPaketAdi";
        this.lblPaketAdi.Text = "Paket Adı *";
        this.tlpForm.Controls.Add(this.lblPaketAdi, 0, 1);

        this.txtPaketAdi.BorderStyle = BorderStyle.FixedSingle;
        this.txtPaketAdi.Dock = DockStyle.Fill;
        this.txtPaketAdi.Font = new Font("Segoe UI", 10F);
        this.txtPaketAdi.Margin = new Padding(0, 3, 0, 9);
        this.txtPaketAdi.MaxLength = 80;
        this.txtPaketAdi.Name = "txtPaketAdi";
        this.tlpForm.Controls.Add(this.txtPaketAdi, 1, 1);

        this.lblSureAy.AutoSize = true;
        this.lblSureAy.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblSureAy.Margin = new Padding(0, 7, 6, 0);
        this.lblSureAy.Name = "lblSureAy";
        this.lblSureAy.Text = "Süre (Ay) *";
        this.tlpForm.Controls.Add(this.lblSureAy, 0, 2);

        this.numSureAy.Dock = DockStyle.Fill;
        this.numSureAy.Font = new Font("Segoe UI", 10F);
        this.numSureAy.Location = new Point(136, 95);
        this.numSureAy.Margin = new Padding(0, 3, 0, 9);
        this.numSureAy.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
        this.numSureAy.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numSureAy.Name = "numSureAy";
        this.numSureAy.Size = new Size(252, 30);
        this.numSureAy.TabIndex = 2;
        this.numSureAy.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.tlpForm.Controls.Add(this.numSureAy, 1, 2);

        this.lblFiyat.AutoSize = true;
        this.lblFiyat.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblFiyat.Margin = new Padding(0, 7, 6, 0);
        this.lblFiyat.Name = "lblFiyat";
        this.lblFiyat.Text = "Fiyat (₺) *";
        this.tlpForm.Controls.Add(this.lblFiyat, 0, 3);

        this.numFiyat.DecimalPlaces = 2;
        this.numFiyat.Dock = DockStyle.Fill;
        this.numFiyat.Font = new Font("Segoe UI", 10F);
        this.numFiyat.Increment = new decimal(new int[] { 50, 0, 0, 0 });
        this.numFiyat.Location = new Point(136, 134);
        this.numFiyat.Margin = new Padding(0, 3, 0, 9);
        this.numFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numFiyat.Name = "numFiyat";
        this.numFiyat.Size = new Size(252, 30);
        this.numFiyat.TabIndex = 3;
        this.numFiyat.ThousandsSeparator = true;
        this.tlpForm.Controls.Add(this.numFiyat, 1, 3);

        this.lblAciklama.AutoSize = true;
        this.lblAciklama.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAciklama.Margin = new Padding(0, 7, 6, 0);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Açıklama";
        this.tlpForm.Controls.Add(this.lblAciklama, 0, 4);

        this.txtAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtAciklama.BorderStyle = BorderStyle.FixedSingle;
        this.txtAciklama.Font = new Font("Segoe UI", 10F);
        this.txtAciklama.Location = new Point(136, 173);
        this.txtAciklama.MaxLength = 300;
        this.txtAciklama.Multiline = true;
        this.txtAciklama.Name = "txtAciklama";
        this.txtAciklama.ScrollBars = ScrollBars.Vertical;
        this.txtAciklama.Size = new Size(252, 64);
        this.txtAciklama.TabIndex = 4;
        this.tlpForm.Controls.Add(this.txtAciklama, 1, 4);

        this.lblAktif.AutoSize = true;
        this.lblAktif.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblAktif.Margin = new Padding(0, 8, 6, 0);
        this.lblAktif.Name = "lblAktif";
        this.lblAktif.Text = "Durum";
        this.tlpForm.Controls.Add(this.lblAktif, 0, 5);

        this.chkAktif.AutoSize = true;
        this.chkAktif.Checked = true;
        this.chkAktif.CheckState = CheckState.Checked;
        this.chkAktif.Font = new Font("Segoe UI", 10F);
        this.chkAktif.Margin = new Padding(0, 8, 0, 8);
        this.chkAktif.Name = "chkAktif";
        this.chkAktif.Text = "Aktif (yeni üyelere ve satışa açık)";
        this.tlpForm.Controls.Add(this.chkAktif, 1, 5);

        /* ---------- Grid ---------- */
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
            this.colPaketID, this.colPaketAdi, this.colAciklama, this.colSureAy, this.colFiyat, this.colAktif, this.colOlusturmaTarihi });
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

        this.colPaketID.DataPropertyName = "PaketID";
        this.colPaketID.FillWeight = 40F;
        this.colPaketID.HeaderText = "ID";
        this.colPaketID.MinimumWidth = 45;
        this.colPaketID.Name = "colPaketID";
        this.colPaketID.ReadOnly = true;

        this.colPaketAdi.DataPropertyName = "PaketAdi";
        this.colPaketAdi.FillWeight = 130F;
        this.colPaketAdi.HeaderText = "Paket Adı";
        this.colPaketAdi.MinimumWidth = 110;
        this.colPaketAdi.Name = "colPaketAdi";
        this.colPaketAdi.ReadOnly = true;

        this.colAciklama.DataPropertyName = "Aciklama";
        this.colAciklama.FillWeight = 180F;
        this.colAciklama.HeaderText = "Açıklama";
        this.colAciklama.MinimumWidth = 110;
        this.colAciklama.Name = "colAciklama";
        this.colAciklama.ReadOnly = true;

        this.colSureAy.DataPropertyName = "SureAy";
        this.colSureAy.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(0, 0, 8, 0) };
        this.colSureAy.FillWeight = 60F;
        this.colSureAy.HeaderText = "Süre (Ay)";
        this.colSureAy.MinimumWidth = 70;
        this.colSureAy.Name = "colSureAy";
        this.colSureAy.ReadOnly = true;

        this.colFiyat.DataPropertyName = "Fiyat";
        this.colFiyat.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2", Padding = new Padding(0, 0, 8, 0) };
        this.colFiyat.FillWeight = 85F;
        this.colFiyat.HeaderText = "Fiyat (₺)";
        this.colFiyat.MinimumWidth = 85;
        this.colFiyat.Name = "colFiyat";
        this.colFiyat.ReadOnly = true;

        this.colAktif.DataPropertyName = "Aktif";
        this.colAktif.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        this.colAktif.FillWeight = 60F;
        this.colAktif.HeaderText = "Aktif";
        this.colAktif.MinimumWidth = 60;
        this.colAktif.Name = "colAktif";
        this.colAktif.ReadOnly = true;

        this.colOlusturmaTarihi.DataPropertyName = "OlusturmaTarihi";
        this.colOlusturmaTarihi.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colOlusturmaTarihi.FillWeight = 110F;
        this.colOlusturmaTarihi.HeaderText = "Oluşturma";
        this.colOlusturmaTarihi.MinimumWidth = 105;
        this.colOlusturmaTarihi.Name = "colOlusturmaTarihi";
        this.colOlusturmaTarihi.ReadOnly = true;

        /* ---------- UserControl ---------- */
        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "UyelikPaketleriControl";
        this.Size = new Size(1200, 780);

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlGovde.ResumeLayout(false);
        this.tlpIcerik.ResumeLayout(false);
        this.pnlForm.ResumeLayout(false);
        this.pnlForm.PerformLayout();
        this.tlpForm.ResumeLayout(false);
        this.tlpForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numSureAy)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numFiyat)).EndInit();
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
    private Label lblPaketAdi;
    private TextBox txtPaketAdi;
    private Label lblSureAy;
    private NumericUpDown numSureAy;
    private Label lblFiyat;
    private NumericUpDown numFiyat;
    private Label lblAciklama;
    private TextBox txtAciklama;
    private Label lblAktif;
    private CheckBox chkAktif;
    private Panel pnlGrid;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colPaketID;
    private DataGridViewTextBoxColumn colPaketAdi;
    private DataGridViewTextBoxColumn colAciklama;
    private DataGridViewTextBoxColumn colSureAy;
    private DataGridViewTextBoxColumn colFiyat;
    private DataGridViewTextBoxColumn colAktif;
    private DataGridViewTextBoxColumn colOlusturmaTarihi;
}
