using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =========================
        // TABLES
        // =========================

        public DbSet<Hostel> Hostels { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<Bed> Beds { get; set; }

        public DbSet<Resident> Residents { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<OwnerRequest> OwnerRequests { get; set; }

        public DbSet<Notice> Notices { get; set; }

        public DbSet<SupportMessage> SupportMessages { get; set; }

        public DbSet<Rule> Rules { get; set; }

        public DbSet<DailyMenu> DailyMenus { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =========================
            // OWNER -> HOSTEL
            // =========================

            builder.Entity<Hostel>()
                .HasOne(h => h.Owner)
                .WithMany(o => o.Hostels)
                .HasForeignKey(h => h.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================
            // HOSTEL -> ROOM
            // =========================

            builder.Entity<Room>()
                .HasOne(r => r.Hostel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HostelId)
                .OnDelete(DeleteBehavior.Cascade);


            // =========================
            // ROOM -> BED
            // =========================

            builder.Entity<Bed>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Beds)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);


            // =========================
            // BED -> RESIDENT
            // =========================

            builder.Entity<Resident>()
                .HasOne(r => r.Bed)
                .WithOne(b => b.Resident)
                .HasForeignKey<Resident>(r => r.BedId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================
            // HOSTEL -> RESIDENT
            // =========================

            builder.Entity<Resident>()
                .HasOne(r => r.Hostel)
                .WithMany(h => h.Residents)
                .HasForeignKey(r => r.HostelId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================
            // PAYMENT -> RESIDENT
            // =========================

            builder.Entity<Payment>()
                .HasOne(p => p.Resident)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => p.ResidentId)
                .OnDelete(DeleteBehavior.Cascade);


            // =========================
            // PAYMENT -> HOSTEL
            // =========================

            builder.Entity<Payment>()
                .HasOne(p => p.Hostel)
                .WithMany()
                .HasForeignKey(p => p.HostelId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================
            // RULE -> HOSTEL
            // =========================

            builder.Entity<Rule>()
                .HasOne(r => r.Hostel)
                .WithMany()
                .HasForeignKey(r => r.HostelId)
                .OnDelete(DeleteBehavior.Cascade);


            // =========================
            // DAILY MENU -> HOSTEL
            // =========================

            builder.Entity<DailyMenu>()
                .HasOne(m => m.Hostel)
                .WithMany()
                .HasForeignKey(m => m.HostelId)
                .OnDelete(DeleteBehavior.Cascade);


            // =========================
            // PAYMENT IDENTITY
            // =========================

            builder.Entity<Payment>()
                .HasKey(p => p.Id);

            builder.Entity<Payment>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd();


            // =========================
            // DECIMAL PRECISION
            // =========================

            builder.Entity<Room>()
                .Property(x => x.MonthlyRent)
                .HasPrecision(18, 2);

            builder.Entity<Resident>()
                .Property(x => x.MonthlyRent)
                .HasPrecision(18, 2);

            builder.Entity<Resident>()
                .Property(x => x.SecurityDeposit)
                .HasPrecision(18, 2);

            builder.Entity<Payment>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);
        }
    }
}