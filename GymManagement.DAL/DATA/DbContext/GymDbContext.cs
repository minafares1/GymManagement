using GymManagement.DAL.DATA.Configurations;
using GymManagement.DAL.DATA.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.DATA.DbContext
{

    public class GymDbContext : IdentityDbContext<ApplicationUser>
    {
        //Dependency Injection
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PlanConfigurations).Assembly);

            modelBuilder.Entity<ApplicationUser>(a =>
            {
                a.Property(x => x.FirstName).HasColumnType("varchar").HasMaxLength(50);
                a.Property(x => x.LastName).HasColumnType("varchar").HasMaxLength(50);
            });
        }

        public DbSet<Plan> Plans { get; set; }

       // public DbSet<GymUser> GymUsers { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }

    }
}
