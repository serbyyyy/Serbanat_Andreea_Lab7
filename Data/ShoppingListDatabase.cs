using SQLite;
using Serbanat_Andreea_Lab7.Models;

namespace Serbanat_Andreea_Lab7.Data;

public class ShoppingListDatabase
{
    private SQLiteAsyncConnection? database;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(
            Constants.DatabasePath,
            Constants.Flags);

        await database.CreateTableAsync<ShopList>();

        return database;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();

        if (string.IsNullOrWhiteSpace(text))
            return await GetShopListsAsync();

        return await db.Table<ShopList>()
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
            .Where(s => s.ID == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList list)
    {
        var db = await GetConnectionAsync();

        return list.ID != 0
            ? await db.UpdateAsync(list)
            : await db.InsertAsync(list);
    }

    public async Task<int> DeleteShopListAsync(ShopList list)
    {
        var db = await GetConnectionAsync();

        return await db.DeleteAsync(list);
    }
}