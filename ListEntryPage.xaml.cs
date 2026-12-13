
using NeamtuMarianLab7.Data;
using NeamtuMarianLab7.Models;

namespace NeamtuMarianLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Se execută când pagina devine vizibilă.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        collectionView.ItemsSource =
            await database.GetShopListsAsync();
    }

    // Adaugă o listă nouă.
    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    // Selectarea unei liste.
    async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        // Deselecție pentru a permite selectarea din nou.
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }

    // Căutarea listelor după descriere.
    async void OnSearchTextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        string text = e.NewTextValue ?? string.Empty;

        if (string.IsNullOrWhiteSpace(text))
        {
            collectionView.ItemsSource =
                await database.GetShopListsAsync();
        }
        else
        {
            collectionView.ItemsSource =
                await database.SearchShopListsAsync(text);
        }
    }
}
