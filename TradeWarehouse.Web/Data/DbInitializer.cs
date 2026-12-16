
namespace TradeWarehouse.Web.Data;

public static class DbInitializer
{
    public static Task InitializeAsync(AppDbContext db)
    {
        return Task.CompletedTask;
    }
}
