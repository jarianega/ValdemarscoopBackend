
using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using ValdemarscoopBackend.Synchronizers;

namespace ValdemarscoopBackend.Endpoints;

public class SynchronizeShoppingListPost : EndpointBaseAsync
    .WithRequest<SyncronizeShoppingListPostRequest>
    .WithoutResult
{
    [HttpPost("synchronize-shopping-list")]
    public override async Task HandleAsync(SyncronizeShoppingListPostRequest request, CancellationToken cancellationToken = new CancellationToken())
    {
        IShoppingListSynchronizer synchronizer;
        if(request.DestinationType == DestinationType.Coop){
            synchronizer = new OurCoopShoppingListSynchronizer();
        } else if(request.DestinationType == DestinationType.CoopTest){
            synchronizer = new TestCoopShoppingListSynchronizer();
        }
        else
        {
            throw new InvalidOperationException();
        }
        await synchronizer.SynchronizeShoppingListWithApp(request.Items);
    }
}

public record SyncronizeShoppingListPostRequest(List<Item> Items, DestinationType DestinationType);

public enum DestinationType
{
    Coop,
    CoopTest
}