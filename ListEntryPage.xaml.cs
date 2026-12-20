using Serbanat_Andreea_Lab7.Data;
using Serbanat_Andreea_Lab7.Models;

namespace Serbanat_Andreea_Lab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        await LoadShopListsAsync(searchBar.Text);
    }

    async Task LoadShopListsAsync(string? searchText)
    {
        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(searchText)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(searchText);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync(e.NewTextValue);
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadShopListsAsync(searchBar.Text);
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
