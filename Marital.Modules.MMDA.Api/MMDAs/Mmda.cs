

namespace Marital.Modules.MMDA.Api.MMDAs;

public sealed class Mmda
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public MMDAType Type { get; set; }
    public Address Address { get; set; }
    public ContactInfo ContactInfo { get; set; }
    public MMDAStatus Status { get; set; }
    public Region Region { get; set; }
    public DateTime EstablishedDate { get; set; }

}
