using LocalBuka.Domain.Entities;
using LocalBuka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LocalBuka.Infrastructure.Seeding;

public static class Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Restaurants.AnyAsync()) return;

        string[] names = ["Mama Nkechi", "Iya Basira", "Oga Tunde", "Aunty Bisi", "Mallam Sani",
            "Chef Efe", "Mama Calabar", "Baba Ibadan", "Madam Ngozi", "Hajiya Amina"];
        (string Name, string[] Cuisines, string Food)[] kinds =
        [
            ("Buka", ["Nigerian", "Swallow"], "amala, pounded yam and rich soups"),
            ("Suya Spot", ["Suya and Grill"], "smoky beef suya and grilled fish"),
            ("Jollof House", ["Jollof", "Nigerian"], "party jollof with chicken and dodo"),
            ("Pepper Soup Joint", ["Pepper Soup"], "hot catfish and goat meat pepper soup"),
            ("Bistro", ["Continental", "Desserts"], "pasta, salads and sweet treats")
        ];
        string[] areas = ["Yaba, Lagos", "Bodija, Ibadan", "Wuse, Abuja", "Lekki, Lagos",
            "GRA, Port Harcourt", "Independence Layout, Enugu", "Sabon Gari, Kano"];
        string[][] diets = [["Halal"], ["Vegetarian"], ["Halal", "Gluten-free"], ["Vegan", "Vegetarian"]];

        var i = 0;
        foreach (var name in names)
        foreach (var kind in kinds)
        {
            var area = areas[i % areas.Length];
            db.Restaurants.Add(new Restaurant
            {
                Name = $"{name} {kind.Name}",
                ImageUrl = $"https://picsum.photos/seed/buka{i}/600/400",
                Description = $"Serving {kind.Food} in {area}.",
                Cuisines = [.. kind.Cuisines],
                DietaryOptions = [.. diets[(i * 3 + i / 5) % diets.Length]],
                PriceTier = 1 + (i / 3) % 4,
                Rating = 3.0 + (i * 7 % 21) / 10.0,
                DeliveryTimeMinutes = 15 + i * 11 % 46,
                IsOpen = i % 4 != 0
            });
            i++;
        }
        await db.SaveChangesAsync();
    }
}
