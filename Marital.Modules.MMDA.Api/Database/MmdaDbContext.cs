
using Marital.Modules.MMDA.Api.MMDAs;
using Microsoft.EntityFrameworkCore;


namespace Marital.Modules.MMDA.Api.Database;
public sealed class MmdaDbContext(DbContextOptions<MmdaDbContext> options) : DbContext(options)
{
    internal DbSet<Mmda> Mmda { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Mmda);
        ConfigureMmdaEntity(modelBuilder);
        SeedInitialData(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }
    private static void ConfigureMmdaEntity(ModelBuilder modelBuilder)
    {
        Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Mmda> mmdaEntity = modelBuilder.Entity<Mmda>();

        // =================== INDEXES ===================

        // Unique index on MMDA code
        mmdaEntity.HasIndex(m => m.Code)
            .IsUnique()
            .HasDatabaseName("IX_Mmda_Code");

        // Index on Name for searches
        mmdaEntity.HasIndex(m => m.Name)
            .HasDatabaseName("IX_Mmda_Name");

        // Index on Region for filtering
        mmdaEntity.HasIndex(m => m.Region)
            .HasDatabaseName("IX_Mmda_Region");

        // Index on Type for filtering  
        mmdaEntity.HasIndex(m => m.Type)
            .HasDatabaseName("IX_Mmda_Type");

        // Index on Status for active/inactive queries
        mmdaEntity.HasIndex(m => m.Status)
            .HasDatabaseName("IX_Mmda_Status");

        // =============== MODERN CHECK CONSTRAINTS ===============

        // Configure table with check constraints using ToTable
        mmdaEntity.ToTable(t =>
        {
            // MMDA Code format validation (2-6 characters, uppercase)
            t.HasCheckConstraint("CK_Mmda_Code_Format",
                "LENGTH(\"code\") BETWEEN 2 AND 6 AND \"code\" = UPPER(\"code\")");

            // Established date not in future
            t.HasCheckConstraint("CK_Mmda_EstablishedDate",
                "\"established_date\" <= NOW()");
        });

        // ============== OWNED TYPE CONFIGS ===============

        // Configure ContactInfo
        mmdaEntity.OwnsOne(e => e.ContactInfo, contactInfo =>
        {
            contactInfo.Property(ci => ci.PhoneNumber)
                .HasMaxLength(20)
                .IsRequired();

            contactInfo.Property(ci => ci.Email)
                .HasMaxLength(255);

            contactInfo.Property(ci => ci.AlternatePhoneNumber)
                .HasMaxLength(20);

            contactInfo.Property(ci => ci.FaxNumber)
                .HasMaxLength(20);

            contactInfo.Property(ci => ci.WebsiteUrl)
                .HasConversion(
                    uri => uri != null ? uri.ToString() : null,
                    str => !string.IsNullOrEmpty(str) ? new Uri(str) : null)
                .HasMaxLength(500);

            // Indexes on ContactInfo
            contactInfo.HasIndex(ci => ci.PhoneNumber)
                .HasDatabaseName("IX_ContactInfo_PhoneNumber");

            contactInfo.HasIndex(ci => ci.Email)
                .HasDatabaseName("IX_ContactInfo_Email");

            // Check constraints for ContactInfo using ToTable
            contactInfo.ToTable(t =>
            {
                // Ghana phone number format validation
                t.HasCheckConstraint("CK_ContactInfo_PhoneNumber_Format",
                    "\"contact_info_phone_number\" LIKE '+233%' AND LENGTH(\"contact_info_phone_number\") >= 13");

                // Email format validation (basic)
                t.HasCheckConstraint("CK_ContactInfo_Email_Format",
                    "\"contact_info_email\" IS NULL OR \"contact_info_email\" LIKE '%@%.%'");
            });
        });

        // Configure Address
        mmdaEntity.OwnsOne(e => e.Address, address =>
        {
            address.Property(a => a.Street)
                .HasMaxLength(200)
                .IsRequired();

            address.Property(a => a.City)
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.Region)
                .HasMaxLength(50)
                .IsRequired();

            address.Property(a => a.PostalCode)
                .HasMaxLength(20);

            address.Property(a => a.District)
                .HasMaxLength(100);

            address.Property(a => a.AdditionalInfo)
                .HasMaxLength(500);

            // Indexes on Address
            address.HasIndex(a => a.City)
                .HasDatabaseName("IX_Address_City");

            address.HasIndex(a => a.Region)
                .HasDatabaseName("IX_Address_Region");
        });
    }
    private static void SeedInitialData(ModelBuilder modelBuilder)
    {
        // ================ SEED DATA ================

        var amaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var kmaId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var stmaId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        modelBuilder.Entity<Mmda>().HasData(
            new
            {
                Id = amaId,
                Name = "Accra Metropolitan Assembly",
                Code = "AMA",
                Type = MMDAType.MetropolitanAssembly,
                Region = Region.GreaterAccra,
                Status = MMDAStatus.Active,
                EstablishedDate = new DateTime(1988, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = kmaId,
                Name = "Kumasi Metropolitan Assembly",
                Code = "KMA",
                Type = MMDAType.MetropolitanAssembly,
                Region = Region.Ashanti,
                Status = MMDAStatus.Active,
                EstablishedDate = new DateTime(1988, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = stmaId,
                Name = "Sekondi-Takoradi Metropolitan Assembly",
                Code = "STMA",
                Type = MMDAType.MetropolitanAssembly,
                Region = Region.Western,
                Status = MMDAStatus.Active,
                EstablishedDate = new DateTime(1988, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed owned types separately (EF Core requirement)
        modelBuilder.Entity<Mmda>().OwnsOne(m => m.ContactInfo).HasData(
            new
            {
                MmdaId = amaId,
                PhoneNumber = "+233302123456",
                Email = "info@ama.gov.gh"
            },
            new
            {
                MmdaId = kmaId,
                PhoneNumber = "+233322123456",
                Email = "info@kma.gov.gh"
            },
            new
            {
                MmdaId = stmaId,
                PhoneNumber = "+233312123456",
                Email = "info@stma.gov.gh"
            }
        );

        modelBuilder.Entity<Mmda>().OwnsOne(m => m.Address).HasData(
            new
            {
                MmdaId = amaId,
                Street = "City Hall, High Street",
                City = "Accra",
                Region = "Greater Accra",
                PostalCode = "GA-123-4567"
            },
            new
            {
                MmdaId = kmaId,
                Street = "Kejetia, Kumasi",
                City = "Kumasi",
                Region = "Ashanti",
                PostalCode = "AK-123-4567"
            },
            new
            {
                MmdaId = stmaId,
                Street = "Sekondi-Takoradi",
                City = "Sekondi-Takoradi",
                Region = "Western",
                PostalCode = "WP-123-4567"
            }
        );
    }

}
