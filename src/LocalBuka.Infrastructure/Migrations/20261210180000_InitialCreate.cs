using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore;
using LocalBuka.Infrastructure.Persistence;

#nullable disable

namespace LocalBuka.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261210180000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        new AppDbContextModelSnapshot().BuildModelForMigration(modelBuilder);

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Restaurants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                Cuisines = table.Column<string>(type: "TEXT", nullable: false),
                DietaryOptions = table.Column<string>(type: "TEXT", nullable: false),
                PriceTier = table.Column<int>(type: "INTEGER", nullable: false),
                Rating = table.Column<double>(type: "REAL", nullable: false),
                DeliveryTimeMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                IsOpen = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Restaurants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Reviews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                RestaurantId = table.Column<Guid>(type: "TEXT", nullable: false),
                Rating = table.Column<int>(type: "INTEGER", nullable: false),
                Comment = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reviews", x => x.Id);
                table.CheckConstraint("CK_Review_Rating", "Rating BETWEEN 1 AND 5");
                table.ForeignKey(
                    name: "FK_Reviews_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Reviews_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Restaurants_DeliveryTimeMinutes",
            table: "Restaurants",
            column: "DeliveryTimeMinutes");
        migrationBuilder.CreateIndex(
            name: "IX_Restaurants_PriceTier",
            table: "Restaurants",
            column: "PriceTier");
        migrationBuilder.CreateIndex(
            name: "IX_Restaurants_Rating",
            table: "Restaurants",
            column: "Rating");
        migrationBuilder.CreateIndex(
            name: "IX_Reviews_RestaurantId_CreatedAt",
            table: "Reviews",
            columns: ["RestaurantId", "CreatedAt"]);
        migrationBuilder.CreateIndex(
            name: "IX_Reviews_UserId",
            table: "Reviews",
            column: "UserId");
        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Reviews");
        migrationBuilder.DropTable(name: "Restaurants");
        migrationBuilder.DropTable(name: "Users");
    }
}
