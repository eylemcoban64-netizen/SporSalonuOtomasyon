using System.Data;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Satış yönetim ekranı. Toplam tutar veritabanında hesaplanır; silme işlemi arşivlenir.</summary>
public partial class SatislarControl : CrudUserControlBase
{
    private readonly Dictionary<int, decimal> _paketFiyatlari = new();

    public override string Baslik => "Satışlar";

    public SatislarControl()
    {
        InitializeComponent();

        dgv.CellFormatting += BoolGridFormat;
        dgv.SelectionChanged += Dgv_SelectionChanged;
        cboPaket.SelectedIndexChanged += CboPaket_SelectedIndexChanged;
        numAdet.ValueChanged += (_, _) => ToplamGuncelle();
        numBirimFiyat.ValueChanged += (_, _) => ToplamGuncelle();
        numIndirim.ValueChanged += (_, _) => ToplamGuncelle();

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
        _paketFiyatlari.Clear();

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

        List<Secenek> paketler = new();
        foreach (DataRow satir in Db.Tablo("sp_UyelikPaketleri_Listele").Rows)
        {
            int paketId = Convert.ToInt32(satir["PaketID"]);
            string ad = satir["PaketAdi"]?.ToString() ?? string.Empty;
            bool aktif = Convert.ToBoolean(satir["Aktif"]);
            decimal fiyat = Convert.ToDecimal(satir["Fiyat"]);
            _paketFiyatlari[paketId] = fiyat;
            paketler.Add(new Secenek(paketId, $"{ad} — {ParaMetni(fiyat)}{(aktif ? string.Empty : " (Pasif)")}"));
        }
        cboPaket.DisplayMember = nameof(Secenek.Ad);
        cboPaket.ValueMember = nameof(Secenek.Id);
        cboPaket.DataSource = paketler;

        List<Secenek> egitmenler = new() { new Secenek(0, "Atanmadı") };
        foreach (DataRow satir in Db.Tablo("sp_Egitmenler_Listele").Rows)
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
        DataTable tablo = Db.Tablo("sp_Satislar_Listele", Db.P("@Arama", NullableMetin(txtArama.Text)));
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

    private void CboPaket_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || SeciliId is not null) return; // düzenlemede tarihsel fiyat korunur

