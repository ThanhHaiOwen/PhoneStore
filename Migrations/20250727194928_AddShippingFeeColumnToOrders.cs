using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    public partial class AddShippingFeeColumnToOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(2452));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(2489));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(2490));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3267), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3268) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3290), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3290) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3294), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3294) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3297), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3297) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3309), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3310) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3315), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3315) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3321), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3321) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3324), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3325) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3328), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3328) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3333), new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3334) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3101));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3112));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3126));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3127));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3128));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3131));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3131));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3132));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3136));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3137));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 49, 27, 419, DateTimeKind.Local).AddTicks(3140));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5197));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5197));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5648), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5648) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5674), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5675) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5681), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5681) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5683), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5683) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5690), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5691) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5696), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5696) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5699), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5699) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5701), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5701) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5706), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5706) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5710), new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5710) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5598));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5604));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5605));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5606));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5607));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5613));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5614));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5614));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5615));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5616));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 2, 1, 42, 131, DateTimeKind.Local).AddTicks(5616));
        }
    }
}
