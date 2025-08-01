using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    public partial class AddAvatarToUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarPath",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2100));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2130));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2131));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2545), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2545) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2559), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2560) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2564), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2564) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2567), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2568) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2570), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2570) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2573), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2573) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2576), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2576) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2577), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2578) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2583), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2583) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2592), new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2593) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2404));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2483));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2493));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2494));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2494));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2495));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2496));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2498));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2499));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2501));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 25, 10, 27, 55, 648, DateTimeKind.Local).AddTicks(2503));

            migrationBuilder.UpdateData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 7, 25, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 7, 25, 0, 0, 0, 0, DateTimeKind.Local) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarPath",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9293));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9322));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9323));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9641), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9642) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9650), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9651) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9656), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9657) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9659), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9660) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9662), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9663) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9666), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9666) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9671), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9671) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9675), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9676) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9679), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9679) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9681), new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9682) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9593));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9598));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9600));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9601));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9602));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9603));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9604));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9605));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9607));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9608));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 22, 15, 13, 26, 632, DateTimeKind.Local).AddTicks(9609));

            migrationBuilder.UpdateData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 8, 22, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 7, 22, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 22, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 7, 22, 0, 0, 0, 0, DateTimeKind.Local) });
        }
    }
}
