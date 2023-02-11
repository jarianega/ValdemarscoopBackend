using Flurl.Http;

namespace ValdemarscoopBackend.Synchronizers;

public abstract class CoopShoppingListSynchronizer : IShoppingListSynchronizer
{
    protected abstract string CoopId { get; }
    
    public async Task SynchronizeShoppingListWithApp(List<Item> shoppingList)
    {
        var tasks = shoppingList.Select(AddToCoopShoppingList);
        await Task.WhenAll(tasks);
    }

    private async Task AddToCoopShoppingList(Item item)
    {
        var lirRandom = Guid.NewGuid();
        var unixTimeStamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();

        await new FlurlClient()
            .Request("https://api.cl.coop.dk/ShoppingServices/v1.1/api/shoppinglist/setItem")
            .SetQueryParam("lir", lirRandom)
            .SetQueryParam("ts", unixTimeStamp)
            .SetQueryParam("removed", "false")
            .SetQueryParam("categoryAtStore", "")
            .SetQueryParam("name", item.Name)
            .SetQueryParam("unitType", item.UnitType)
            .SetQueryParam("quantity", item.Units)
            .SetQueryParam("itemName", item.Name)
            .SetQueryParam("guestId", CoopId)
            .WithHeader("Ocp-Apim-Subscription-Key", "da7bcae17b564a77a886d7a06bd0ecb6")
            .GetAsync();
    }
}