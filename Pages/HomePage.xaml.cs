using System.Globalization;
using Microsoft.Maui.Controls.Shapes;
using ModalLugat.Controls;
using ModalLugat.Data;
using ModalLugat.Models;
using ModalLugat.Services;

namespace ModalLugat.Pages;

public partial class HomePage : ContentPage
{
    static readonly CultureInfo Uz = new("uz");
    Word? _daily;

    public HomePage()
    {
        InitializeComponent();
        ShowDaily(WordData.Words[Random.Shared.Next(WordData.Words.Count)]);
        BuildCategories();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateThemeIcon();
        BuildRecommended();
    }

    // ===== Theme =====
    void OnToggleTheme(object? sender, EventArgs e)
    {
        var current = Application.Current!;
        current.UserAppTheme = current.RequestedTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
        UpdateThemeIcon();
    }

    void UpdateThemeIcon()
    {
        bool dark = Application.Current!.RequestedTheme == AppTheme.Dark;
        // dark rejimda quyosh (yorug'likka o'tish), aks holda oy
        ThemeIcon.Text = ((char)(dark ? 0xe430 : 0xe3a8)).ToString();
    }

    // ===== Daily card =====
    void ShowDaily(Word w)
    {
        _daily = w;
        DailyWord.Text = w.W;
        DailyPron.Text = $"[{w.Pr}]";
        DailyCat.Text = w.Category.Label;
        DailyGloss.IsVisible = false; // inglizcha izoh ko'rsatilmaydi
        DailyDef.Text = w.Def;
    }

    void OnShuffleTapped(object? sender, EventArgs e)
    {
        Word w;
        do { w = WordData.Words[Random.Shared.Next(WordData.Words.Count)]; }
        while (w == _daily && WordData.Words.Count > 1);
        ShowDaily(w);
    }

    async void OnDailyTapped(object? sender, EventArgs e)
    {
        if (_daily != null) await NavHelper.OpenWord(_daily);
    }

    // ===== Categories =====
    void BuildCategories()
    {
        CategoryStack.Children.Clear();
        foreach (var c in WordData.Categories.Values)
        {
            var pill = new Border
            {
                BackgroundColor = c.Fill,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 999 },
                Padding = new Thickness(15, 9),
                Content = new Label
                {
                    Text = c.Label,
                    TextColor = Colors.White,
                    FontFamily = "Onest",
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                }
            };
            var id = c.Id;
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (s, e) =>
            {
                NavHelper.CategoryFilter = id;
                await Shell.Current.GoToAsync("//az");
            };
            pill.GestureRecognizers.Add(tap);
            CategoryStack.Children.Add(pill);
        }
    }

    // ===== Recommended / recent =====
    void BuildRecommended()
    {
        RecommendedStack.Children.Clear();
        var list = NavHelper.Recent.Count > 0
            ? NavHelper.Recent.Take(5).ToList()
            : WordData.Words.Take(4).ToList();
        foreach (var w in list)
            RecommendedStack.Children.Add(WordRowFactory.Create(w));
    }

    // ===== Search =====
    void OnSearchChanged(object? sender, TextChangedEventArgs e)
    {
        var q = (e.NewTextValue ?? "").Trim().ToLower(Uz);
        if (string.IsNullOrEmpty(q))
        {
            ResultsSection.IsVisible = false;
            BrowseSection.IsVisible = true;
            return;
        }

        BrowseSection.IsVisible = false;
        ResultsSection.IsVisible = true;

        var results = WordData.Words.Where(w =>
            w.W.ToLower(Uz).Contains(q) ||
            w.Def.ToLower(Uz).Contains(q) ||
            w.Syn.Any(s => s.ToLower(Uz).Contains(q))).ToList();

        ResultsTitle.Text = $"{results.Count} ta natija";
        ResultsList.ItemsSource = results;
        EmptyResults.IsVisible = results.Count == 0;
    }

    async void OnWordSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Word w)
        {
            ((CollectionView)sender!).SelectedItem = null;
            await NavHelper.OpenWord(w);
        }
    }

    void OnHeartTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Label { BindingContext: Word w })
            FavoritesService.Toggle(w);
    }
}
