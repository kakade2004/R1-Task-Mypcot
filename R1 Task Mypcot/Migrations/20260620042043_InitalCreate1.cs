using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R1_Task_Mypcot.Migrations
{
    /// <inheritdoc />
    public partial class InitalCreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "af575855-576c-435c-862e-cf35454e18e4", "AQAAAAIAAYagAAAAECE3Rvb11e6aVyDpX0J8wiDzF87nsSVaQP37+dBLfnBBwcLccVK94KCnAAbiftnE8Q==", "86810218-b908-462b-b7a2-1213a094f3fc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bf27a941-07b3-45ac-87b1-16824aee8559", "AQAAAAIAAYagAAAAEC/kOgvlyOLvchLIPs04BJtN5uWTf6L0V4UM5BaXkL1HvgAID6y2WHxfPlKgbMhx6A==", "6d35ea63-c311-46a7-9c37-792a4dd02077" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "70228ea0-6f53-446c-9a45-2f48577296b3", "AQAAAAIAAYagAAAAEK69p60O784TaOlwK8gfTkuj9ngNHS+ShjE0VYafvA3EGj6pg1SRrbc68S3rXLztJA==", "c12ef2a3-e9c1-4496-b5e6-71bf61ab1db2" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "942bda18-6cf5-43ce-84cb-ed368246e8f4", "AQAAAAIAAYagAAAAEKPmFTHuQ5opFCb+kjmndfgXw3kGbQufY+LmCZHZY7pMl4fZBQfha4vFdxeu3xIbXw==", "f1926c62-674a-4c62-af01-32d4ebce6028" });
        }
    }
}
