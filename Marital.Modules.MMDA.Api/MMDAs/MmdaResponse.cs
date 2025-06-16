
namespace Marital.Modules.MMDA.Api.MMDAs;
public sealed record MmdaResponse(
    Guid Id,
    string Name,
    string Code,
    MMDAType Type,
    Address Address,
    ContactInfo ContactInfo,
    MMDAStatus Status,
    Region Region,
    DateTime EstablishedDate);
