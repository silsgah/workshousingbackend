
namespace Marital.Modules.MMDA.Api.MMDAs;

/// <summary>
/// All 16 administrative regions of Ghana
/// Based on the current regional structure as of 2024
/// </summary>
public enum Region
{
    /// <summary>
    /// Greater Accra Region - Capital region, includes Accra
    /// Regional Capital: Accra
    /// </summary>
    GreaterAccra = 1,

    /// <summary>
    /// Ashanti Region - Largest region by population, includes Kumasi
    /// Regional Capital: Kumasi
    /// </summary>
    Ashanti = 2,

    /// <summary>
    /// Western Region - Coastal region, oil and mining
    /// Regional Capital: Sekondi-Takoradi
    /// </summary>
    Western = 3,

    /// <summary>
    /// Central Region - Coastal region, includes Cape Coast
    /// Regional Capital: Cape Coast
    /// </summary>
    Central = 4,

    /// <summary>
    /// Eastern Region - Mountainous region
    /// Regional Capital: Koforidua
    /// </summary>
    Eastern = 5,

    /// <summary>
    /// Volta Region - Eastern border region
    /// Regional Capital: Ho
    /// </summary>
    Volta = 6,

    /// <summary>
    /// Northern Region - Largest region by area
    /// Regional Capital: Tamale
    /// </summary>
    Northern = 7,

    /// <summary>
    /// Upper East Region - Northeastern region
    /// Regional Capital: Bolgatanga
    /// </summary>
    UpperEast = 8,

    /// <summary>
    /// Upper West Region - Northwestern region
    /// Regional Capital: Wa
    /// </summary>
    UpperWest = 9,

    /// <summary>
    /// Brong Ahafo Region (now split into multiple regions)
    /// Regional Capital: Sunyani
    /// </summary>
    BrongAhafo = 10,

    /// <summary>
    /// Western North Region - Created from Western Region in 2019
    /// Regional Capital: Sefwi Wiawso
    /// </summary>
    WesternNorth = 11,

    /// <summary>
    /// Ahafo Region - Created from Brong Ahafo Region in 2019
    /// Regional Capital: Goaso
    /// </summary>
    Ahafo = 12,

    /// <summary>
    /// Bono Region - Created from Brong Ahafo Region in 2019
    /// Regional Capital: Sunyani
    /// </summary>
    Bono = 13,

    /// <summary>
    /// Bono East Region - Created from Brong Ahafo Region in 2019
    /// Regional Capital: Techiman
    /// </summary>
    BonoEast = 14,

    /// <summary>
    /// Oti Region - Created from Volta Region in 2019
    /// Regional Capital: Dambai
    /// </summary>
    Oti = 15,

    /// <summary>
    /// Savannah Region - Created from Northern Region in 2019
    /// Regional Capital: Damongo
    /// </summary>
    Savannah = 16,

    /// <summary>
    /// North East Region - Created from Northern Region in 2019
    /// Regional Capital: Nalerigu
    /// </summary>
    NorthEast = 17
}

/// <summary>
/// Extension methods for Region enum
/// Provides display names and regional information
/// </summary>
public static class RegionExtensions
{
    /// <summary>
    /// Gets the display name for the region
    /// </summary>
    public static string GetDisplayName(this Region region)
    {
        return region switch
        {
            Region.GreaterAccra => "Greater Accra",
            Region.Ashanti => "Ashanti",
            Region.Western => "Western",
            Region.Central => "Central",
            Region.Eastern => "Eastern",
            Region.Volta => "Volta",
            Region.Northern => "Northern",
            Region.UpperEast => "Upper East",
            Region.UpperWest => "Upper West",
            Region.BrongAhafo => "Brong Ahafo",
            Region.WesternNorth => "Western North",
            Region.Ahafo => "Ahafo",
            Region.Bono => "Bono",
            Region.BonoEast => "Bono East",
            Region.Oti => "Oti",
            Region.Savannah => "Savannah",
            Region.NorthEast => "North East",
            _ => region.ToString()
        };
    }

