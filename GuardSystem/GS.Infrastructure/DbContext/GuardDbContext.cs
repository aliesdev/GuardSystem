using GS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GS.Infrastructure.DbContext
{
    public class GuardDbContext : DbContext
    {
        public GuardDbContext(DbContextOptions<GuardDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Guest> Guests { get; set; } = null!;
        public DbSet<Visit> Visits { get; set; } = null!;
        public DbSet<Package> Packages { get; set; } = null!;
        public DbSet<MailItem> MailItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // می‌توانید پیکربندی Fluent API را اینجا اضافه کنید، مثل روابط و constraints
            modelBuilder.Entity<Visit>()
                .HasOne(v => v.Guest)
                .WithMany() // در این مدل ساده Guest هیچ collection ای از Visitها ندارد
                .HasForeignKey(v => v.GuestId);
        }
    }
}
