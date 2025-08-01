using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    public partial class AddActivityLog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActivityLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Entity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityLogs", x => x.Id);
                });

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityLogs");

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

            migrationBuilder.UpdateData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 7, 8, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 7, 8, 0, 0, 0, 0, DateTimeKind.Local) });
        }
    }
}
