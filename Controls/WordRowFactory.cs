using Microsoft.Maui.Controls.Shapes;
using ModalLugat.Converters;
using ModalLugat.Models;
using ModalLugat.Services;

namespace ModalLugat.Controls;

/// <summary>Lug'at "so'z qatori" kartochkasini kod orqali yaratadi (tavsiya, A–Z, sevimlilar).</summary>
public static class WordRowFactory
{
    static readonly FavGlyphConverter GlyphConv = new();
    static readonly FavColorConverter ColorConv = new();

    public static View Create(Word word)
    {
        var border = new Border
        {
            BindingContext = word,
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            StrokeThickness = 1,
            Padding = new Thickness(15, 13),
        };
        border.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#141B2D"));
        border.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#1A0F1B33"), Color.FromArgb("#26FFFFFF"));

        var grid = new Grid
        {
            ColumnSpacing = 13,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = 44 },
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Auto },
            }
        };

        // Badge
        var badge = new Border
        {
            WidthRequest = 44,
            HeightRequest = 44,
            BackgroundColor = word.BadgeColor,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 13 },
            Content = new Label
            {
                Text = word.FirstLetter,
                TextColor = Colors.White,
                FontFamily = "Bricolage",
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            }
        };
        Grid.SetColumn(badge, 0);

        // Middle: word + gloss
        var wLabel = new Label { Text = word.W, FontFamily = "Bricolage", FontSize = 16.5, FontAttributes = FontAttributes.Bold };
        wLabel.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#0F1B33"), Color.FromArgb("#ECF1FB"));
        var gLabel = new Label { Text = word.Def, FontFamily = "Onest", FontSize = 13, LineBreakMode = LineBreakMode.TailTruncation, MaxLines = 1 };
        gLabel.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#93A0B7"), Color.FromArgb("#5F6C88"));
        var mid = new VerticalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center, Children = { wLabel, gLabel } };
        Grid.SetColumn(mid, 1);

        // Heart
        var heart = new Label
        {
            FontFamily = "MaterialIcons",
            FontSize = 20,
            VerticalOptions = LayoutOptions.Center,
        };
        heart.SetBinding(Label.TextProperty, new Binding(nameof(Word.IsFavorite), converter: GlyphConv));
        heart.SetBinding(Label.TextColorProperty, new Binding(nameof(Word.IsFavorite), converter: ColorConv));
        var heartTap = new TapGestureRecognizer();
        heartTap.Tapped += (s, e) => FavoritesService.Toggle(word);
        heart.GestureRecognizers.Add(heartTap);
        Grid.SetColumn(heart, 2);

        // Chevron
        var chev = new Label { FontFamily = "MaterialIcons", FontSize = 18, Text = ((char)0xe5cc).ToString(), VerticalOptions = LayoutOptions.Center };
        chev.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#93A0B7"), Color.FromArgb("#5F6C88"));
        Grid.SetColumn(chev, 3);

        grid.Children.Add(badge);
        grid.Children.Add(mid);
        grid.Children.Add(heart);
        grid.Children.Add(chev);
        border.Content = grid;

        var rowTap = new TapGestureRecognizer();
        rowTap.Tapped += async (s, e) => await NavHelper.OpenWord(word);
        border.GestureRecognizers.Add(rowTap);

        return border;
    }
}
