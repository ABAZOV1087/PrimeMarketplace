using Microsoft.EntityFrameworkCore;
using PrimeMarketplace.Api.Models;

namespace PrimeMarketplace.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<PickupPoint> PickupPoints => Set<PickupPoint>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Login)
            .IsUnique();

        modelBuilder.Entity<Favorite>()
            .HasIndex(f => new { f.UserId, f.ProductId })
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPriceAtPurchase)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "User" },
            new Role { Id = 2, Name = "Admin" }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Login = "admin",
                PasswordHash = "240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9",
                RoleId = 2
            }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Продукты" },
            new Category { Id = 2, Name = "Электроника" },
            new Category { Id = 3, Name = "Одежда" }
        );

        modelBuilder.Entity<PickupPoint>().HasData(
            new PickupPoint { Id = 1, Address = "г. Москва, ул. Тверская, д. 12", WorkingHours = "09:00 - 21:00" },
            new PickupPoint { Id = 2, Address = "г. Москва, Ленинградское ш., д. 45", WorkingHours = "10:00 - 22:00" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Сыр Камамбер", Price = 499m, Description = "Фермерский камамбер с белой плесенью, 125 г", CategoryId = 1, ImagePath = "camembert.png", StockQuantity = 20, PackQuantity = 1, IsAvailable = true },
            new Product { Id = 2, Name = "Лапша Доширак Говядина", Price = 79m, Description = "Классическая острая лапша быстрого приготовления", CategoryId = 1, ImagePath = "doshirak.png", StockQuantity = 100, PackQuantity = 1, IsAvailable = true },
            new Product { Id = 3, Name = "Механическая клавиатура", Price = 4590m, Description = "Игровая клавиатура с подсветкой", CategoryId = 2, ImagePath = "keyboard.png", StockQuantity = 5, PackQuantity = 1, IsAvailable = true }
        );
    }
}