    /// <summary>
    /// Gets the regional capital for the region
    /// </summary>
    public static string GetRegionalCapital(this Region region)
    {
        return region switch
        {
            Region.GreaterAccra => "Accra",
            Region.Ashanti => "Kumasi",
            Region.Western => "Sekondi-Takoradi",
            Region.Central => "Cape Coast",
            Region.Eastern => "Koforidua",
            Region.Volta => "Ho",
            Region.Northern => "Tamale",
            Region.UpperEast => "Bolgatanga",
            Region.UpperWest => "Wa",
            Region.BrongAhafo => "Sunyani",
            Region.WesternNorth => "Sefwi Wiawso",
            Region.Ahafo => "Goaso",
            Region.Bono => "Sunyani",
            Region.BonoEast => "Techiman",
            Region.Oti => "Dambai",
            Region.Savannah => "Damongo",
            Region.NorthEast => "Nalerigu",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Gets the postal code prefix for the region (Ghana Post GPS)
    /// </summary>
    public static string GetPostalPrefix(this Region region)
    {
        return region switch
        {
            Region.GreaterAccra => "GA",
            Region.Ashanti => "AK",
            Region.Western => "WP",
            Region.Central => "CP",
            Region.Eastern => "EP",
            Region.Volta => "VR",
            Region.Northern => "NP",
            Region.UpperEast => "UE",
            Region.UpperWest => "UW",
            Region.BrongAhafo => "BA",
            Region.WesternNorth => "WN",
            Region.Ahafo => "AF",
            Region.Bono => "BE",
            Region.BonoEast => "BF",
            Region.Oti => "OT",
            Region.Savannah => "SV",
            Region.NorthEast => "NE",
            _ => "XX"
        };
    }

    /// <summary>
    /// Gets all regions as a list for dropdowns
    /// </summary>
    public static IEnumerable<(Region Value, string DisplayName)> GetAllRegions()
    {
        return Enum.GetValues<Region>()
            .Select(region => (Value: region, DisplayName: region.GetDisplayName()))
            .OrderBy(x => x.DisplayName);
    }

    /// <summary>
    /// Parses a region name string to Region enum
    /// Case-insensitive matching
    /// </summary>
    public static Region? ParseRegion(string regionName)
    {
        if (string.IsNullOrWhiteSpace(regionName))
        {
            return null;
        }

        foreach (Region region in Enum.GetValues<Region>())
        {
            if (region.GetDisplayName().Equals(regionName, StringComparison.OrdinalIgnoreCase) ||
                region.ToString().Equals(regionName, StringComparison.OrdinalIgnoreCase))
            {
                return region;
            }
        }

        return null;
    }

    /// <summary>
    /// Validates if a region name is valid
    /// </summary>
    public static bool IsValidRegion(string regionName)
    {
        return ParseRegion(regionName).HasValue;
    }

    /// <summary>
    /// Gets regions that were created in 2019 (new regions)
    /// </summary>
    public static IEnumerable<Region> GetNewRegions()
    {
        return new[]
        {
                Region.WesternNorth,
                Region.Ahafo,
                Region.Bono,
                Region.BonoEast,
                Region.Oti,
                Region.Savannah,
                Region.NorthEast
            };
    }

    /// <summary>
    /// Gets the original 10 regions (before 2019 expansion)
    /// </summary>
    public static IEnumerable<Region> GetOriginalRegions()
    {
        return new[]
        {
                Region.GreaterAccra,
                Region.Ashanti,
                Region.Western,
                Region.Central,
                Region.Eastern,
                Region.Volta,
                Region.Northern,
                Region.UpperEast,
                Region.UpperWest,
                Region.BrongAhafo
            };
    }
}

/// <summary>
/// Region information data class
/// For more detailed regional information
/// </summary>
public record RegionInfo
{
    public Region Region { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string Capital { get; init; } = string.Empty;
    public string PostalPrefix { get; init; } = string.Empty;
    public bool IsNewRegion { get; init; } // Created in 2019
    public string? ParentRegion { get; init; } // Original region it was created from

    public static RegionInfo FromRegion(Region region)
    {
        IEnumerable<Region> newRegions = RegionExtensions.GetNewRegions();
        string? parentRegion = region switch
        {
            Region.WesternNorth => "Western",
            Region.Ahafo => "Brong Ahafo",
            Region.Bono => "Brong Ahafo",
            Region.BonoEast => "Brong Ahafo",
            Region.Oti => "Volta",
            Region.Savannah => "Northern",
            Region.NorthEast => "Northern",
            _ => null
        };

        return new RegionInfo
        {
            Region = region,
            DisplayName = region.GetDisplayName(),
            Capital = region.GetRegionalCapital(),
            PostalPrefix = region.GetPostalPrefix(),
            IsNewRegion = newRegions.Contains(region),
            ParentRegion = parentRegion
        };
    }
}
