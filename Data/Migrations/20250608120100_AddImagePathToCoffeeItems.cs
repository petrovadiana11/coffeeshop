using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeShopApp.Data.Migrations;

/// <summary>
/// Добавляет колонку ImagePath в таблицу CoffeeItems для хранения пути к фото товара.
/// Для существующих баз, созданных до этого обновления, колонка также добавляется
/// автоматически при старте через DatabaseInitializer.
/// </summary>
public partial class AddImagePathToCoffeeItems : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImagePath",
            table: "CoffeeItems",
            type: "TEXT",
            maxLength: 500,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ImagePath",
            table: "CoffeeItems");
    }
}
