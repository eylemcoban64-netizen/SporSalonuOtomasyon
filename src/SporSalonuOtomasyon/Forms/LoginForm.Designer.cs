#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Forms;

partial class LoginForm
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
        this.pnlUst = new Panel();
        this.pnlUstVurgu = new Panel();
        this.lblMarka = new Label();
        this.lblUstAlt = new Label();
        this.lblUstEtiket = new Label();
        this.pnlGovde = new Panel();
        this.lblAciklama = new Label();
        this.pnlBilgi = new Panel();
        this.lblSunucuEtiket = new Label();
        this.lblSunucu = new Label();
        this.lblVeritabaniEtiket = new Label();
        this.lblVeritabani = new Label();
        this.lblKimlikEtiket = new Label();
        this.lblKimlik = new Label();
        this.lblBaglantiBaslik = new Label();
        this.txtBaglanti = new TextBox();
        this.pnlDurum = new Panel();
        this.lblDurum = new Label();
        this.btnBaglan = new Button();
        this.btnCikis = new Button();
        this.lblAltNot = new Label();

        this.pnlUst.SuspendLayout();
        this.pnlGovde.SuspendLayout();
        this.pnlBilgi.SuspendLayout();
        this.pnlDurum.SuspendLayout();
        this.SuspendLayout();

        this.pnlUst.BackColor = Color.FromArgb(17, 24, 39);
        this.pnlUst.Controls.Add(this.lblMarka);
        this.pnlUst.Controls.Add(this.lblUstAlt);
        this.pnlUst.Controls.Add(this.lblUstEtiket);
        this.pnlUst.Controls.Add(this.pnlUstVurgu);
        this.pnlUst.Dock = DockStyle.Top;
        this.pnlUst.Location = new Point(0, 0);
        this.pnlUst.Name = "pnlUst";
        this.pnlUst.Size = new Size(656, 128);
        this.pnlUst.TabIndex = 0;

        this.pnlUstVurgu.BackColor = Color.FromArgb(5, 150, 105);
        this.pnlUstVurgu.Dock = DockStyle.Left;
        this.pnlUstVurgu.Location = new Point(0, 0);
        this.pnlUstVurgu.Name = "pnlUstVurgu";
        this.pnlUstVurgu.Size = new Size(6, 128);

        this.lblMarka.AutoSize = true;
        this.lblMarka.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        this.lblMarka.ForeColor = Color.White;
        this.lblMarka.Location = new Point(32, 24);
        this.lblMarka.Name = "lblMarka";
        this.lblMarka.Text = "SPOR SALONU OTOMASYONU";

        this.lblUstAlt.AutoSize = true;
        this.lblUstAlt.Font = new Font("Segoe UI", 9.75F);
        this.lblUstAlt.ForeColor = Color.FromArgb(156, 163, 175);
        this.lblUstAlt.Location = new Point(35, 68);
        this.lblUstAlt.Name = "lblUstAlt";
        this.lblUstAlt.Text = "MSSQL  •  Stored Procedure  •  Windows Forms";

        this.lblUstEtiket.AutoSize = true;
        this.lblUstEtiket.BackColor = Color.FromArgb(31, 41, 55);
        this.lblUstEtiket.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        this.lblUstEtiket.ForeColor = Color.FromArgb(110, 231, 183);
        this.lblUstEtiket.Location = new Point(35, 96);
        this.lblUstEtiket.Name = "lblUstEtiket";
        this.lblUstEtiket.Padding = new Padding(10, 3, 10, 3);
        this.lblUstEtiket.Text = "App.config  →  connectionStrings / SporSalonuConnectionString";

        this.pnlGovde.BackColor = Color.FromArgb(249, 250, 251);
        this.pnlGovde.Controls.Add(this.lblAciklama);
        this.pnlGovde.Controls.Add(this.pnlBilgi);
        this.pnlGovde.Controls.Add(this.lblBaglantiBaslik);
        this.pnlGovde.Controls.Add(this.txtBaglanti);
        this.pnlGovde.Controls.Add(this.pnlDurum);
        this.pnlGovde.Controls.Add(this.btnBaglan);
        this.pnlGovde.Controls.Add(this.btnCikis);
        this.pnlGovde.Controls.Add(this.lblAltNot);
        this.pnlGovde.Dock = DockStyle.Fill;
        this.pnlGovde.Location = new Point(0, 128);
        this.pnlGovde.Name = "pnlGovde";
        this.pnlGovde.Size = new Size(656, 452);
        this.pnlGovde.TabIndex = 1;

        this.lblAciklama.Font = new Font("Segoe UI", 9.25F);
        this.lblAciklama.ForeColor = Color.FromArgb(75, 85, 99);
        this.lblAciklama.Location = new Point(28, 16);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Size = new Size(604, 44);
        this.lblAciklama.TabIndex = 0;
        this.lblAciklama.Text = "Uygulama tüm SQL işlemlerini App.config'teki bağlantı dizesiyle; SqlConnection / SqlCommand ve stored procedure'ler üzerinden yürütür.";

        this.pnlBilgi.BackColor = Color.White;
        this.pnlBilgi.Controls.Add(this.lblSunucuEtiket);
        this.pnlBilgi.Controls.Add(this.lblSunucu);
        this.pnlBilgi.Controls.Add(this.lblVeritabaniEtiket);
        this.pnlBilgi.Controls.Add(this.lblVeritabani);
        this.pnlBilgi.Controls.Add(this.lblKimlikEtiket);
        this.pnlBilgi.Controls.Add(this.lblKimlik);
        this.pnlBilgi.Location = new Point(28, 70);
        this.pnlBilgi.Name = "pnlBilgi";
        this.pnlBilgi.Size = new Size(604, 100);
        this.pnlBilgi.TabIndex = 1;

        this.lblSunucuEtiket.AutoSize = true;
        this.lblSunucuEtiket.Font = new Font("Segoe UI", 9.25F);
        this.lblSunucuEtiket.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblSunucuEtiket.Location = new Point(16, 14);
        this.lblSunucuEtiket.Name = "lblSunucuEtiket";
        this.lblSunucuEtiket.Text = "Sunucu";

        this.lblSunucu.AutoEllipsis = true;
        this.lblSunucu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lblSunucu.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblSunucu.Location = new Point(150, 12);
        this.lblSunucu.Name = "lblSunucu";
        this.lblSunucu.Size = new Size(436, 22);
        this.lblSunucu.Text = "—";

        this.lblVeritabaniEtiket.AutoSize = true;
        this.lblVeritabaniEtiket.Font = new Font("Segoe UI", 9.25F);
        this.lblVeritabaniEtiket.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblVeritabaniEtiket.Location = new Point(16, 41);
        this.lblVeritabaniEtiket.Name = "lblVeritabaniEtiket";
        this.lblVeritabaniEtiket.Text = "Veritabanı";

        this.lblVeritabani.AutoEllipsis = true;
        this.lblVeritabani.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lblVeritabani.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblVeritabani.Location = new Point(150, 39);
        this.lblVeritabani.Name = "lblVeritabani";
        this.lblVeritabani.Size = new Size(436, 22);
        this.lblVeritabani.Text = "—";

        this.lblKimlikEtiket.AutoSize = true;
        this.lblKimlikEtiket.Font = new Font("Segoe UI", 9.25F);
        this.lblKimlikEtiket.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblKimlikEtiket.Location = new Point(16, 68);
        this.lblKimlikEtiket.Name = "lblKimlikEtiket";
        this.lblKimlikEtiket.Text = "Kimlik Doğrulama";

        this.lblKimlik.AutoEllipsis = true;
        this.lblKimlik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lblKimlik.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblKimlik.Location = new Point(150, 66);
        this.lblKimlik.Name = "lblKimlik";
        this.lblKimlik.Size = new Size(436, 22);
        this.lblKimlik.Text = "—";

        this.lblBaglantiBaslik.AutoSize = true;
        this.lblBaglantiBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblBaglantiBaslik.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblBaglantiBaslik.Location = new Point(28, 184);
        this.lblBaglantiBaslik.Name = "lblBaglantiBaslik";
        this.lblBaglantiBaslik.Text = "Bağlantı Dizesi (salt okunur)";

        this.txtBaglanti.BackColor = Color.FromArgb(243, 244, 246);
        this.txtBaglanti.BorderStyle = BorderStyle.FixedSingle;
        this.txtBaglanti.Font = new Font("Consolas", 9F);
        this.txtBaglanti.ForeColor = Color.FromArgb(55, 65, 81);
        this.txtBaglanti.Location = new Point(28, 208);
        this.txtBaglanti.Multiline = true;
        this.txtBaglanti.Name = "txtBaglanti";
        this.txtBaglanti.ReadOnly = true;
        this.txtBaglanti.ScrollBars = ScrollBars.Vertical;
        this.txtBaglanti.Size = new Size(604, 74);
        this.txtBaglanti.TabIndex = 2;
        this.txtBaglanti.TabStop = false;

        this.pnlDurum.BackColor = Color.FromArgb(243, 244, 246);
        this.pnlDurum.Controls.Add(this.lblDurum);
        this.pnlDurum.Location = new Point(28, 296);
        this.pnlDurum.Name = "pnlDurum";
        this.pnlDurum.Size = new Size(604, 86);
        this.pnlDurum.TabIndex = 3;

        this.lblDurum.Font = new Font("Segoe UI", 9.25F);
        this.lblDurum.ForeColor = Color.FromArgb(55, 65, 81);
        this.lblDurum.Location = new Point(14, 10);
        this.lblDurum.Name = "lblDurum";
        this.lblDurum.Size = new Size(576, 66);
        this.lblDurum.Text = "Bağlantı henüz denenmedi. Devam etmek için 'Bağlan ve Devam Et' düğmesine tıklayın.";

        this.btnBaglan.BackColor = Color.FromArgb(5, 150, 105);
        this.btnBaglan.Cursor = Cursors.Hand;
        this.btnBaglan.FlatAppearance.BorderSize = 0;
        this.btnBaglan.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
        this.btnBaglan.FlatStyle = FlatStyle.Flat;
        this.btnBaglan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnBaglan.ForeColor = Color.White;
        this.btnBaglan.Location = new Point(440, 398);
        this.btnBaglan.Name = "btnBaglan";
        this.btnBaglan.Size = new Size(192, 42);
        this.btnBaglan.TabIndex = 4;
        this.btnBaglan.Text = "Bağlan ve Devam Et";
        this.btnBaglan.UseVisualStyleBackColor = false;

        this.btnCikis.BackColor = Color.White;
        this.btnCikis.Cursor = Cursors.Hand;
        this.btnCikis.DialogResult = DialogResult.Cancel;
        this.btnCikis.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        this.btnCikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
        this.btnCikis.FlatStyle = FlatStyle.Flat;
        this.btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnCikis.ForeColor = Color.FromArgb(55, 65, 81);
        this.btnCikis.Location = new Point(326, 398);
        this.btnCikis.Name = "btnCikis";
        this.btnCikis.Size = new Size(104, 42);
        this.btnCikis.TabIndex = 5;
        this.btnCikis.Text = "Çıkış";
        this.btnCikis.UseVisualStyleBackColor = false;

        this.lblAltNot.AutoSize = true;
        this.lblAltNot.Font = new Font("Segoe UI", 8.5F);
        this.lblAltNot.ForeColor = Color.FromArgb(107, 114, 128);
        this.lblAltNot.Location = new Point(28, 410);
        this.lblAltNot.Name = "lblAltNot";
        this.lblAltNot.Text = "Bağlantı başarılı olmadan ana ekran açılmaz.";

        this.AcceptButton = this.btnBaglan;
        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(249, 250, 251);
        this.CancelButton = this.btnCikis;
        this.ClientSize = new Size(656, 580);
        this.Controls.Add(this.pnlGovde);
        this.Controls.Add(this.pnlUst);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "LoginForm";
        this.ShowInTaskbar = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Spor Salonu Otomasyonu — Veritabanı Bağlantısı";

        this.pnlUst.ResumeLayout(false);
        this.pnlUst.PerformLayout();
        this.pnlGovde.ResumeLayout(false);
        this.pnlGovde.PerformLayout();
        this.pnlBilgi.ResumeLayout(false);
        this.pnlBilgi.PerformLayout();
        this.pnlDurum.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private Panel pnlUst;
    private Panel pnlUstVurgu;
    private Label lblMarka;
    private Label lblUstAlt;
    private Label lblUstEtiket;
    private Panel pnlGovde;
    private Label lblAciklama;
    private Panel pnlBilgi;
    private Label lblSunucuEtiket;
    private Label lblSunucu;
    private Label lblVeritabaniEtiket;
    private Label lblVeritabani;
    private Label lblKimlikEtiket;
    private Label lblKimlik;
    private Label lblBaglantiBaslik;
    private TextBox txtBaglanti;
    private Panel pnlDurum;
    private Label lblDurum;
    private Button btnBaglan;
    private Button btnCikis;
    private Label lblAltNot;
}
