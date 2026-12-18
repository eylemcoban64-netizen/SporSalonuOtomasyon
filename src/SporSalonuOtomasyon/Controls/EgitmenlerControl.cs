using System.Data;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Eğitmen yönetim ekranı. Silme işlemi INSTEAD OF DELETE trigger'ı ile pasife alma + arşivleme yapar.</summary>
public partial class EgitmenlerControl : CrudUserControlBase
{
    public override string Baslik => "Eğitmenler";

    public EgitmenlerControl()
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
        DataTable tablo = Db.Tablo("sp_Egitmenler_Listele", Db.P("@Arama", NullableMetin(txtArama.Text)));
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
        lblFormBaslik.Text = "Yeni Eğitmen";
        txtTcKimlikNo.Text = string.Empty;
        txtAd.Text = string.Empty;
        txtSoyad.Text = string.Empty;
        cboUzmanlik.SelectedIndex = -1;
        cboUzmanlik.Text = string.Empty;
        txtTelefon.Text = string.Empty;
        txtEposta.Text = string.Empty;
        dtpIseBaslama.Value = DateTime.Today;
        chkAktif.Checked = true;
        GridSecimiTemizle(dgv);
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || dgv.CurrentRow is null || !dgv.CurrentRow.Selected) return;
        if (dgv.CurrentRow.DataBoundItem is not DataRowView satir) return;

        SeciliId = Convert.ToInt32(satir["EgitmenID"]);
        lblFormBaslik.Text = $"Düzenleme — Eğitmen #{SeciliId}";
        txtTcKimlikNo.Text = satir["TcKimlikNo"]?.ToString() ?? string.Empty;
        txtAd.Text = satir["Ad"]?.ToString() ?? string.Empty;
        txtSoyad.Text = satir["Soyad"]?.ToString() ?? string.Empty;
        cboUzmanlik.Text = satir["UzmanlikAlani"]?.ToString() ?? string.Empty;
        txtTelefon.Text = satir["Telefon"]?.ToString() ?? string.Empty;
        txtEposta.Text = satir["Eposta"]?.ToString() ?? string.Empty;
        dtpIseBaslama.Value = satir["IseBaslamaTarihi"] == DBNull.Value
            ? DateTime.Today
            : Convert.ToDateTime(satir["IseBaslamaTarihi"]);
        chkAktif.Checked = Convert.ToBoolean(satir["Aktif"]);
    }

    private void Kaydet()
    {
        string tc = txtTcKimlikNo.Text.Trim();
        string ad = txtAd.Text.Trim();
        string soyad = txtSoyad.Text.Trim();
        string uzmanlik = cboUzmanlik.Text.Trim();
        string telefon = txtTelefon.Text.Trim();

        if (tc.Length == 0 || ad.Length == 0 || soyad.Length == 0 || uzmanlik.Length == 0 || telefon.Length == 0)
            throw new InvalidOperationException("T.C. kimlik no, ad, soyad, uzmanlık alanı ve telefon alanları zorunludur.");

        SqlParameter[] alanlar =
        {
            Db.P("@TcKimlikNo", tc),
            Db.P("@Ad", ad),
            Db.P("@Soyad", soyad),
            Db.P("@UzmanlikAlani", uzmanlik),
            Db.P("@Telefon", telefon),
            Db.P("@Eposta", NullableMetin(txtEposta.Text)),
            Db.P("@IseBaslamaTarihi", dtpIseBaslama.Value.Date),
            Db.P("@Aktif", chkAktif.Checked)
        };

        if (SeciliId is null)
        {
            int yeniId = Db.YeniId("sp_Egitmenler_Ekle", alanlar);
            YenileVeSec(yeniId);
            GosterBilgi($"Yeni eğitmen eklendi (EgitmenID = {yeniId}).");
            return;
        }

        int id = SeciliId.Value;
        Db.Calistir("sp_Egitmenler_Guncelle",
            new[] { Db.P("@EgitmenID", id) }.Concat(alanlar).ToArray());
        YenileVeSec(id);
        GosterBilgi($"Eğitmen bilgileri güncellendi (EgitmenID = {id}).");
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
        if (!GridSatirSec(dgv, id, "EgitmenID"))
            YeniMod();
        else
            Dgv_SelectionChanged(dgv, EventArgs.Empty);
    }

    private void Sil()
    {
        if (SeciliId is null)
            throw new InvalidOperationException("Silinecek eğitmeni önce listeden seçiniz.");

        int id = SeciliId.Value;
        string adSoyad = $"{txtAd.Text.Trim()} {txtSoyad.Text.Trim()}".Trim();
        if (!OnayAl(
                $"'{adSoyad}' (EgitmenID = {id}) için silme işlemi başlatılacak.\n\n" +
                "Egitmenler tablosundaki INSTEAD OF DELETE trigger'ı devreye girer:\n" +
                "• Kayıt fiziksel olarak silinmez.\n" +
                "• Eğitmen pasif (Aktif = 0) duruma alınır.\n" +
                "• Kayıt JSON olarak SilinenKayitArsivi tablosuna arşivlenir.\n\n" +
                "Devam edilsin mi?"))
            return;

        Db.Calistir("sp_Egitmenler_Sil", Db.P("@EgitmenID", id));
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
        GosterBilgi(
            $"Eğitmen fiziksel olarak silinmedi; pasife alındı ve arşivlendi (EgitmenID = {id}).\n" +
            "Arşiv kaydını 'Silinen Kayıtlar' ekranından görebilirsiniz.");
    }
}
