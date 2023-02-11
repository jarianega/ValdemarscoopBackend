
using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using ValdemarscoopBackend.Synchronizers;

namespace ValdemarscoopBackend.Endpoints;

public class HealthGet : EndpointBaseAsync
    .WithoutRequest
    .WithoutResult
{
    [HttpGet("health")]
    public override async Task HandleAsync(CancellationToken cancellationToken = new CancellationToken())
    {
    }
}