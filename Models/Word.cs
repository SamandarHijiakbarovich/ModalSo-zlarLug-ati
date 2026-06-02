using System.ComponentModel;
using System.Globalization;

namespace ModalLugat.Models;

/// <summary>Bitta modal so'z va uning izohi.</summary>
public class Word : INotifyPropertyChanged
{
    public string W { get; set; } = "";
    public string Cat { get; set; } = "";
    public string Pr { get; set; } = "";
    public string Gloss { get; set; } = "";
    public string Def { get; set; } = "";
    public List<string> Ex { get; set; } = new();
    public List<string> Syn { get; set; } = new();

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite == value) return;
            _isFavorite = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFavorite)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeartGlyph)));
        }
    }

    /// <summary>Toifa obyekti (Data.Categories'dan).</summary>
    public Category Category => Data.WordData.Categories.TryGetValue(Cat, out var c)
        ? c
        : Data.WordData.Categories["tasdiq"];

    /// <summary>Bosh harf (badge va A–Z uchun), o'zbek lotin qoidasiga mos.</summary>
    public string FirstLetter =>
        W.Length > 0 ? W.Substring(0, 1).ToUpper(new CultureInfo("uz")) : "";

    public bool HasSyn => Syn != null && Syn.Count > 0;

    public string HeartGlyph => IsFavorite ? "♥" : "♡"; // ♥ / ♡

    /// <summary>So'z toifasining rangi (badge foni uchun).</summary>
    public Microsoft.Maui.Graphics.Color BadgeColor => Category.Fill;

    /// <summary>"Talaffuz: [pr]" ko'rinishidagi matn.</summary>
    public string PrBracketed => $"[{Pr}]";

    public event PropertyChangedEventHandler? PropertyChanged;
}
