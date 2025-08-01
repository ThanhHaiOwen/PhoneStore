using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    public partial class AddSpecificationsAndUpdatedAtToInventoryReceipt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(7919));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(7946));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(7948));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8493), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8494) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8506), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8507) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8512), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8513) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8516), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8517) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8522), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8522) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8525), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8526) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8529), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8530) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8533), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8534) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8537), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8538) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8541), new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8542) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8438));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8442));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8444));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8447));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8449));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8450));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8452));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8453));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8455));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8456));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 52, 13, 68, DateTimeKind.Local).AddTicks(8457));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7455));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7475));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7477));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7801), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7801) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7814), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7815) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7820), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7820) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7826), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7827) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7830), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7830) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7835), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7835) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7839), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7840) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7843), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7843) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7846), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7847) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7849), new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7850) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7756));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7761));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7763));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7765));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7766));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7768));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7769));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7770));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7772));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7773));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 8, 12, 47, 52, 554, DateTimeKind.Local).AddTicks(7774));
        }
    }
}
