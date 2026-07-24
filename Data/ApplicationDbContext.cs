using HostelManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace HostelManagementSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {


        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }




        public DbSet<Hostel> Hostels { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<Bed> Beds { get; set; }

        public DbSet<Resident> Residents { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<OwnerRequest> OwnerRequests { get; set; }




        protected override void OnModelCreating(
            ModelBuilder builder)
        {

            base.OnModelCreating(builder);



            builder.Entity<Hostel>()
                .HasOne(h => h.Owner)
                .WithMany()
                .HasForeignKey(h => h.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);




            builder.Entity<Room>()
                .HasOne(r => r.Hostel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HostelId)
                .OnDelete(DeleteBehavior.Cascade);




            builder.Entity<Resident>()
                .HasOne(r => r.Hostel)
                .WithMany(h => h.Residents)
                .HasForeignKey(r => r.HostelId)
                .OnDelete(DeleteBehavior.Cascade);




            builder.Entity<Bed>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Beds)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);




            builder.Entity<Resident>()
                .HasOne(r => r.Bed)
                .WithOne(b => b.Resident)
                .HasForeignKey<Resident>(r => r.BedId)
                .OnDelete(DeleteBehavior.Restrict);




            builder.Entity<Payment>()
                .HasOne(p => p.Resident)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => p.ResidentId)
                .OnDelete(DeleteBehavior.Cascade);




            builder.Entity<Resident>()
                .Property(x => x.MonthlyRent)
                .HasPrecision(18, 2);



            builder.Entity<Payment>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

        }

    }
}