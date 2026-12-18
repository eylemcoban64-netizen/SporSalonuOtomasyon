using System.Drawing;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Forms;

/// <summary>
/// Açılış ekranı: App.config'teki bağlantı dizesini gösterir, "Bağlan ve Devam Et" ile
/// SQL Server bağlantısını ve veritabanını dener; başarılıysa DialogResult.OK döner.
/// </summary>
public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        btnBaglan.Click += async (_, _) => await BaglanAsync();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            string baglanti = Db.ConnectionString;
            txtBaglanti.Text = baglanti;

            (string sunucu, string veritabani) = Db.BaglantiBilgisi();
            lblSunucu.Text = sunucu;
            lblVeritabani.Text = veritabani;

            SqlConnectionStringBuilder b = new(baglanti);
            lblKimlik.Text = b.IntegratedSecurity
                ? "Windows Kimlik Doğrulaması (Integrated Security)"
                : $"SQL Server Kimlik Doğrulaması (Kullanıcı: {b.UserID})";

            DurumAyarla(
                "Bağlantı henüz denenmedi. Devam etmek için 'Bağlan ve Devam Et' düğmesine tıklayın.",
                DurumTuru.Bilgi);
        }
        catch (Exception ex)
        {
            txtBaglanti.Text = "(App.config okunamadı)";
            lblSunucu.Text = "—";
            lblVeritabani.Text = "—";
            lblKimlik.Text = "—";
            btnBaglan.Enabled = false;
            DurumAyarla("Bağlantı dizesi okunamadı:\n" + ex.Message, DurumTuru.Hata);
        }
    }

    private async Task BaglanAsync()
    {
        btnBaglan.Enabled = false;
        btnCikis.Enabled = false;
        UseWaitCursor = true;
        DurumAyarla("SQL Server'a bağlanılıyor ve veritabanı doğrulanıyor...", DurumTuru.Bilgi);

        try
        {
            string sonuc = await Task.Run(Db.BaglantiTesti);
            DurumAyarla("Bağlantı başarılı!\n" + sonuc, DurumTuru.Basarili);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            DurumAyarla(
                "Bağlantı kurulamadı:\n" + ex.Message +
                "\n\nSQL Server (SQLEXPRESS) hizmetinin çalıştığını, SporSalonuOtomasyonDB veritabanının kurulu olduğunu ve App.config bağlantı dizesini kontrol edin.",
                DurumTuru.Hata);
            MessageBox.Show(this,
                "Veritabanına bağlanılamadı.\n\n" + ex.Message,
                "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
            btnCikis.Enabled = true;
            btnBaglan.Enabled = true;
        }
    }

    private enum DurumTuru { Bilgi, Basarili, Hata }

    private void DurumAyarla(string mesaj, DurumTuru tur)
    {
        lblDurum.Text = mesaj;
        switch (tur)
        {
            case DurumTuru.Basarili:
                pnlDurum.BackColor = Color.FromArgb(236, 253, 245);
                lblDurum.ForeColor = Color.FromArgb(6, 95, 70);
                break;
            case DurumTuru.Hata:
                pnlDurum.BackColor = Color.FromArgb(254, 226, 226);
                lblDurum.ForeColor = Color.FromArgb(153, 27, 27);
                break;
            default:
                pnlDurum.BackColor = Color.FromArgb(243, 244, 246);
                lblDurum.ForeColor = Color.FromArgb(55, 65, 81);
                break;
        }
    }
}
