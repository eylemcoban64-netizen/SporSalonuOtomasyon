using System.Data;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Üye yönetim ekranı (Ekle / Listele / Güncelle / Sil).</summary>
public partial class UyelerControl : CrudUserControlBase
{
    public override string Baslik => "Üyeler";

    public UyelerControl()
    {
        InitializeComponent();

        dgv.CellFormatting += BoolGridFormat;
        dgv.SelectionChanged += Dgv_SelectionChanged;
        btnAra.Click += (_, _) => GuvenliCalistir(Ara);
        btnTemizle.Click += (_, _) => GuvenliCalistir(() => { txtArama.Text = string.Empty; Ara(); });
        btnYeni.Click += (_, _) => YeniMod();
        btnKaydet.Click += (_, _) => GuvenliCalistir(Kaydet);
        btnSil.Click += (_, _) => GuvenliCalistir(Sil);
        btnYenile.Click += (_, _) => GuvenliCalistir(RefreshData);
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
            ComboYukle();
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
    }

    private void ComboYukle()
    {
        // Paketler (pasif olanlar da listede görünür; pasif seçim trigger tarafından engellenir)
        List<Secenek> paketler = new();
        DataTable paketTablo = Db.Tablo("sp_UyelikPaketleri_Listele");
        foreach (DataRow satir in paketTablo.Rows)
        {
            string ad = satir["PaketAdi"]?.ToString() ?? string.Empty;
            bool aktif = Convert.ToBoolean(satir["Aktif"]);
            string etiket = !aktif && !ad.EndsWith("(Pasif)", StringComparison.OrdinalIgnoreCase) ? ad + " (Pasif)" : ad;
            paketler.Add(new Secenek(Convert.ToInt32(satir["PaketID"]), etiket));
        }
        cboPaket.DisplayMember = nameof(Secenek.Ad);
        cboPaket.ValueMember = nameof(Secenek.Id);
        cboPaket.DataSource = paketler;

        // Eğitmenler (ilk seçenek "Atanmadı" = NULL)
        List<Secenek> egitmenler = new() { new Secenek(0, "Atanmadı") };
        DataTable egitmenTablo = Db.Tablo("sp_Egitmenler_Listele");
        foreach (DataRow satir in egitmenTablo.Rows)
        {
            string adSoyad = $"{satir["Ad"]} {satir["Soyad"]}".Trim();
            bool aktif = Convert.ToBoolean(satir["Aktif"]);
            egitmenler.Add(new Secenek(Convert.ToInt32(satir["EgitmenID"]), aktif ? adSoyad : adSoyad + " (Pasif)"));
        }
        cboEgitmen.DisplayMember = nameof(Secenek.Ad);
        cboEgitmen.ValueMember = nameof(Secenek.Id);
        cboEgitmen.DataSource = egitmenler;
    }

    private void GridYukle()
    {
        DataTable tablo = Db.Tablo("sp_Uyeler_Listele", Db.P("@Arama", NullableMetin(txtArama.Text)));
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
        lblFormBaslik.Text = "Yeni Üye";
        txtTcKimlikNo.Text = string.Empty;
        txtAd.Text = string.Empty;
        txtSoyad.Text = string.Empty;
        dtpDogum.Value = new DateTime(1995, 1, 1);
        dtpDogum.Checked = false;
        cboCinsiyet.SelectedItem = "Belirtilmedi";
        txtTelefon.Text = string.Empty;
        txtEposta.Text = string.Empty;
        txtAdres.Text = string.Empty;
        cboPaket.SelectedIndex = -1;
        cboEgitmen.SelectedIndex = 0;
        dtpBaslangic.Value = DateTime.Today;
        dtpBitis.Value = DateTime.Today;
        dtpBitis.Checked = false;
        chkAktif.Checked = true;
        GridSecimiTemizle(dgv);
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || dgv.CurrentRow is null || !dgv.CurrentRow.Selected) return;
        if (dgv.CurrentRow.DataBoundItem is not DataRowView satir) return;

        SeciliId = Convert.ToInt32(satir["UyeID"]);
        lblFormBaslik.Text = $"Düzenleme — Üye #{SeciliId}";
        txtTcKimlikNo.Text = satir["TcKimlikNo"]?.ToString() ?? string.Empty;
        txtAd.Text = satir["Ad"]?.ToString() ?? string.Empty;
        txtSoyad.Text = satir["Soyad"]?.ToString() ?? string.Empty;

        if (satir["DogumTarihi"] == DBNull.Value)
        {
            dtpDogum.Value = new DateTime(1995, 1, 1);
            dtpDogum.Checked = false;
        }
        else
        {
            dtpDogum.Value = Convert.ToDateTime(satir["DogumTarihi"]);
            dtpDogum.Checked = true;
        }

        string cinsiyet = satir["Cinsiyet"]?.ToString() ?? "Belirtilmedi";
        cboCinsiyet.SelectedItem = cinsiyet;
        if (cboCinsiyet.SelectedIndex < 0) cboCinsiyet.SelectedItem = "Belirtilmedi";

