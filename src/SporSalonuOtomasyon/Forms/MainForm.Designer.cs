#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Forms;

partial class MainForm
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
        this.pnlMenu = new Panel();
        this.pnlMenuBosluk = new Panel();
        this.pnlKullanici = new Panel();
        this.pnlKullaniciCizgi = new Panel();
        this.lblKullaniciEtiket = new Label();
        this.lblKullanici = new Label();
        this.lblOturum = new Label();
        this.btnArsiv = new Button();
        this.btnGirisler = new Button();
        this.btnSatislar = new Button();
        this.btnUyeler = new Button();
        this.btnEgitmenler = new Button();
        this.btnPaketler = new Button();
        this.btnGenelBakis = new Button();
        this.pnlMarka = new Panel();
        this.lblLogo = new Label();
        this.lblLogoAlt = new Label();
        this.pnlMarkaCizgi = new Panel();
        this.pnlSag = new Panel();
        this.pnlIcerik = new Panel();
        this.pnlUstBar = new Panel();
        this.lblUstBaslik = new Label();
        this.lblTarih = new Label();
        this.pnlRozet = new Panel();
        this.lblRozet = new Label();
        this.pnlUstCizgi = new Panel();

        this.pnlMenu.SuspendLayout();
        this.pnlKullanici.SuspendLayout();
        this.pnlMarka.SuspendLayout();
        this.pnlSag.SuspendLayout();
        this.pnlUstBar.SuspendLayout();
        this.pnlRozet.SuspendLayout();
        this.SuspendLayout();

        /* ===================== SOL MENÜ ===================== */
        this.pnlMenu.BackColor = Color.FromArgb(17, 24, 39);
        this.pnlMenu.Dock = DockStyle.Left;
        this.pnlMenu.Location = new Point(0, 0);
        this.pnlMenu.Name = "pnlMenu";
        this.pnlMenu.Size = new Size(230, 840);
        this.pnlMenu.TabIndex = 0;

        // Dock sırası: önce Fill, sonra Bottom, en son Top (Designer kuralı)
        this.pnlMenu.Controls.Add(this.pnlMenuBosluk);
        this.pnlMenu.Controls.Add(this.pnlKullanici);
        this.pnlMenu.Controls.Add(this.btnArsiv);
        this.pnlMenu.Controls.Add(this.btnGirisler);
        this.pnlMenu.Controls.Add(this.btnSatislar);
        this.pnlMenu.Controls.Add(this.btnUyeler);
        this.pnlMenu.Controls.Add(this.btnEgitmenler);
        this.pnlMenu.Controls.Add(this.btnPaketler);
        this.pnlMenu.Controls.Add(this.btnGenelBakis);
        this.pnlMenu.Controls.Add(this.pnlMarka);

        this.pnlMenuBosluk.BackColor = Color.FromArgb(17, 24, 39);
        this.pnlMenuBosluk.Dock = DockStyle.Fill;
        this.pnlMenuBosluk.Location = new Point(0, 400);
        this.pnlMenuBosluk.Name = "pnlMenuBosluk";
        this.pnlMenuBosluk.Size = new Size(230, 356);
        this.pnlMenuBosluk.TabIndex = 9;

        this.pnlKullanici.BackColor = Color.FromArgb(15, 23, 42);
        this.pnlKullanici.Controls.Add(this.pnlKullaniciCizgi);
        this.pnlKullanici.Controls.Add(this.lblKullaniciEtiket);
        this.pnlKullanici.Controls.Add(this.lblKullanici);
        this.pnlKullanici.Controls.Add(this.lblOturum);
        this.pnlKullanici.Dock = DockStyle.Bottom;
        this.pnlKullanici.Location = new Point(0, 756);
        this.pnlKullanici.Name = "pnlKullanici";
        this.pnlKullanici.Size = new Size(230, 84);
        this.pnlKullanici.TabIndex = 8;

        this.pnlKullaniciCizgi.BackColor = Color.FromArgb(31, 41, 55);
        this.pnlKullaniciCizgi.Dock = DockStyle.Top;
        this.pnlKullaniciCizgi.Location = new Point(0, 0);
        this.pnlKullaniciCizgi.Name = "pnlKullaniciCizgi";
        this.pnlKullaniciCizgi.Size = new Size(230, 1);

        this.lblKullaniciEtiket.AutoSize = true;
        this.lblKullaniciEtiket.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        this.lblKullaniciEtiket.ForeColor = Color.FromArgb(156, 163, 175);
        this.lblKullaniciEtiket.Location = new Point(22, 16);
        this.lblKullaniciEtiket.Name = "lblKullaniciEtiket";
        this.lblKullaniciEtiket.Text = "AKTİF KULLANICI";

        this.lblKullanici.AutoEllipsis = true;
        this.lblKullanici.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblKullanici.ForeColor = Color.White;
        this.lblKullanici.Location = new Point(22, 34);
        this.lblKullanici.Name = "lblKullanici";
        this.lblKullanici.Size = new Size(190, 22);
        this.lblKullanici.Text = "kullanıcı";

        this.lblOturum.AutoSize = true;
        this.lblOturum.Font = new Font("Segoe UI", 8F);
        this.lblOturum.ForeColor = Color.FromArgb(148, 163, 184);
        this.lblOturum.Location = new Point(22, 58);
        this.lblOturum.Name = "lblOturum";
        this.lblOturum.Text = "Yerel Windows oturumu";

        this.btnArsiv.BackColor = Color.FromArgb(17, 24, 39);
        this.btnArsiv.Cursor = Cursors.Hand;
        this.btnArsiv.Dock = DockStyle.Top;
        this.btnArsiv.FlatAppearance.BorderSize = 0;
        this.btnArsiv.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnArsiv.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnArsiv.FlatStyle = FlatStyle.Flat;
        this.btnArsiv.Font = new Font("Segoe UI", 9.75F);
        this.btnArsiv.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnArsiv.Location = new Point(0, 354);
        this.btnArsiv.Name = "btnArsiv";
        this.btnArsiv.Padding = new Padding(16, 0, 0, 0);
        this.btnArsiv.Size = new Size(230, 46);
        this.btnArsiv.TabIndex = 6;
        this.btnArsiv.Tag = "arsiv";
        this.btnArsiv.Text = "Silinen Kayıtlar";
        this.btnArsiv.TextAlign = ContentAlignment.MiddleLeft;
        this.btnArsiv.UseVisualStyleBackColor = false;

        this.btnGirisler.BackColor = Color.FromArgb(17, 24, 39);
        this.btnGirisler.Cursor = Cursors.Hand;
        this.btnGirisler.Dock = DockStyle.Top;
        this.btnGirisler.FlatAppearance.BorderSize = 0;
        this.btnGirisler.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnGirisler.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnGirisler.FlatStyle = FlatStyle.Flat;
        this.btnGirisler.Font = new Font("Segoe UI", 9.75F);
        this.btnGirisler.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnGirisler.Location = new Point(0, 308);
        this.btnGirisler.Name = "btnGirisler";
        this.btnGirisler.Padding = new Padding(16, 0, 0, 0);
        this.btnGirisler.Size = new Size(230, 46);
        this.btnGirisler.TabIndex = 5;
        this.btnGirisler.Tag = "girisler";
        this.btnGirisler.Text = "Giriş Logları";
        this.btnGirisler.TextAlign = ContentAlignment.MiddleLeft;
        this.btnGirisler.UseVisualStyleBackColor = false;

        this.btnSatislar.BackColor = Color.FromArgb(17, 24, 39);
        this.btnSatislar.Cursor = Cursors.Hand;
        this.btnSatislar.Dock = DockStyle.Top;
        this.btnSatislar.FlatAppearance.BorderSize = 0;
        this.btnSatislar.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnSatislar.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnSatislar.FlatStyle = FlatStyle.Flat;
        this.btnSatislar.Font = new Font("Segoe UI", 9.75F);
        this.btnSatislar.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnSatislar.Location = new Point(0, 262);
        this.btnSatislar.Name = "btnSatislar";
        this.btnSatislar.Padding = new Padding(16, 0, 0, 0);
        this.btnSatislar.Size = new Size(230, 46);
        this.btnSatislar.TabIndex = 4;
        this.btnSatislar.Tag = "satislar";
        this.btnSatislar.Text = "Satışlar";
        this.btnSatislar.TextAlign = ContentAlignment.MiddleLeft;
        this.btnSatislar.UseVisualStyleBackColor = false;

        this.btnUyeler.BackColor = Color.FromArgb(17, 24, 39);
        this.btnUyeler.Cursor = Cursors.Hand;
        this.btnUyeler.Dock = DockStyle.Top;
        this.btnUyeler.FlatAppearance.BorderSize = 0;
        this.btnUyeler.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnUyeler.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnUyeler.FlatStyle = FlatStyle.Flat;
        this.btnUyeler.Font = new Font("Segoe UI", 9.75F);
        this.btnUyeler.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnUyeler.Location = new Point(0, 216);
        this.btnUyeler.Name = "btnUyeler";
        this.btnUyeler.Padding = new Padding(16, 0, 0, 0);
        this.btnUyeler.Size = new Size(230, 46);
        this.btnUyeler.TabIndex = 3;
        this.btnUyeler.Tag = "uyeler";
        this.btnUyeler.Text = "Üyeler";
        this.btnUyeler.TextAlign = ContentAlignment.MiddleLeft;
        this.btnUyeler.UseVisualStyleBackColor = false;

        this.btnEgitmenler.BackColor = Color.FromArgb(17, 24, 39);
        this.btnEgitmenler.Cursor = Cursors.Hand;
        this.btnEgitmenler.Dock = DockStyle.Top;
        this.btnEgitmenler.FlatAppearance.BorderSize = 0;
        this.btnEgitmenler.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnEgitmenler.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnEgitmenler.FlatStyle = FlatStyle.Flat;
        this.btnEgitmenler.Font = new Font("Segoe UI", 9.75F);
        this.btnEgitmenler.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnEgitmenler.Location = new Point(0, 170);
        this.btnEgitmenler.Name = "btnEgitmenler";
        this.btnEgitmenler.Padding = new Padding(16, 0, 0, 0);
        this.btnEgitmenler.Size = new Size(230, 46);
        this.btnEgitmenler.TabIndex = 2;
        this.btnEgitmenler.Tag = "egitmenler";
        this.btnEgitmenler.Text = "Eğitmenler";
        this.btnEgitmenler.TextAlign = ContentAlignment.MiddleLeft;
        this.btnEgitmenler.UseVisualStyleBackColor = false;

        this.btnPaketler.BackColor = Color.FromArgb(17, 24, 39);
        this.btnPaketler.Cursor = Cursors.Hand;
        this.btnPaketler.Dock = DockStyle.Top;
        this.btnPaketler.FlatAppearance.BorderSize = 0;
        this.btnPaketler.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnPaketler.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnPaketler.FlatStyle = FlatStyle.Flat;
        this.btnPaketler.Font = new Font("Segoe UI", 9.75F);
        this.btnPaketler.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnPaketler.Location = new Point(0, 124);
        this.btnPaketler.Name = "btnPaketler";
        this.btnPaketler.Padding = new Padding(16, 0, 0, 0);
        this.btnPaketler.Size = new Size(230, 46);
        this.btnPaketler.TabIndex = 1;
        this.btnPaketler.Tag = "paketler";
        this.btnPaketler.Text = "Üyelik Paketleri";
        this.btnPaketler.TextAlign = ContentAlignment.MiddleLeft;
        this.btnPaketler.UseVisualStyleBackColor = false;

        this.btnGenelBakis.BackColor = Color.FromArgb(17, 24, 39);
        this.btnGenelBakis.Cursor = Cursors.Hand;
        this.btnGenelBakis.Dock = DockStyle.Top;
        this.btnGenelBakis.FlatAppearance.BorderSize = 0;
        this.btnGenelBakis.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
        this.btnGenelBakis.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
        this.btnGenelBakis.FlatStyle = FlatStyle.Flat;
        this.btnGenelBakis.Font = new Font("Segoe UI", 9.75F);
        this.btnGenelBakis.ForeColor = Color.FromArgb(209, 213, 219);
        this.btnGenelBakis.Location = new Point(0, 96);
        this.btnGenelBakis.Name = "btnGenelBakis";
        this.btnGenelBakis.Padding = new Padding(16, 0, 0, 0);
        this.btnGenelBakis.Size = new Size(230, 46);
        this.btnGenelBakis.TabIndex = 0;
        this.btnGenelBakis.Tag = "overview";
        this.btnGenelBakis.Text = "Genel Bakış";
        this.btnGenelBakis.TextAlign = ContentAlignment.MiddleLeft;
        this.btnGenelBakis.UseVisualStyleBackColor = false;

        this.pnlMarka.BackColor = Color.FromArgb(17, 24, 39);
        this.pnlMarka.Controls.Add(this.lblLogo);
        this.pnlMarka.Controls.Add(this.lblLogoAlt);
        this.pnlMarka.Controls.Add(this.pnlMarkaCizgi);
        this.pnlMarka.Dock = DockStyle.Top;
        this.pnlMarka.Location = new Point(0, 0);
        this.pnlMarka.Name = "pnlMarka";
        this.pnlMarka.Size = new Size(230, 96);
        this.pnlMarka.TabIndex = 0;

        this.lblLogo.AutoSize = true;
        this.lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        this.lblLogo.ForeColor = Color.White;
        this.lblLogo.Location = new Point(20, 22);
        this.lblLogo.Name = "lblLogo";
        this.lblLogo.Text = "SPOR SALONU";

        this.lblLogoAlt.AutoSize = true;
        this.lblLogoAlt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblLogoAlt.ForeColor = Color.FromArgb(52, 211, 153);
        this.lblLogoAlt.Location = new Point(23, 56);
        this.lblLogoAlt.Name = "lblLogoAlt";
        this.lblLogoAlt.Text = "OTOMASYONU  •  MSSQL";

        this.pnlMarkaCizgi.BackColor = Color.FromArgb(31, 41, 55);
        this.pnlMarkaCizgi.Dock = DockStyle.Bottom;
        this.pnlMarkaCizgi.Location = new Point(0, 95);
        this.pnlMarkaCizgi.Name = "pnlMarkaCizgi";
        this.pnlMarkaCizgi.Size = new Size(230, 1);

        /* ===================== SAĞ ALAN ===================== */
        this.pnlSag.BackColor = Color.FromArgb(243, 244, 246);
        this.pnlSag.Controls.Add(this.pnlIcerik);
        this.pnlSag.Controls.Add(this.pnlUstBar);
        this.pnlSag.Dock = DockStyle.Fill;
        this.pnlSag.Location = new Point(230, 0);
        this.pnlSag.Name = "pnlSag";
        this.pnlSag.Size = new Size(1130, 840);
        this.pnlSag.TabIndex = 1;

        this.pnlIcerik.BackColor = Color.FromArgb(243, 244, 246);
        this.pnlIcerik.Dock = DockStyle.Fill;
        this.pnlIcerik.Location = new Point(0, 60);
        this.pnlIcerik.Name = "pnlIcerik";
        this.pnlIcerik.Size = new Size(1130, 780);
        this.pnlIcerik.TabIndex = 1;

        this.pnlUstBar.BackColor = Color.White;
        this.pnlUstBar.Controls.Add(this.lblUstBaslik);
        this.pnlUstBar.Controls.Add(this.lblTarih);
        this.pnlUstBar.Controls.Add(this.pnlRozet);
        this.pnlUstBar.Controls.Add(this.pnlUstCizgi);
        this.pnlUstBar.Dock = DockStyle.Top;
        this.pnlUstBar.Location = new Point(0, 0);
        this.pnlUstBar.Name = "pnlUstBar";
        this.pnlUstBar.Size = new Size(1130, 60);
        this.pnlUstBar.TabIndex = 0;

        this.lblUstBaslik.AutoSize = true;
        this.lblUstBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblUstBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        this.lblUstBaslik.Location = new Point(22, 17);
        this.lblUstBaslik.Name = "lblUstBaslik";
        this.lblUstBaslik.Text = "Genel Bakış";

        this.lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.lblTarih.Font = new Font("Segoe UI", 9F);
        this.lblTarih.ForeColor = Color.FromArgb(75, 85, 99);
        this.lblTarih.Location = new Point(630, 21);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Size = new Size(218, 22);
        this.lblTarih.Text = "tarih";
        this.lblTarih.TextAlign = ContentAlignment.MiddleRight;

        this.pnlRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.pnlRozet.BackColor = Color.FromArgb(236, 253, 245);
        this.pnlRozet.Controls.Add(this.lblRozet);
        this.pnlRozet.Location = new Point(858, 16);
        this.pnlRozet.Name = "pnlRozet";
        this.pnlRozet.Size = new Size(250, 28);
        this.pnlRozet.TabIndex = 2;

        this.lblRozet.Dock = DockStyle.Fill;
        this.lblRozet.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        this.lblRozet.ForeColor = Color.FromArgb(4, 120, 87);
        this.lblRozet.Location = new Point(0, 0);
        this.lblRozet.Name = "lblRozet";
        this.lblRozet.Size = new Size(250, 28);
        this.lblRozet.Text = "● Bağlı — SporSalonuOtomasyonDB";
        this.lblRozet.TextAlign = ContentAlignment.MiddleCenter;

        this.pnlUstCizgi.BackColor = Color.FromArgb(229, 231, 235);
        this.pnlUstCizgi.Dock = DockStyle.Bottom;
        this.pnlUstCizgi.Location = new Point(0, 59);
        this.pnlUstCizgi.Name = "pnlUstCizgi";
        this.pnlUstCizgi.Size = new Size(1130, 1);

        this.AutoScaleDimensions = new SizeF(7F, 17F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(243, 244, 246);
        this.ClientSize = new Size(1360, 840);
        this.Controls.Add(this.pnlSag);
        this.Controls.Add(this.pnlMenu);
        this.MinimumSize = new Size(1200, 720);
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Spor Salonu Otomasyonu — Yönetim Paneli";
        this.WindowState = FormWindowState.Maximized;

        this.pnlMenu.ResumeLayout(false);
        this.pnlKullanici.ResumeLayout(false);
        this.pnlKullanici.PerformLayout();
        this.pnlMarka.ResumeLayout(false);
        this.pnlMarka.PerformLayout();
        this.pnlSag.ResumeLayout(false);
        this.pnlUstBar.ResumeLayout(false);
        this.pnlUstBar.PerformLayout();
        this.pnlRozet.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private Panel pnlMenu;
    private Panel pnlMenuBosluk;
    private Panel pnlKullanici;
    private Panel pnlKullaniciCizgi;
    private Label lblKullaniciEtiket;
    private Label lblKullanici;
    private Label lblOturum;
    private Button btnArsiv;
    private Button btnGirisler;
    private Button btnSatislar;
    private Button btnUyeler;
    private Button btnEgitmenler;
    private Button btnPaketler;
    private Button btnGenelBakis;
    private Panel pnlMarka;
    private Label lblLogo;
    private Label lblLogoAlt;
    private Panel pnlMarkaCizgi;
    private Panel pnlSag;
    private Panel pnlIcerik;
    private Panel pnlUstBar;
    private Label lblUstBaslik;
    private Label lblTarih;
    private Panel pnlRozet;
    private Label lblRozet;
    private Panel pnlUstCizgi;
}
