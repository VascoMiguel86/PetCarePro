using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) :
    DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Pet> Pets => Set<Pet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, Name = "Acme BV", Address = "Hoofdstraat 1", Zipcode = "1234AB", City = "Amsterdam" },
            new Client { Id = 2, Name = "Widgets Nv", Address = "Keizersgracht 42", Zipcode = "5678 CD", City = "Rotterdam" },
            new Client { Id = 3, Name = "Gadgets BV", Address = "MArkt 7", Zipcode = "9012 EF", City = "Utrecht" }
        );

        _ = modelBuilder.Entity<Pet>().HasData(
           new { Id = 1, Name = "Bello", Species = "Hond", OwnerId = 1 },
           new { Id = 2, Name = "Minoes", Species = "Kat", OwnerId = 2 }
        );
    }
}
