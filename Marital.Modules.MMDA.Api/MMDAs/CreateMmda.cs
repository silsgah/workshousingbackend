using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marital.Modules.MMDA.Api.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Marital.Modules.MMDA.Api.MMDAs;
public static class CreateMmda
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("mmdas", async (Request request, MmdaDbContext context) =>
        {
            var mmda = new Mmda
            {
               Id = Guid.NewGuid(),
               Name = request.Name,
               Code = request.Code,
               Type = request.Type,
               Address = request.Address,
               ContactInfo = request.ContactInfo,
               Status = request.Status,
               Region = request.Region,
               EstablishedDate = request.EstablishedDate
            };

            context.Mmda.Add(mmda);

            await context.SaveChangesAsync();

            return Results.Ok(mmda.Id);
        })
        .WithTags(Tags.Mmdas);
    }

    internal sealed class Request
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public MMDAType Type { get; set; }
        public Address Address { get; set; }
        public ContactInfo ContactInfo { get; set; }
        public MMDAStatus Status { get; set; }
        public Region Region { get; set; }
        public DateTime EstablishedDate { get; set;}
    }
}
