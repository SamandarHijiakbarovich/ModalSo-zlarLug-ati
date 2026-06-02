namespace ModalLugat.Models;

/// <summary>Modal so'zlar toifasi (ma'no guruhi).</summary>
public class Category
{
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
    public string Gloss { get; set; } = "";
    public string Color { get; set; } = "#1E3A8A";
    public string Tint { get; set; } = "#EAEFFB";

    /// <summary>Toifadagi so'zlar soni (UI uchun to'ldiriladi).</summary>
    public int Count { get; set; }

    // XAML bilan bog'lash uchun Color-tipidagi yordamchilar
    public Microsoft.Maui.Graphics.Color Fill => Microsoft.Maui.Graphics.Color.FromArgb(Color);
    public Microsoft.Maui.Graphics.Color TintFill => Microsoft.Maui.Graphics.Color.FromArgb(Tint);

    public string CountLabel => $"{Count} ta so'z";
}
