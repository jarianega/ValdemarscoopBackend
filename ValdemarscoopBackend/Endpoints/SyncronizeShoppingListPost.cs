
using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using ValdemarscoopBackend.Syncronizers;

namespace ValdemarscoopBackend.Endpoints;

public class SyncronizeShoppingListPost : EndpointBaseAsync
    .WithRequest<SyncronizeShoppingListPostRequest>
    .WithoutResult
{
    [HttpPost("syncronize-shopping-list")]
    public override async Task HandleAsync(SyncronizeShoppingListPostRequest request, CancellationToken cancellationToken = new CancellationToken())
    {
        IShoppingListSyncronizer syncronizer;
        if(request.DestinationType == DestinationType.Coop){
            syncronizer = new OurCoopShoppingListSyncronizer();
        } else if(request.DestinationType == DestinationType.CoopTest){
            syncronizer = new TestCoopShoppingListSyncronizer();
        }
        else
        {
            throw new InvalidOperationException();
        }
        await syncronizer.SynchronizeShoppingListWithApp(request.Items);
    }
}

public record SyncronizeShoppingListPostRequest(List<Item> Items, DestinationType DestinationType);

public enum DestinationType
{
    Coop,
    CoopTest
}