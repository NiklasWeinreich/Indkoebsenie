using IndkoebsGenieBackend.Database.Entitites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IndkoebsGenieBackend.Database.DatabaseContext
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<ShoppingList> ShoppingLists { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();


            modelBuilder.Entity<ShoppingList>()
                .HasMany(s => s.users)
                .WithMany();

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Firstname = "Niklas",
                    LastName = "Hansen",
                    Email = "NiklasWeinreichhansen@hotmail.com",
                    PasswordHash = "hashedpassword1",
                    Address = "Some Address 1",
                    City = "Some City 1"
                });
        }
    }
}

