using System.Data;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Giriş logları yönetim ekranı. Silme işlemi arşivlenir; iş kuralları trigger'larla korunur.</summary>
public partial class GirisLoglariControl : CrudUserControlBase
{
    public override string Baslik => "Giriş Logları";

    public GirisLoglariControl()
    {
        InitializeComponent();

        dgv.CellFormatting += Grid_CellFormatting;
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

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colKalisDakika.Index && e.Value is int dakika)
        {
            e.Value = $"{dakika} dk";
            e.FormattingApplied = true;
        }
    }

    private void ComboYukle()
    {
        List<Secenek> uyeler = new();
        foreach (DataRow satir in Db.Tablo("sp_Uyeler_Listele").Rows)
        {
            string adSoyad = $"{satir["Ad"]} {satir["Soyad"]}".Trim();
            string tc = satir["TcKimlikNo"]?.ToString() ?? string.Empty;
            bool aktif = Convert.ToBoolean(satir["Aktif"]);
            uyeler.Add(new Secenek(Convert.ToInt32(satir["UyeID"]), $"{adSoyad} — {tc}{(aktif ? string.Empty : " (Pasif)")}"));
        }
        cboUye.DisplayMember = nameof(Secenek.Ad);
        cboUye.ValueMember = nameof(Secenek.Id);
        cboUye.DataSource = uyeler;
    }

    private void GridYukle()
    {
        DataTable tablo = Db.Tablo("sp_GirisLogları_Listele", Db.P("@Arama", NullableMetin(txtArama.Text)));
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
        lblFormBaslik.Text = "Yeni Giriş Kaydı";
        if (cboUye.Items.Count > 0) cboUye.SelectedIndex = -1;
        dtpGirisZamani.Value = DateTime.Now;
        dtpCikisZamani.Value = DateTime.Now;
        dtpCikisZamani.Checked = false; // açık giriş
        cboGirisYontemi.SelectedItem = "Manuel";
        txtNotlar.Text = string.Empty;
        GridSecimiTemizle(dgv);
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || dgv.CurrentRow is null || !dgv.CurrentRow.Selected) return;
        if (dgv.CurrentRow.DataBoundItem is not DataRowView satir) return;

        SeciliId = Convert.ToInt32(satir["GirisID"]);
        lblFormBaslik.Text = $"Düzenleme — Giriş #{SeciliId}";
        cboUye.SelectedValue = Convert.ToInt32(satir["UyeID"]);
        dtpGirisZamani.Value = Convert.ToDateTime(satir["GirisZamani"]);

        if (satir["CikisZamani"] == DBNull.Value)
        {
            dtpCikisZamani.Value = DateTime.Now;
            dtpCikisZamani.Checked = false;
        }
        else
        {
            dtpCikisZamani.Value = Convert.ToDateTime(satir["CikisZamani"]);
            dtpCikisZamani.Checked = true;
        }

        string yontem = satir["GirisYontemi"]?.ToString() ?? "Manuel";
        cboGirisYontemi.SelectedItem = yontem;
        if (cboGirisYontemi.SelectedIndex < 0) cboGirisYontemi.SelectedItem = "Manuel";
        txtNotlar.Text = satir["Notlar"]?.ToString() ?? string.Empty;
    }

    private void Kaydet()
    {
        int uyeId = ComboId(cboUye);
        if (uyeId <= 0)
            throw new InvalidOperationException("Giriş yapan üyeyi seçiniz.");

        bool acikGiris = !dtpCikisZamani.Checked;

        SqlParameter[] alanlar =
        {
            Db.P("@UyeID", uyeId),
            Db.P("@GirisZamani", dtpGirisZamani.Value),
            Db.P("@CikisZamani", dtpCikisZamani.Checked ? (object)dtpCikisZamani.Value : DBNull.Value),
            Db.P("@GirisYontemi", cboGirisYontemi.SelectedItem?.ToString() ?? "Manuel"),
            Db.P("@Notlar", NullableMetin(txtNotlar.Text))
        };

        if (SeciliId is null)
        {
            int yeniId = Db.YeniId("sp_GirisLogları_Ekle", alanlar);
            YenileVeSec(yeniId);
            string ek = acikGiris ? "\nKayıt açık giriş (çıkış zamanı boş) olarak oluşturuldu." : string.Empty;
            GosterBilgi($"Giriş kaydı oluşturuldu (GirisID = {yeniId}).{ek}");
            return;
        }

        int id = SeciliId.Value;
        Db.Calistir("sp_GirisLogları_Guncelle",
            new[] { Db.P("@GirisID", id) }.Concat(alanlar).ToArray());
        YenileVeSec(id);
        GosterBilgi($"Giriş kaydı güncellendi (GirisID = {id}).");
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
        if (!GridSatirSec(dgv, id, "GirisID"))
            YeniMod();
        else
            Dgv_SelectionChanged(dgv, EventArgs.Empty);
    }

    private void Sil()
    {
        if (SeciliId is null)
            throw new InvalidOperationException("Silinecek giriş kaydını önce listeden seçiniz.");

        int id = SeciliId.Value;
        if (!OnayAl(
                $"Giriş kaydı #{id} kalıcı olarak silinecek.\n\n" +
                "TR_GirisLogları_Sil trigger'ı silinen kaydı JSON olarak SilinenKayitArsivi tablosuna arşivler.\n\n" +
                "Devam edilsin mi?"))
            return;

        Db.Calistir("sp_GirisLogları_Sil", Db.P("@GirisID", id));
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
        GosterBilgi($"Giriş kaydı silindi ve JSON olarak arşivlendi (GirisID = {id}).");
    }
}
