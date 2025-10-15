using cook_back.Models;
using Microsoft.EntityFrameworkCore;

namespace cook_back.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Recipie> Recipies { get; set; }
        public DbSet<Ingridient> Ingridients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recipie>()
                 .HasMany(r => r.Ingridients)
                 .WithMany(i => i.Recipies)
                 .UsingEntity(j => j.ToTable("RecipieIngridients"));

            //modelBuilder.Entity<Recipie>()
            //    .HasOne(r => r.Author)
            //    .WithMany(u => u.Recipies)
            //    .HasForeignKey(r => r.AuthorId)
            //    .OnDelete(DeleteBehavior.SetNull);

            //modelBuilder.Entity<Ingridient>()
            //    .Property(i => i.Quantity)
            //    .HasPrecision(5, 2);
        }

    }
}
