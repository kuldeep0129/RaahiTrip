using Domain.Entity.Model.Master.Geography;
using Microsoft.EntityFrameworkCore;
using Domain.Entity.Model.Vendor;

namespace Application.Interface
{
    public interface IApplicationDbContext
    {
        DbSet<Country> Countries { get; }
        DbSet<State> States { get; }
        DbSet<Citys> Cities { get; }
        DbSet<Destinations> Destinations { get; }
        DbSet<DestinationMedia> DestinationMedia { get; }
        DbSet<Vendors> Vendors { get; }
        DbSet<VendorBankAccounts> VendorBankAccounts { get; }
        DbSet<VendorCommissionSettings> VendorCommissionSettings { get; }
        DbSet<VendorDocuments> VendorDocuments { get; }


        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}