using Application.Interface;
using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Authentication;
using Domain.Entity.Model.Inventory;
using Domain.Entity.Model.Master.Events;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Property;
using Domain.Entity.Model.User;
using Domain.Entity.Model.Vendor;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>,IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Country> Countries => Set<Country>();
        public DbSet<State> States => Set<State>();
        public DbSet<Citys> Cities => Set<Citys>();
        public DbSet<Destinations> Destinations => Set<Destinations>();
        public DbSet<DestinationMedia> DestinationMedia => Set<DestinationMedia>();
        public DbSet<AccommodationType> AccommodationTypes => Set<AccommodationType>();
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        //public DbSet<Property> Properties => Set<Property>();
        public DbSet<RoomTypeAmenity> RoomTypeAmenities => Set<RoomTypeAmenity>();
        public DbSet<UserDetails> UserDetails => Set<UserDetails>();
        public DbSet<UserAddresses> UserAddresses => Set<UserAddresses>();

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<RegistrationSession> RegistrationSessions => Set<RegistrationSession>();

        public DbSet<Vendors> Vendors => Set<Vendors>();
        public DbSet<VendorBankAccounts> VendorBankAccounts => Set<VendorBankAccounts>();
        public DbSet<VendorCommissionSettings> VendorCommissionSettings => Set<VendorCommissionSettings>();
        public DbSet<VendorDocuments> VendorDocuments => Set<VendorDocuments>();
        public DbSet<PasswordResetSession> PasswordResetSessions => Set<PasswordResetSession>();
        public DbSet<PropertyType> PropertyTypes { get; set; }
        public DbSet<Properties> Properties { get; set; }
        public DbSet<PropertyMedia> PropertyMedias { get; set; }
        public DbSet<PropertyAmenity> PropertyAmenities { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<PropertyPolicies> PropertyPolicies { get; set; }
        public DbSet<PropertyContacts> PropertyContacts { get; set; }



        public DbSet<Event> Events => Set<Event>();
        public DbSet<EventZone> EventZones => Set<EventZone>();
        public DbSet<PropertyEventMapping> PropertyEventMappings
    => Set<PropertyEventMapping>();
        public DbSet<EventDateRule> EventDateRules => Set<EventDateRule>();



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Citys>(e =>
            {
                e.Property(x => x.Latitude).HasPrecision(9, 6);
                e.Property(x => x.Longitude).HasPrecision(9, 6);
            });

            builder.Entity<RoomType>(entity =>
            {
                entity.ToTable("RoomTypes", "Inventory");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.RoomTypeName)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.RoomTypeCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .HasColumnType("nvarchar(max)");

                entity.Property(x => x.InventoryMode)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(x => x.MaxAdults)
                    .HasColumnType("smallint");

                entity.Property(x => x.MaxChildren)
                    .HasColumnType("smallint");

                entity.Property(x => x.TotalCapacity)
                    .HasColumnType("smallint");

                entity.Property(x => x.BedConfiguration)
                    .HasColumnType("nvarchar(max)");

                entity.Property(x => x.SizeSqFt)
                    .HasColumnType("decimal(10,2)");

                entity.Property(x => x.BaseOccupancy)
                    .HasColumnType("smallint");

                entity.Property(x => x.CreateAt)
                    .HasColumnName("CreatedAt")
                    .HasColumnType("datetime2(3)");

                entity.Ignore(x => x.CreateBy);
                entity.Ignore(x => x.UpdateAt);
                entity.Ignore(x => x.UpdateBy);

                entity.HasOne<AccommodationType>()
                    .WithMany()
                    .HasForeignKey(x => x.AccommodationTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #region
            builder.Entity<RoomTypeAmenity>(entity =>
            {
                entity.ToTable("RoomTypeAmenities", "Inventory");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.RoomTypeId)
                    .IsRequired();

                entity.Property(x => x.AmenityId)
                    .IsRequired();

                entity.Property(x => x.CreatedAt)
                    .HasColumnType("datetime2(3)");
                entity.HasOne<RoomType>()
    .WithMany()
    .HasForeignKey(x => x.RoomTypeId)
    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            builder.Entity<VendorCommissionSettings>()
                .Property(x => x.CommissionValue).HasPrecision(18, 2);

            builder.Entity<UserDetails>(e =>
            {
                e.ToTable("UserDetails");
                e.HasIndex(x => x.UserId).IsUnique();

                e.HasOne(x => x.User)
                    .WithOne(x => x.Details)
                    .HasForeignKey<UserDetails>(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                e.Property(x => x.DisplayName).HasMaxLength(200);
                e.Property(x => x.ProfileImageUrl).HasMaxLength(2048);
                e.Property(x => x.PreferredLanguage).HasMaxLength(10).IsRequired();
                e.Property(x => x.CountryCode).HasMaxLength(2);
                e.Property(x => x.Gender).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.RegistrationSource).HasConversion<string>().HasMaxLength(20);
            });

            builder.Entity<RefreshToken>(e =>
            {
                e.ToTable("RefreshTokens");
                e.HasKey(x => x.Id);

                e.HasIndex(x => x.TokenHash).IsUnique();
                e.HasIndex(x => x.UserId);
                e.HasIndex(x => x.FamilyId);

                e.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
                e.Property(x => x.CreatedByIp).HasMaxLength(64);
                e.Property(x => x.RevokedByIp).HasMaxLength(64);
                e.Property(x => x.UserAgent).HasMaxLength(256);
                e.Property(x => x.RevokeReason).HasMaxLength(50);
                e.Property(x => x.ReplacedByTokenHash).HasMaxLength(64);

                e.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<RegistrationSession>(e =>
            {
                e.ToTable("RegistrationSessions");
                e.HasKey(x => x.Id);

                e.HasIndex(x => new { x.NormalizedEmail, x.Provider });
                e.HasIndex(x => x.RegistrationTokenHash).IsUnique();
                e.HasIndex(x => x.ExpiresAtUtc);

                e.Property(x => x.Email).HasMaxLength(254).IsRequired();
                e.Property(x => x.NormalizedEmail).HasMaxLength(254).IsRequired();
                e.Property(x => x.Provider).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.ProviderUserId).HasMaxLength(128);
                e.Property(x => x.FirstName).HasMaxLength(100);
                e.Property(x => x.LastName).HasMaxLength(100);
                e.Property(x => x.ProfileImageUrl).HasMaxLength(2048);
                e.Property(x => x.OtpHash).HasMaxLength(64);
                e.Property(x => x.RegistrationTokenHash).HasMaxLength(64);
                e.Property(x => x.CreatedByIp).HasMaxLength(64);
            });

            // OnModelCreating
            builder.Entity<Event>(e =>
            {
                e.HasIndex(x => x.EventCode).IsUnique();
                e.HasOne(x => x.Destination).WithMany()
                 .HasForeignKey(x => x.DestinationId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<EventZone>(e =>
            {
                e.ToTable("EventZones", "Events");

                e.Property(x => x.CreateAt)
                    .HasColumnName("CreatedAt")
                    .HasColumnType("datetime2(3)");

                e.Ignore(x => x.CreateBy);
                e.Ignore(x => x.UpdateAt);
                e.Ignore(x => x.UpdateBy);

                e.Property(x => x.Latitude).HasPrecision(9, 6);
                e.Property(x => x.Longitude).HasPrecision(9, 6);

                e.HasIndex(x => new { x.EventId, x.ZoneCode })
                    .IsUnique();

                e.HasOne(x => x.Event)
                    .WithMany()
                    .HasForeignKey(x => x.EventId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }


        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAudit();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAudit();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAudit()
        {
            var now = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<BaseDbModel>())
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreateAt = now;
                else if (entry.State == EntityState.Modified)
                    entry.Entity.UpdateAt = now;
            }
        }
    }
}