        txtTelefon.Text = satir["Telefon"]?.ToString() ?? string.Empty;
        txtEposta.Text = satir["Eposta"]?.ToString() ?? string.Empty;
        txtAdres.Text = satir["Adres"]?.ToString() ?? string.Empty;

        cboPaket.SelectedValue = Convert.ToInt32(satir["UyelikPaketID"]);
        cboEgitmen.SelectedValue = satir["EgitmenID"] == DBNull.Value ? 0 : Convert.ToInt32(satir["EgitmenID"]);

        dtpBaslangic.Value = Convert.ToDateTime(satir["UyelikBaslangicTarihi"]);
        dtpBitis.Value = Convert.ToDateTime(satir["UyelikBitisTarihi"]);
        dtpBitis.Checked = true;
        chkAktif.Checked = Convert.ToBoolean(satir["Aktif"]);
    }

    private void Kaydet()
    {
        string tc = txtTcKimlikNo.Text.Trim();
        string ad = txtAd.Text.Trim();
        string soyad = txtSoyad.Text.Trim();
        string telefon = txtTelefon.Text.Trim();

        if (tc.Length == 0 || ad.Length == 0 || soyad.Length == 0 || telefon.Length == 0)
            throw new InvalidOperationException("T.C. kimlik no, ad, soyad ve telefon alanları zorunludur.");

        int paketId = ComboId(cboPaket);
        if (paketId <= 0)
            throw new InvalidOperationException("Bir üyelik paketi seçiniz.");

        int egitmenId = ComboId(cboEgitmen);
        bool bitisOtomatik = !dtpBitis.Checked;

        SqlParameter[] alanlar =
        {
            Db.P("@TcKimlikNo", tc),
            Db.P("@Ad", ad),
            Db.P("@Soyad", soyad),
            Db.P("@Telefon", telefon),
            Db.P("@UyelikPaketID", paketId),
            Db.P("@DogumTarihi", dtpDogum.Checked ? (object)dtpDogum.Value.Date : DBNull.Value),
            Db.P("@Cinsiyet", cboCinsiyet.SelectedItem?.ToString() ?? "Belirtilmedi"),
            Db.P("@Eposta", NullableMetin(txtEposta.Text)),
            Db.P("@Adres", NullableMetin(txtAdres.Text)),
            Db.P("@EgitmenID", egitmenId > 0 ? (object)egitmenId : DBNull.Value),
            Db.P("@UyelikBaslangicTarihi", dtpBaslangic.Value.Date),
            Db.P("@UyelikBitisTarihi", dtpBitis.Checked ? (object)dtpBitis.Value.Date : DBNull.Value),
            Db.P("@Aktif", chkAktif.Checked)
        };

        if (SeciliId is null)
        {
            int yeniId = Db.YeniId("sp_Uyeler_Ekle", alanlar);
            YenileVeSec(yeniId);
            string ek = bitisOtomatik
                ? "\nÜyelik bitiş tarihi, paket süresine göre veritabanında otomatik hesaplandı."
                : string.Empty;
            GosterBilgi($"Yeni üye kaydedildi (UyeID = {yeniId}).{ek}");
            return;
        }

        int id = SeciliId.Value;
        Db.Calistir("sp_Uyeler_Guncelle",
            new[] { Db.P("@UyeID", id) }.Concat(alanlar).ToArray());
        YenileVeSec(id);
        string ekGuncelle = bitisOtomatik
            ? "\nÜyelik bitiş tarihi, paket süresine göre veritabanında otomatik hesaplandı."
            : string.Empty;
        GosterBilgi($"Üye bilgileri güncellendi (UyeID = {id}).{ekGuncelle}");
    }

    private void YenileVeSec(int id)
    {
        txtArama.Text = string.Empty;
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        if (!GridSatirSec(dgv, id, "UyeID"))
            YeniMod();
        else
            Dgv_SelectionChanged(dgv, EventArgs.Empty);
    }

    private void Sil()
    {
        if (SeciliId is null)
            throw new InvalidOperationException("Silinecek üyeyi önce listeden seçiniz.");

        int id = SeciliId.Value;
        string adSoyad = $"{txtAd.Text.Trim()} {txtSoyad.Text.Trim()}".Trim();
        if (!OnayAl(
                $"'{adSoyad}' (UyeID = {id}) kalıcı olarak silinecek.\n\n" +
                "• TR_Uyeler_Sil trigger'ı kaydı JSON olarak SilinenKayitArsivi tablosuna arşivler.\n" +
                "• Üyeye bağlı satış veya giriş kaydı varsa silme işlemi yabancı anahtar (FK) kuralı gereği engellenir.\n\n" +
                "Devam edilsin mi?"))
            return;

        Db.Calistir("sp_Uyeler_Sil", Db.P("@UyeID", id));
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
        GosterBilgi($"Üye silindi ve JSON olarak arşivlendi (UyeID = {id}).");
    }
}
