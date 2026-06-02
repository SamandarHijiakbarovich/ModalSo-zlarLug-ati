using System.Globalization;
using ModalLugat.Controls;
using ModalLugat.Data;
using ModalLugat.Models;
using ModalLugat.Services;

namespace ModalLugat.Pages;

public partial class AZPage : ContentPage
{
    static readonly CultureInfo Uz = new("uz");

    public AZPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Build();
    }

    void Build()
    {
        ListStack.Children.Clear();
        var filter = NavHelper.CategoryFilter;

        IEnumerable<Word> source = WordData.Words;
        if (filter != null)
            source = source.Where(w => w.Cat == filter);

        var list = source.OrderBy(w => w.W, StringComparer.Create(Uz, true)).ToList();

        // Header
        if (filter != null && WordData.Categories.TryGetValue(filter, out var cat))
        {
            HeaderTitle.Text = cat.Label;
            HeaderSub.Text = $"{list.Count} ta modal so'z · {cat.Gloss}";
            ClearBtn.IsVisible = true;
        }
        else
        {
            HeaderTitle.Text = "Alifbo";
            HeaderSub.Text = $"{list.Count} ta modal so'z · A–Z";
            ClearBtn.IsVisible = false;
        }

        // Group by first letter
        string? currentLetter = null;
        foreach (var w in list)
        {
            if (w.FirstLetter != currentLetter)
            {
                currentLetter = w.FirstLetter;
                ListStack.Children.Add(new Label
                {
                    Text = currentLetter,
                    FontFamily = "Bricolage",
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold,
                    CharacterSpacing = 0.6,
                    TextColor = Color.FromArgb(Application.Current!.RequestedTheme == AppTheme.Dark ? "#6E8BFF" : "#1E3A8A"),
                    Margin = new Thickness(4, 18, 4, 8),
                });
            }
            var row = WordRowFactory.Create(w);
            row.Margin = new Thickness(0, 0, 0, 9);
            ListStack.Children.Add(row);
        }
    }

    void OnClearFilter(object? sender, EventArgs e)
    {
        NavHelper.CategoryFilter = null;
        Build();
    }
}
