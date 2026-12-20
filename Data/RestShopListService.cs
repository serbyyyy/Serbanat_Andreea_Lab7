using System.Net;
using System.Net.Http.Json;
using Serbanat_Andreea_Lab7.Models;

namespace Serbanat_Andreea_Lab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET api/shoplists → 200 OK + listele în format JSON
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
            ?? [];
    }

    // GET api/shoplists/search?text=... → 200 OK + listele filtrate
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        string url = $"api/shoplists/search?text={Uri.EscapeDataString(text ?? string.Empty)}";

        return await client.GetFromJsonAsync<List<ShopList>>(url)
            ?? [];
    }

    // lista nouă (ID = 0) → POST; lista existentă → PUT
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            string message = await response.Content.ReadAsStringAsync();

            throw new DuplicateShopListException(
                string.IsNullOrWhiteSpace(message)
                    ? "Există deja o listă cu această descriere."
                    : message.Trim('"'));
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE api/shoplists/{id} → 204 No Content
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response =
            await client.DeleteAsync($"api/shoplists/{slist.ID}");

        response.EnsureSuccessStatusCode();
    }
}
