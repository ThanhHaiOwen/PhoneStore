using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    public partial class AddLuckyWheelSpin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LuckyWheelSpins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VoucherId = table.Column<int>(type: "int", nullable: true),
                    SpunAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrizeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LuckyWheelSpins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LuckyWheelSpins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LuckyWheelSpins_Vouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "Vouchers",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7207));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7275));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7277));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7912), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7913) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7928), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7928) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7933), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7934) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7936), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7937) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7939), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7940) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7945), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7945) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7948), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7953), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7953) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7956), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7956) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7963), new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7964) });

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7864));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7870));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7872));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7873));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7875));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7876));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7877));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7878));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7879));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7881));

            migrationBuilder.UpdateData(
                table: "Subcategories",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 7, 28, 6, 16, 8, 53, DateTimeKind.Local).AddTicks(7882));

            migrationBuilder.CreateIndex(
                name: "IX_LuckyWheelSpins_UserId",
                table: "LuckyWheelSpins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LuckyWheelSpins_VoucherId",
                table: "LuckyWheelSpins",
                column: "VoucherId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LuckyWheelSpins");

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
    }
}