        int paketId = ComboId(cboPaket);
        if (paketId > 0 && _paketFiyatlari.TryGetValue(paketId, out decimal fiyat))
        {
            decimal yeni = Math.Clamp(fiyat, numBirimFiyat.Minimum, numBirimFiyat.Maximum);
            if (numBirimFiyat.Value != yeni)
                numBirimFiyat.Value = yeni;
        }
    }

    private void ToplamGuncelle()
    {
        decimal toplam = numAdet.Value * numBirimFiyat.Value - numIndirim.Value;
        lblToplam.Text = "Toplam Tutar: " + ParaMetni(toplam);
        lblToplam.ForeColor = toplam < 0 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(6, 95, 70);
        lblToplam.BackColor = toplam < 0 ? Color.FromArgb(254, 226, 226) : Color.FromArgb(240, 253, 244);
    }

    private void YeniMod()
    {
        SeciliId = null;
        lblFormBaslik.Text = "Yeni Satış";
        if (cboUye.Items.Count > 0) cboUye.SelectedIndex = -1;
        if (cboPaket.Items.Count > 0) cboPaket.SelectedIndex = -1;
        if (cboEgitmen.Items.Count > 0) cboEgitmen.SelectedIndex = 0;
        numAdet.Value = 1;
        numBirimFiyat.Value = 0;
        numIndirim.Value = 0;
        cboOdeme.SelectedItem = "Nakit";
        dtpSatisTarihi.Value = DateTime.Now;
        dtpSatisTarihi.Checked = false; // işaretli değilse veritabanı SYSDATETIME() kullanır
        txtAciklama.Text = string.Empty;
        ToplamGuncelle();
        GridSecimiTemizle(dgv);
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || dgv.CurrentRow is null || !dgv.CurrentRow.Selected) return;
        if (dgv.CurrentRow.DataBoundItem is not DataRowView satir) return;

        SeciliId = Convert.ToInt32(satir["SatisID"]);
        lblFormBaslik.Text = $"Düzenleme — Satış #{SeciliId}";
        cboUye.SelectedValue = Convert.ToInt32(satir["UyeID"]);
        cboPaket.SelectedValue = Convert.ToInt32(satir["PaketID"]);
        cboEgitmen.SelectedValue = satir["EgitmenID"] == DBNull.Value ? 0 : Convert.ToInt32(satir["EgitmenID"]);
        numAdet.Value = Math.Clamp(Convert.ToInt32(satir["Adet"]), numAdet.Minimum, numAdet.Maximum);
        numBirimFiyat.Value = Math.Clamp(Convert.ToDecimal(satir["BirimFiyat"]), numBirimFiyat.Minimum, numBirimFiyat.Maximum);
        numIndirim.Value = Math.Clamp(Convert.ToDecimal(satir["IndirimTutar"]), numIndirim.Minimum, numIndirim.Maximum);

        string odeme = satir["OdemeYontemi"]?.ToString() ?? "Nakit";
        cboOdeme.SelectedItem = odeme;
        if (cboOdeme.SelectedIndex < 0) cboOdeme.SelectedItem = "Diğer";

        dtpSatisTarihi.Value = Convert.ToDateTime(satir["SatisTarihi"]);
        dtpSatisTarihi.Checked = true;
        txtAciklama.Text = satir["Aciklama"]?.ToString() ?? string.Empty;
        ToplamGuncelle();
    }

    private void Kaydet()
    {
        int uyeId = ComboId(cboUye);
        if (uyeId <= 0)
            throw new InvalidOperationException("Satış yapılacak üyeyi seçiniz.");

        int paketId = ComboId(cboPaket);
        if (paketId <= 0)
            throw new InvalidOperationException("Satış yapılacak üyelik paketini seçiniz.");

        int egitmenId = ComboId(cboEgitmen);
        decimal toplam = numAdet.Value * numBirimFiyat.Value - numIndirim.Value;

        SqlParameter[] alanlar =
        {
            Db.P("@UyeID", uyeId),
            Db.P("@PaketID", paketId),
            Db.P("@EgitmenID", egitmenId > 0 ? (object)egitmenId : DBNull.Value),
            Db.P("@Adet", (short)numAdet.Value),
            Db.P("@BirimFiyat", numBirimFiyat.Value),
            Db.P("@IndirimTutar", numIndirim.Value),
            Db.P("@OdemeYontemi", cboOdeme.SelectedItem?.ToString() ?? "Nakit"),
            Db.P("@SatisTarihi", dtpSatisTarihi.Checked ? (object)dtpSatisTarihi.Value : DBNull.Value),
            Db.P("@Aciklama", NullableMetin(txtAciklama.Text))
        };

        if (SeciliId is null)
        {
            int yeniId = Db.YeniId("sp_Satislar_Ekle", alanlar);
            YenileVeSec(yeniId);
            GosterBilgi($"Satış kaydedildi (Satış No = {yeniId}).\nHesaplanan toplam tutar: {ParaMetni(toplam)}");
            return;
        }

        int id = SeciliId.Value;
        Db.Calistir("sp_Satislar_Guncelle",
            new[] { Db.P("@SatisID", id) }.Concat(alanlar).ToArray());
        YenileVeSec(id);
        GosterBilgi($"Satış güncellendi (Satış No = {id}).\nHesaplanan toplam tutar: {ParaMetni(toplam)}");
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
        if (!GridSatirSec(dgv, id, "SatisID"))
            YeniMod();
        else
            Dgv_SelectionChanged(dgv, EventArgs.Empty);
    }

    private void Sil()
    {
        if (SeciliId is null)
            throw new InvalidOperationException("Silinecek satışı önce listeden seçiniz.");

        int id = SeciliId.Value;
        if (!OnayAl(
                $"Satış #{id} kalıcı olarak silinecek.\n\n" +
                "TR_Satislar_Sil trigger'ı silinen satışı JSON olarak SilinenKayitArsivi tablosuna arşivler.\n\n" +
                "Devam edilsin mi?"))
            return;

        Db.Calistir("sp_Satislar_Sil", Db.P("@SatisID", id));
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
        GosterBilgi($"Satış silindi ve JSON olarak arşivlendi (Satış No = {id}).");
    }
}
