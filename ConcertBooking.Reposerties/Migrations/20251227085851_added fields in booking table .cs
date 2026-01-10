using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConcertBooking.Reposerties.Migrations
{
    /// <inheritdoc />
    public partial class addedfieldsinbookingtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConcertId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ConcertId",
                table: "Bookings",
                column: "ConcertId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Concerts_ConcertId",
                table: "Bookings",
                column: "ConcertId",
                principalTable: "Concerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Concerts_ConcertId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ConcertId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ConcertId",
                table: "Bookings");
        }
    }
}
