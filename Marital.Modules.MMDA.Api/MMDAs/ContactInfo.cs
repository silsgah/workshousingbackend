

namespace Marital.Modules.MMDA.Api.MMDAs;
public record ContactInfo
{
    /// <summary>
    /// Primary phone number (required)
    /// Should follow Ghana format: +233XXXXXXXXX
    /// </summary>
    public string PhoneNumber { get; init; }

    /// <summary>
    /// Email address (optional)
    /// Must be valid email format if provided
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Secondary phone number (optional)
    /// For additional contact options
    /// </summary>
    public string? AlternatePhoneNumber { get; init; }

    /// <summary>
    /// Fax number (optional)
    /// Still used by some government offices
    /// </summary>
    public string? FaxNumber { get; init; }

    /// <summary>
    /// Official website URL (optional)
    /// For MMDAs and organizations
    /// </summary>
    public Uri? WebsiteUrl { get; init; }

    // ===============================================
    // CONSTRUCTORS
    // ===============================================

    /// <summary>
    /// Primary constructor - parameter names must match property names exactly
    /// </summary>
    public ContactInfo(
        string phoneNumber,
        string? email = null,
        string? alternatePhoneNumber = null,
        string? faxNumber = null,
        Uri? websiteUrl = null)
    {
        PhoneNumber = phoneNumber;
        Email = email;
        AlternatePhoneNumber = alternatePhoneNumber;
        FaxNumber = faxNumber;
        WebsiteUrl = websiteUrl;
    }

    // Note: Copy constructor removed - records automatically provide copy functionality via 'with' expressions

    /// <summary>
    /// Factory method that accepts Uri directly (matches constructor signature)
    /// </summary>
    public static ContactInfo Create(
        string phoneNumber,
        string? email = null,
        string? alternatePhoneNumber = null,
        string? faxNumber = null,
        Uri? websiteUrl = null)
    {
        return new ContactInfo(phoneNumber, email, alternatePhoneNumber, faxNumber, websiteUrl);
    }
 }

