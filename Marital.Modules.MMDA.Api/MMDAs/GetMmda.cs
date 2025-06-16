
using Marital.Modules.MMDA.Api.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;


namespace Marital.Modules.MMDA.Api.MMDAs;
public static class GetMmda
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("mmdas/{id}", async (Guid id, MmdaDbContext context) =>
        {
            MmdaResponse? mmda = await context.Mmda
                .Where(e => e.Id == id)
                .Select(e => new MmdaResponse(
                     e.Id,
                     e.Name,
                     e.Code,
                     e.Type,
                     e.Address,
                     e.ContactInfo,
                     e.Status,
                     e.Region,
                     e.EstablishedDate
                 ))
                .SingleOrDefaultAsync();

            return mmda is null ? Results.NotFound() : Results.Ok(mmda);
        })
        .WithTags(Tags.Mmdas);
    }
}
