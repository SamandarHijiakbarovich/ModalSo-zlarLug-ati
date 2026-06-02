using ModalLugat.Controls;
using ModalLugat.Services;

namespace ModalLugat.Pages;

public partial class FavoritesPage : ContentPage
{
    public FavoritesPage()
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
        var favs = FavoritesService.All().ToList();

        EmptyState.IsVisible = favs.Count == 0;
        HeaderSub.Text = favs.Count > 0 ? $"{favs.Count} ta so'z" : "Yodlash uchun ro'yxat";

        foreach (var w in favs)
            ListStack.Children.Add(WordRowFactory.Create(w));
    }
}
