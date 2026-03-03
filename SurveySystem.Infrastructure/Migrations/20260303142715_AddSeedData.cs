using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SurveySystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Surveys",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "Title", "UpdatedAt" },
                values: new object[] { new Guid("e11089df-a887-4a00-8a73-6305c7141d78"), new DateTime(2026, 3, 3, 14, 27, 14, 990, DateTimeKind.Utc).AddTicks(9730), "Chúng tôi muốn tìm hiểu về thói quen sử dụng điện thoại của bạn.", true, "Khảo sát về thói quen sử dụng điện thoại", null });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Content", "CreatedAt", "Order", "SurveyId", "Type", "UpdatedAt" },
                values: new object[] { new Guid("fd743d25-53d7-468f-9715-7ca426495be0"), "Bạn sử dụng điện thoại bao nhiêu giờ mỗi ngày?", new DateTime(2026, 3, 3, 14, 27, 14, 990, DateTimeKind.Utc).AddTicks(9833), 0, new Guid("e11089df-a887-4a00-8a73-6305c7141d78"), 3, null });

            migrationBuilder.InsertData(
                table: "Options",
                columns: new[] { "Id", "CreatedAt", "Order", "QuestionId", "SurveyId", "Text", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("3b4a93c8-9241-4f61-b6d5-f0b6ea2cf20e"), new DateTime(2026, 3, 3, 14, 27, 14, 990, DateTimeKind.Utc).AddTicks(9852), 0, new Guid("fd743d25-53d7-468f-9715-7ca426495be0"), null, "Dưới 1 giờ", null },
                    { new Guid("67ba882e-4962-4310-8a26-f9bdd6e81721"), new DateTime(2026, 3, 3, 14, 27, 14, 990, DateTimeKind.Utc).AddTicks(9855), 0, new Guid("fd743d25-53d7-468f-9715-7ca426495be0"), null, "1-3 giờ", null },
                    { new Guid("a77dd3d0-ceee-43e5-baa8-17d95dc79352"), new DateTime(2026, 3, 3, 14, 27, 14, 990, DateTimeKind.Utc).AddTicks(9857), 0, new Guid("fd743d25-53d7-468f-9715-7ca426495be0"), null, "Trên 3 giờ", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Options",
                keyColumn: "Id",
                keyValue: new Guid("3b4a93c8-9241-4f61-b6d5-f0b6ea2cf20e"));

            migrationBuilder.DeleteData(
                table: "Options",
                keyColumn: "Id",
                keyValue: new Guid("67ba882e-4962-4310-8a26-f9bdd6e81721"));

            migrationBuilder.DeleteData(
                table: "Options",
                keyColumn: "Id",
                keyValue: new Guid("a77dd3d0-ceee-43e5-baa8-17d95dc79352"));

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("fd743d25-53d7-468f-9715-7ca426495be0"));

            migrationBuilder.DeleteData(
                table: "Surveys",
                keyColumn: "Id",
                keyValue: new Guid("e11089df-a887-4a00-8a73-6305c7141d78"));
        }
    }
}
