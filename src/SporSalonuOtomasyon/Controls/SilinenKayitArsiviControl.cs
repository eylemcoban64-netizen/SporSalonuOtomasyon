using System.Data;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Silinen kayıt arşivi yönetim ekranı. Trigger'ların ürettiği JSON arşiv kayıtlarını listeler ve yönetir.</summary>
public partial class SilinenKayitArsiviControl : CrudUserControlBase
{
    private static readonly JsonSerializerOptions JsonYazimSecenekleri = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public override string Baslik => "Silinen Kayıtlar";

    public SilinenKayitArsiviControl()
    {
        InitializeComponent();

        dgv.SelectionChanged += Dgv_SelectionChanged;
        cboTabloFiltre.SelectedIndexChanged += (_, _) =>
        {
            if (Yukleniyor) return;
            GuvenliCalistir(Ara);
        };

        btnAra.Click += (_, _) => GuvenliCalistir(Ara);
        btnTemizle.Click += (_, _) => GuvenliCalistir(() =>
        {
            txtArama.Text = string.Empty;
            if (cboTabloFiltre.SelectedIndex != 0) cboTabloFiltre.SelectedIndex = 0; // tetiklenen Ara() yükler
            else Ara();
        });
        btnYeni.Click += (_, _) => YeniMod();
        btnKaydet.Click += (_, _) => GuvenliCalistir(Kaydet);
        btnSil.Click += (_, _) => GuvenliCalistir(Sil);
        btnYenile.Click += (_, _) => GuvenliCalistir(RefreshData);
        btnJson.Click += (_, _) => GuvenliCalistir(JsonBicimlendir);
        txtArama.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnAra.PerformClick();
            }
        };
    }

    public override void RefreshData()
    {
        Yukleniyor = true;
        try
        {
            if (cboTabloFiltre.SelectedIndex < 0) cboTabloFiltre.SelectedIndex = 0;
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
    }

    private void GridYukle()
    {
        string? tabloFiltre = cboTabloFiltre.SelectedIndex > 0 ? cboTabloFiltre.SelectedItem?.ToString() : null;
        DataTable tablo = Db.Tablo("sp_SilinenKayitArsivi_Listele",
            Db.P("@Arama", NullableMetin(txtArama.Text)),
            Db.P("@TabloAdi", tabloFiltre));
        dgv.DataSource = tablo;
        GridSecimiTemizle(dgv);
    }

    private void Ara()
    {
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
    }

    private void YeniMod()
    {
        SeciliId = null;
        lblFormBaslik.Text = "Yeni Arşiv Kaydı";
        cboTablo.SelectedIndex = -1;
        cboTablo.Text = string.Empty;
        numKayitID.Value = 1;
        cboIslemTuru.SelectedItem = "MANUEL";
        txtKayitOzeti.Text = string.Empty;
        txtKayitVerisi.Text = string.Empty;
        dtpSilinmeTarihi.Value = DateTime.Now;
        dtpSilinmeTarihi.Checked = false; // işaretli değilse veritabanı SYSDATETIME() kullanır
        txtSilenKullanici.Text = string.Empty;
        GridSecimiTemizle(dgv);
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || dgv.CurrentRow is null || !dgv.CurrentRow.Selected) return;
        if (dgv.CurrentRow.DataBoundItem is not DataRowView satir) return;

        SeciliId = Convert.ToInt32(satir["ArsivID"]);
        lblFormBaslik.Text = $"Düzenleme — Arşiv #{SeciliId}";
        cboTablo.Text = satir["TabloAdi"]?.ToString() ?? string.Empty;
        numKayitID.Value = Math.Clamp(Convert.ToInt32(satir["KayitID"]), numKayitID.Minimum, numKayitID.Maximum);

        string islemTuru = satir["IslemTuru"]?.ToString() ?? "MANUEL";
        cboIslemTuru.SelectedItem = islemTuru;
        if (cboIslemTuru.SelectedIndex < 0) cboIslemTuru.SelectedItem = "MANUEL";

        txtKayitOzeti.Text = satir["KayitOzeti"]?.ToString() ?? string.Empty;
        txtKayitVerisi.Text = satir["KayitVerisi"]?.ToString() ?? string.Empty;
        dtpSilinmeTarihi.Value = Convert.ToDateTime(satir["SilinmeTarihi"]);
        dtpSilinmeTarihi.Checked = true;
        txtSilenKullanici.Text = satir["SilenKullanici"]?.ToString() ?? string.Empty;
        txtKayitVerisi.SelectionStart = 0;
        txtKayitVerisi.ScrollToCaret();
    }

    private void Kaydet()
    {
        string tabloAdi = cboTablo.Text.Trim();
        string ozet = txtKayitOzeti.Text.Trim();
        string json = txtKayitVerisi.Text.Trim();

        if (tabloAdi.Length == 0)
            throw new InvalidOperationException("Tablo adı boş olamaz.");
        if (ozet.Length == 0)
            throw new InvalidOperationException("Kayıt özeti boş olamaz.");
        if (json.Length == 0)
            throw new InvalidOperationException("Kayıt verisi (JSON) boş olamaz.");

        SqlParameter[] alanlar =
        {
            Db.P("@TabloAdi", tabloAdi),
            Db.P("@KayitID", (int)numKayitID.Value),
            Db.P("@KayitOzeti", ozet),
            Db.P("@KayitVerisi", json),
            Db.P("@IslemTuru", cboIslemTuru.SelectedItem?.ToString() ?? "MANUEL"),
            Db.P("@SilinmeTarihi", dtpSilinmeTarihi.Checked ? (object)dtpSilinmeTarihi.Value : DBNull.Value),
            Db.P("@SilenKullanici", NullableMetin(txtSilenKullanici.Text))
        };

        if (SeciliId is null)
        {
            int yeniId = Db.YeniId("sp_SilinenKayitArsivi_Ekle", alanlar);
            YenileVeSec(yeniId);
            GosterBilgi($"Manuel arşiv kaydı eklendi (ArsivID = {yeniId}).");
            return;
        }

        int id = SeciliId.Value;
        Db.Calistir("sp_SilinenKayitArsivi_Guncelle",
            new[] { Db.P("@ArsivID", id) }.Concat(alanlar).ToArray());
        YenileVeSec(id);
        GosterBilgi($"Arşiv kaydı güncellendi (ArsivID = {id}).");
    }

    private void YenileVeSec(int id)
    {
        txtArama.Text = string.Empty;
        Yukleniyor = true;
        try
        {
            if (cboTabloFiltre.SelectedIndex != 0) cboTabloFiltre.SelectedIndex = 0;
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        if (!GridSatirSec(dgv, id, "ArsivID"))
            YeniMod();
        else
            Dgv_SelectionChanged(dgv, EventArgs.Empty);
    }

    private void JsonBicimlendir()
    {
        string json = txtKayitVerisi.Text.Trim();
        if (json.Length == 0)
            throw new InvalidOperationException("Kayıt verisi (JSON) boş olamaz.");

        try
        {
            using JsonDocument dokuman = JsonDocument.Parse(json);
            txtKayitVerisi.Text = JsonSerializer.Serialize(dokuman.RootElement, JsonYazimSecenekleri);
            txtKayitVerisi.SelectionStart = 0;
            txtKayitVerisi.ScrollToCaret();
            GosterBilgi("Kayıt verisi geçerli bir JSON metni. Biçimlendirildi; 'Kaydet' ile kaydedebilirsiniz.", "JSON Doğrulandı");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Kayıt verisi geçerli bir JSON değil.\n\n" + ex.Message);
        }
    }

    private void Sil()
    {
        if (SeciliId is null)
            throw new InvalidOperationException("Silinecek arşiv kaydını önce listeden seçiniz.");

        int id = SeciliId.Value;
        if (!OnayAl($"Arşiv kaydı #{id} kalıcı olarak silinecek.\n\nBu işlem yalnızca arşiv kaydını siler; asıl tablodaki veriyi etkilemez.\n\nDevam edilsin mi?", "Arşiv Kaydı Silme Onayı"))
            return;

        Db.Calistir("sp_SilinenKayitArsivi_Sil", Db.P("@ArsivID", id));
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
        GosterBilgi($"Arşiv kaydı silindi (ArsivID = {id}).");
    }
}
