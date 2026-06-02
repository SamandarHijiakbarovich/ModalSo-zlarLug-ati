using Microsoft.Maui.Controls.Shapes;
using ModalLugat.Models;
using ModalLugat.Services;

namespace ModalLugat.Pages;

public partial class DetailPage : ContentPage, IQueryAttributable
{
    Word? _word;

    public DetailPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("word", out var obj) && obj is Word w)
        {
            _word = w;
            Render();
        }
    }

    void Render()
    {
        if (_word is null) return;
        var cat = _word.Category;

        CatPill.BackgroundColor = cat.TintFill;
        CatLabel.TextColor = cat.Fill;
        CatLabel.Text = $"Modal so'z · {cat.Label}";

        WordLabel.Text = _word.W;
        PronLabel.Text = $"[{_word.Pr}]";
        GlossLabel.Text = cat.Label + " · " + cat.Gloss; // o'zbekcha toifa tavsifi
        DefLabel.Text = _word.Def;

        // Misollar
        ExamplesStack.Children.Clear();
        foreach (var ex in _word.Ex)
        {
            var card = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 16 },
                StrokeThickness = 1,
                Padding = new Thickness(16, 15),
            };
            card.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#141B2D"));
            card.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#1A0F1B33"), Color.FromArgb("#26FFFFFF"));

            var bar = new BoxView { WidthRequest = 3, Color = cat.Fill, CornerRadius = 3 };
            var quote = new Label { Text = ex, FontFamily = "Onest", FontSize = 15.5, LineHeight = 1.45 };
            quote.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#0F1B33"), Color.FromArgb("#ECF1FB"));

            card.Content = new Grid
            {
                ColumnSpacing = 12,
                ColumnDefinitions = { new ColumnDefinition { Width = 3 }, new ColumnDefinition { Width = GridLength.Star } },
                Children = { bar, AtCol(quote, 1) }
            };
            ExamplesStack.Children.Add(card);
        }

        // Sinonimlar
        SynWrap.Children.Clear();
        SynSection.IsVisible = _word.HasSyn;
        foreach (var s in _word.Syn)
        {
            var chip = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 999 },
                StrokeThickness = 1,
                Padding = new Thickness(14, 8),
                Margin = new Thickness(0, 0, 8, 8),
            };
            chip.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb("#EEF2F9"), Color.FromArgb("#212B42"));
            chip.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#1A0F1B33"), Color.FromArgb("#26FFFFFF"));
            var lbl = new Label { Text = s, FontFamily = "Onest", FontSize = 14, FontAttributes = FontAttributes.Bold };
            lbl.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#0F1B33"), Color.FromArgb("#ECF1FB"));
            chip.Content = lbl;
            SynWrap.Children.Add(chip);
        }

        UpdateFavUi();
    }

    static View AtCol(View v, int col) { Grid.SetColumn(v, col); return v; }

    void UpdateFavUi()
    {
        if (_word is null) return;
        bool fav = _word.IsFavorite;
        TopHeart.Text = ((char)(fav ? 0xe87d : 0xe87e)).ToString();
        TopHeart.TextColor = fav ? Color.FromArgb("#E0457B") : Color.FromArgb("#93A0B7");
        SaveBtn.Text = fav ? "Saqlangan" : "Saqlash";
        SaveBtn.BackgroundColor = fav ? Color.FromArgb("#1FA34D") : Color.FromArgb("#1E3A8A");
    }

    void OnToggleFav(object? sender, EventArgs e)
    {
        if (_word is null) return;
        FavoritesService.Toggle(_word);
        UpdateFavUi();
    }

    async void OnSpeak(object? sender, EventArgs e)
    {
        if (_word is null) return;
        try
        {
            // O'zbek TTS ko'pincha bo'lmaydi — yaqin tillarni (turk, rus) tanlaymiz
            var locales = (await TextToSpeech.Default.GetLocalesAsync()).ToList();
            var loc = locales.FirstOrDefault(l => (l.Language ?? "").StartsWith("uz", StringComparison.OrdinalIgnoreCase))
                   ?? locales.FirstOrDefault(l => (l.Language ?? "").StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                   ?? locales.FirstOrDefault(l => (l.Language ?? "").StartsWith("ru", StringComparison.OrdinalIgnoreCase))
                   ?? locales.FirstOrDefault();

            var opts = new SpeechOptions { Locale = loc, Pitch = 1.0f, Volume = 1.0f };
            await TextToSpeech.Default.SpeakAsync(_word.W, opts);
        }
        catch
        {
            await DisplayAlert("Talaffuz",
                "Ovozli o'qish uchun qurilmada matn-nutq (TTS) tizimi yoqilgan bo'lishi va media ovozi ochiq bo'lishi kerak.\n\nSozlamalar → Umumiy boshqaruv → Til → Matn-nutq.",
                "OK");
        }
    }

    async void OnBack(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
