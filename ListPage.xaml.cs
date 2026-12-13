using SQLite;
using Serbanat_Andreea_Lab7.Data;
using Serbanat_Andreea_Lab7.Models;

namespace Serbanat_Andreea_Lab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList list)
        {
            BindingContext = list;
        }
        else
        {
            BindingContext = new ShopList();
        }
    }

    private async void OnSaveButtonClicked(
        object? sender,
        EventArgs e)
    {
        var list = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(list.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introdu descrierea listei de cumpărături.",
                "OK");

            return;
        }

        if (list.Budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.",
                "OK");

            return;
        }

        list.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(list);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Există deja o listă cu această descriere.",
                "OK");
        }
    }

    private async void OnDeleteButtonClicked(
        object? sender,
        EventArgs e)
    {
        var list = (ShopList)BindingContext;

        if (list.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{list.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            await database.DeleteShopListAsync(list);
        }

        await Shell.Current.GoToAsync("..");
    }
}