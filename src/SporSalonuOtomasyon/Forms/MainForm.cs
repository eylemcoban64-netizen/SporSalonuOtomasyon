using System.Drawing;
using System.Globalization;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Controls;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Forms;

/// <summary>
/// Ana yönetim formu: koyu sol menüden seçilen modülü sağ içerik alanında gösterir.
/// Modüller ilk açılışta oluşturulur (lazy), her geçişte RefreshData() ile tazelenir.
/// </summary>
public partial class MainForm : Form
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private static class Anahtarlar
    {
        public const string GenelBakis = "overview";
        public const string Paketler = "paketler";
        public const string Egitmenler = "egitmenler";
        public const string Uyeler = "uyeler";
        public const string Satislar = "satislar";
        public const string Girisler = "girisler";
        public const string Arsiv = "arsiv";
    }

    private readonly Dictionary<string, Control> _ekranlar = new();
    private readonly Dictionary<string, Button> _menuButonlari = new();
    private readonly Dictionary<Button, Font> _normalFontlar = new();
    private readonly Dictionary<Button, Font> _kalinFontlar = new();

    public MainForm()
    {
        InitializeComponent();

        _menuButonlari[Anahtarlar.GenelBakis] = btnGenelBakis;
        _menuButonlari[Anahtarlar.Paketler] = btnPaketler;
        _menuButonlari[Anahtarlar.Egitmenler] = btnEgitmenler;
        _menuButonlari[Anahtarlar.Uyeler] = btnUyeler;
        _menuButonlari[Anahtarlar.Satislar] = btnSatislar;
        _menuButonlari[Anahtarlar.Girisler] = btnGirisler;
        _menuButonlari[Anahtarlar.Arsiv] = btnArsiv;

        foreach ((string anahtar, Button buton) in _menuButonlari)
        {
            _normalFontlar[buton] = buton.Font;
            _kalinFontlar[buton] = new Font(buton.Font, FontStyle.Bold);
            buton.Click += (_, _) => Goster(anahtar);
        }

        lblKullanici.Text = $"{Environment.UserDomainName}\\{Environment.UserName}";
        lblTarih.Text = DateTime.Now.ToString("dddd, d MMMM yyyy", Tr);

        try
        {
            (string _, string veritabani) = Db.BaglantiBilgisi();
            lblRozet.Text = $"● Bağlı — {veritabani}";
        }
        catch
        {
            lblRozet.Text = "● Bağlantı bilgisi okunamadı";
            pnlRozet.BackColor = Color.FromArgb(254, 226, 226);
            lblRozet.ForeColor = Color.FromArgb(153, 27, 27);
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Goster(Anahtarlar.GenelBakis);
    }

    /// <summary>Menü anahtarına karşılık gelen ekranı görünür yapar ve verilerini tazeler.</summary>
    private void Goster(string anahtar)
    {
        if (!_menuButonlari.TryGetValue(anahtar, out Button? buton)) return;

        Control ekran;
        try
        {
            ekran = EkranAl(anahtar);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Ekran oluşturulamadı:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        foreach (Control kontrol in pnlIcerik.Controls)
            kontrol.Visible = ReferenceEquals(kontrol, ekran);
        ekran.Visible = true;
        ekran.BringToFront();

        if (ekran is IRefreshable yenilenebilir)
        {
            lblUstBaslik.Text = yenilenebilir.Baslik;
            try
            {
                Cursor = Cursors.WaitCursor;
                yenilenebilir.RefreshData();
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        MenuVurgula(buton);
    }

    private Control EkranAl(string anahtar)
    {
        if (_ekranlar.TryGetValue(anahtar, out Control? mevcut)) return mevcut;

        UserControl yeni = anahtar switch
        {
            Anahtarlar.GenelBakis => new OverviewControl(),
            Anahtarlar.Paketler => new UyelikPaketleriControl(),
            Anahtarlar.Egitmenler => new EgitmenlerControl(),
            Anahtarlar.Uyeler => new UyelerControl(),
            Anahtarlar.Satislar => new SatislarControl(),
            Anahtarlar.Girisler => new GirisLoglariControl(),
            Anahtarlar.Arsiv => new SilinenKayitArsiviControl(),
            _ => throw new ArgumentOutOfRangeException(nameof(anahtar), anahtar, "Bilinmeyen ekran anahtarı.")
        };

        yeni.Dock = DockStyle.Fill;
        yeni.Visible = false;
        pnlIcerik.Controls.Add(yeni);
        _ekranlar[anahtar] = yeni;
        return yeni;
    }

    private void MenuVurgula(Button aktif)
    {
        foreach ((Button buton, Font normal) in _normalFontlar)
        {
            bool secili = ReferenceEquals(buton, aktif);
            buton.BackColor = secili ? Color.FromArgb(31, 41, 55) : Color.FromArgb(17, 24, 39);
            buton.ForeColor = secili ? Color.White : Color.FromArgb(209, 213, 219);
            buton.Font = secili ? _kalinFontlar[buton] : normal;
        }
    }

    private void HataGoster(Exception ex)
    {
        string mesaj;
        if (ex is SqlException sqlHata)
        {
            mesaj = string.IsNullOrWhiteSpace(sqlHata.Message)
                ? "Veritabanı işlemi sırasında bir hata oluştu."
                : sqlHata.Message;
            if (sqlHata.Number == -1 || sqlHata.Number == 2 || sqlHata.Number == 53 || sqlHata.Number == 4060)
                mesaj += "\n\nSQL Server (SQLEXPRESS) hizmetinin çalıştığını ve SporSalonuOtomasyonDB veritabanına erişilebildiğini kontrol edin.";
            MessageBox.Show(this, mesaj, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            MessageBox.Show(this, "Veriler yüklenemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
