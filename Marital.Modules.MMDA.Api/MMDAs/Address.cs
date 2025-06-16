

namespace Marital.Modules.MMDA.Api.MMDAs;
public record Address
{
    /// <summary>
    /// Street address or building location
    /// </summary>
    public string Street { get; init; }

    /// <summary>
    /// City or town name
    /// </summary>
    public string City { get; init; }

    /// <summary>
    /// Administrative region in Ghana
    /// </summary>
    public string Region { get; init; }

    /// <summary>
    /// Ghana Post GPS address (optional)
    /// Format: GA-123-4567
    /// </summary>
    public string? PostalCode { get; init; }

    /// <summary>
    /// District within the region (optional)
    /// For more precise location
    /// </summary>
    public string? District { get; init; }

    /// <summary>
    /// Additional location details (optional)
    /// Landmarks, building descriptions, etc.
    /// </summary>
    public string? AdditionalInfo { get; init; }

    // ===============================================
    // CONSTRUCTORS
    // ===============================================

    /// <summary>
    /// Primary constructor
    /// </summary>
    public Address(
        string street,
        string city,
        string region,
        string? postalCode = null,
        string? district = null,
        string? additionalInfo = null)
    {
        Street = street;
        City = city;
        Region = region;
        PostalCode = postalCode;
        District = district;
        AdditionalInfo = additionalInfo;
    }
    /// <summary>
    /// Creates empty Address for default values
    /// </summary>
    public static Address Empty => new("", "", "");
}
