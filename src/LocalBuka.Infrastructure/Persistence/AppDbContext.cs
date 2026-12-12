using LocalBuka.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalBuka.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Email).HasMaxLength(200);
            entity.Property(user => user.FullName).HasMaxLength(100);
        });

        builder.Entity<Review>(entity =>
        {
            entity.Property(review => review.Comment).HasMaxLength(1000);
            entity.HasOne(review => review.User).WithMany().HasForeignKey(review => review.UserId);
            entity.HasOne<Restaurant>().WithMany().HasForeignKey(review => review.RestaurantId);
            entity.HasIndex(review => new { review.RestaurantId, review.CreatedAt });
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Review_Rating",
                "Rating BETWEEN 1 AND 5"));
        });

        builder.Entity<Restaurant>(entity =>
        {
            entity.Property(restaurant => restaurant.Name).HasMaxLength(120);
            entity.HasIndex(restaurant => restaurant.Rating);
            entity.HasIndex(restaurant => restaurant.DeliveryTimeMinutes);
            entity.HasIndex(restaurant => restaurant.PriceTier);
        });
    }
}
