namespace SporSalonuOtomasyon.Data;

/// <summary>ComboBox'larda ID / görünen ad eşleşmesi için kullanılan basit seçenek nesnesi.</summary>
public sealed class Secenek
{
    public int Id { get; }
    public string Ad { get; }

    public Secenek(int id, string ad)
    {
        Id = id;
        Ad = ad;
    }

    public override string ToString() => Ad;
}
