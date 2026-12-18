#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

partial class GirisLoglariControl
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
        this.lblGirisZamani = new Label();
        this.dtpGirisZamani = new DateTimePicker();
        this.lblCikisZamani = new Label();
        this.dtpCikisZamani = new DateTimePicker();
        this.lblYontem = new Label();
        this.cboGirisYontemi = new ComboBox();
        this.lblNotlar = new Label();
        this.txtNotlar = new TextBox();
        this.lblNot = new Label();
        this.pnlGrid = new Panel();
        this.dgv = new DataGridView();
        this.colGirisID = new DataGridViewTextBoxColumn();
        this.colUyeAdSoyad = new DataGridViewTextBoxColumn();
        this.colUyeTcKimlikNo = new DataGridViewTextBoxColumn();
        this.colGirisZamani = new DataGridViewTextBoxColumn();
        this.colCikisZamani = new DataGridViewTextBoxColumn();
        this.colGirisYontemi = new DataGridViewTextBoxColumn();
        this.colKalisDakika = new DataGridViewTextBoxColumn();
        this.colNotlar = new DataGridViewTextBoxColumn();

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
        this.lblBaslik.Text = "Giriş Logları";

        this.lblAltBaslik.AutoSize = true;
        this.lblAltBaslik.Font = new Font("Segoe UI", 9.25F);
        this.lblAltBaslik.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltBaslik.Location = new Point(29, 52);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Text = "Salon giriş-çıkış kayıtları; pasif üye, tarih aralığı ve ikinci açık giriş engelleri trigger'larla denetlenir.";

        this.txtArama.BorderStyle = BorderStyle.FixedSingle;
        this.txtArama.Font = new Font("Segoe UI", 10F);
        this.txtArama.Location = new Point(28, 88);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Üye, T.C., giriş yöntemi veya not ara...";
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
        this.tlpForm.RowCount = 7;
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
        this.tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        this.tlpForm.Size = new Size(406, 430);
        this.tlpForm.TabIndex = 0;

        this.lblFormBaslik.BackColor = Color.FromArgb(236, 253, 245);
        this.lblFormBaslik.Dock = DockStyle.Fill;
        this.lblFormBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblFormBaslik.ForeColor = Color.FromArgb(6, 95, 70);
        this.lblFormBaslik.Margin = new Padding(0, 0, 0, 12);
        this.lblFormBaslik.Name = "lblFormBaslik";
        this.lblFormBaslik.Padding = new Padding(10, 0, 0, 0);
        this.lblFormBaslik.Text = "Yeni Giriş Kaydı";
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
        this.cboUye.Margin = new Padding(0, 3, 0, 8);
        this.cboUye.Name = "cboUye";
        this.tlpForm.Controls.Add(this.cboUye, 1, 1);

        this.lblGirisZamani.AutoSize = true;
        this.lblGirisZamani.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblGirisZamani.Margin = new Padding(0, 7, 6, 0);
        this.lblGirisZamani.Name = "lblGirisZamani";
        this.lblGirisZamani.Text = "Giriş Zamanı *";
        this.tlpForm.Controls.Add(this.lblGirisZamani, 0, 2);

        this.dtpGirisZamani.CustomFormat = "dd.MM.yyyy HH:mm";
        this.dtpGirisZamani.Dock = DockStyle.Fill;
        this.dtpGirisZamani.Font = new Font("Segoe UI", 10F);
        this.dtpGirisZamani.Format = DateTimePickerFormat.Custom;
        this.dtpGirisZamani.Margin = new Padding(0, 3, 0, 8);
        this.dtpGirisZamani.Name = "dtpGirisZamani";
        this.tlpForm.Controls.Add(this.dtpGirisZamani, 1, 2);

        this.lblCikisZamani.AutoSize = true;
        this.lblCikisZamani.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblCikisZamani.Margin = new Padding(0, 7, 6, 0);
        this.lblCikisZamani.Name = "lblCikisZamani";
        this.lblCikisZamani.Text = "Çıkış Zamanı";
        this.tlpForm.Controls.Add(this.lblCikisZamani, 0, 3);

        this.dtpCikisZamani.CustomFormat = "dd.MM.yyyy HH:mm";
        this.dtpCikisZamani.Dock = DockStyle.Fill;
        this.dtpCikisZamani.Font = new Font("Segoe UI", 10F);
        this.dtpCikisZamani.Format = DateTimePickerFormat.Custom;
        this.dtpCikisZamani.Margin = new Padding(0, 3, 0, 8);
        this.dtpCikisZamani.Name = "dtpCikisZamani";
        this.dtpCikisZamani.ShowCheckBox = true;
        this.tlpForm.Controls.Add(this.dtpCikisZamani, 1, 3);

        this.lblYontem.AutoSize = true;
        this.lblYontem.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblYontem.Margin = new Padding(0, 7, 6, 0);
        this.lblYontem.Name = "lblYontem";
        this.lblYontem.Text = "Giriş Yöntemi *";
        this.tlpForm.Controls.Add(this.lblYontem, 0, 4);

        this.cboGirisYontemi.Dock = DockStyle.Fill;
        this.cboGirisYontemi.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboGirisYontemi.Font = new Font("Segoe UI", 10F);
        this.cboGirisYontemi.Items.AddRange(new object[] { "QR Kod", "Kart", "Manuel" });
        this.cboGirisYontemi.Margin = new Padding(0, 3, 0, 8);
        this.cboGirisYontemi.Name = "cboGirisYontemi";
        this.tlpForm.Controls.Add(this.cboGirisYontemi, 1, 4);

        this.lblNotlar.AutoSize = true;
        this.lblNotlar.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblNotlar.Margin = new Padding(0, 7, 6, 0);
        this.lblNotlar.Name = "lblNotlar";
        this.lblNotlar.Text = "Notlar";
        this.tlpForm.Controls.Add(this.lblNotlar, 0, 5);

        this.txtNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtNotlar.BorderStyle = BorderStyle.FixedSingle;
        this.txtNotlar.Font = new Font("Segoe UI", 10F);
        this.txtNotlar.Location = new Point(140, 219);
        this.txtNotlar.MaxLength = 250;
        this.txtNotlar.Multiline = true;
        this.txtNotlar.Name = "txtNotlar";
        this.txtNotlar.ScrollBars = ScrollBars.Vertical;
        this.txtNotlar.Size = new Size(248, 60);
        this.txtNotlar.TabIndex = 5;
        this.tlpForm.Controls.Add(this.txtNotlar, 1, 5);

        this.lblNot.AutoSize = false;
        this.lblNot.Dock = DockStyle.Fill;
        this.lblNot.Font = new Font("Segoe UI", 8.25F);
        this.lblNot.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblNot.Margin = new Padding(0, 10, 0, 0);
        this.lblNot.Name = "lblNot";
        this.lblNot.Text = "Çıkış zamanı işaretlenmeyen kayıt açık giriş olarak kalır. Aynı üyenin çıkışı yapılmamış ikinci bir girişi trigger tarafından engellenir; giriş zamanı üyenin üyelik tarih aralığında olmalıdır.";
        this.tlpForm.Controls.Add(this.lblNot, 0, 6);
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
            this.colGirisID, this.colUyeAdSoyad, this.colUyeTcKimlikNo, this.colGirisZamani,
            this.colCikisZamani, this.colGirisYontemi, this.colKalisDakika, this.colNotlar });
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

        this.colGirisID.DataPropertyName = "GirisID";
        this.colGirisID.FillWeight = 38F;
        this.colGirisID.HeaderText = "ID";
        this.colGirisID.MinimumWidth = 38;
        this.colGirisID.Name = "colGirisID";
        this.colGirisID.ReadOnly = true;

        this.colUyeAdSoyad.DataPropertyName = "UyeAdSoyad";
        this.colUyeAdSoyad.FillWeight = 105F;
        this.colUyeAdSoyad.HeaderText = "Üye";
        this.colUyeAdSoyad.MinimumWidth = 100;
        this.colUyeAdSoyad.Name = "colUyeAdSoyad";
        this.colUyeAdSoyad.ReadOnly = true;

        this.colUyeTcKimlikNo.DataPropertyName = "UyeTcKimlikNo";
        this.colUyeTcKimlikNo.FillWeight = 88F;
        this.colUyeTcKimlikNo.HeaderText = "T.C. Kimlik No";
        this.colUyeTcKimlikNo.MinimumWidth = 88;
        this.colUyeTcKimlikNo.Name = "colUyeTcKimlikNo";
        this.colUyeTcKimlikNo.ReadOnly = true;

        this.colGirisZamani.DataPropertyName = "GirisZamani";
        this.colGirisZamani.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colGirisZamani.FillWeight = 102F;
        this.colGirisZamani.HeaderText = "Giriş";
        this.colGirisZamani.MinimumWidth = 100;
        this.colGirisZamani.Name = "colGirisZamani";
        this.colGirisZamani.ReadOnly = true;

        this.colCikisZamani.DataPropertyName = "CikisZamani";
        this.colCikisZamani.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" };
        this.colCikisZamani.FillWeight = 102F;
        this.colCikisZamani.HeaderText = "Çıkış";
        this.colCikisZamani.MinimumWidth = 100;
        this.colCikisZamani.Name = "colCikisZamani";
        this.colCikisZamani.ReadOnly = true;

        this.colGirisYontemi.DataPropertyName = "GirisYontemi";
        this.colGirisYontemi.FillWeight = 72F;
        this.colGirisYontemi.HeaderText = "Yöntem";
        this.colGirisYontemi.MinimumWidth = 70;
        this.colGirisYontemi.Name = "colGirisYontemi";
        this.colGirisYontemi.ReadOnly = true;

        this.colKalisDakika.DataPropertyName = "KalisDakika";
        this.colKalisDakika.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(0, 0, 8, 0) };
        this.colKalisDakika.FillWeight = 62F;
        this.colKalisDakika.HeaderText = "Süre";
        this.colKalisDakika.MinimumWidth = 60;
        this.colKalisDakika.Name = "colKalisDakika";
        this.colKalisDakika.ReadOnly = true;

        this.colNotlar.DataPropertyName = "Notlar";
        this.colNotlar.FillWeight = 110F;
        this.colNotlar.HeaderText = "Notlar";
        this.colNotlar.MinimumWidth = 100;
        this.colNotlar.Name = "colNotlar";
        this.colNotlar.ReadOnly = true;

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlHeader);
        this.Name = "GirisLoglariControl";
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
    private Label lblUye;
    private ComboBox cboUye;
    private Label lblGirisZamani;
    private DateTimePicker dtpGirisZamani;
    private Label lblCikisZamani;
    private DateTimePicker dtpCikisZamani;
    private Label lblYontem;
    private ComboBox cboGirisYontemi;
    private Label lblNotlar;
    private TextBox txtNotlar;
    private Label lblNot;
    private Panel pnlGrid;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colGirisID;
    private DataGridViewTextBoxColumn colUyeAdSoyad;
    private DataGridViewTextBoxColumn colUyeTcKimlikNo;
    private DataGridViewTextBoxColumn colGirisZamani;
    private DataGridViewTextBoxColumn colCikisZamani;
    private DataGridViewTextBoxColumn colGirisYontemi;
    private DataGridViewTextBoxColumn colKalisDakika;
    private DataGridViewTextBoxColumn colNotlar;
}
