using BloodDonationPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<BloodRequest> BloodRequests => Set<BloodRequest>();
    }

    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext ctx)
        {
            if (!ctx.Donors.Any())
            {
                ctx.Donors.AddRange(new List<Donor>{
                    new Donor { FullName="Aarav Patel", Email="aarav@example.com", Phone="9876543210", City="Mumbai", BloodGroup=BloodGroup.BPositive, IsAvailable=true },
                    new Donor { FullName="Priya Sharma", Email="priya@example.com", Phone="9876501234", City="Pune", BloodGroup=BloodGroup.OPositive, IsAvailable=true },
                    new Donor { FullName="Rahul Kumar", Email="rahul@example.com", Phone="9876512345", City="Delhi", BloodGroup=BloodGroup.ANegative, IsAvailable=true }
                });
            }

            if (!ctx.BloodRequests.Any())
            {
                ctx.BloodRequests.AddRange(new List<BloodRequest>{
                    new BloodRequest { PatientName="Mr. Singh", Hospital="City Hospital", City="Mumbai", BloodGroup=BloodGroup.BPositive, UnitsNeeded=2, ContactPhone="9000000001", NeededBy=DateTime.Today.AddDays(3) },
                    new BloodRequest { PatientName="Mrs. Rao", Hospital="Care Hospital", City="Pune", BloodGroup=BloodGroup.OPositive, UnitsNeeded=1, ContactPhone="9000000002", NeededBy=DateTime.Today.AddDays(1) }
                });
            }

            ctx.SaveChanges();
        }
    }
}
