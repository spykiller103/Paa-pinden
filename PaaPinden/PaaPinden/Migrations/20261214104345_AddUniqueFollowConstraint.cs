using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaaPinden.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueFollowConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Follows_FollowerUserId",
                table: "Follows");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowerUserId_FollowingUserId",
                table: "Follows",
                columns: new[] { "FollowerUserId", "FollowingUserId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Follows_FollowerUserId_FollowingUserId",
                table: "Follows");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowerUserId",
                table: "Follows",
                column: "FollowerUserId");
        }
    }
}
