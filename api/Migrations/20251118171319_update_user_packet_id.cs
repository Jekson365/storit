using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _.Migrations
{
    /// <inheritdoc />
    public partial class update_user_packet_id : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "packet_id",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Folders_user_id",
                table: "Folders",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Folders_Users_user_id",
                table: "Folders",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Folders_Users_user_id",
                table: "Folders");

            migrationBuilder.DropIndex(
                name: "IX_Folders_user_id",
                table: "Folders");

            migrationBuilder.DropColumn(
                name: "packet_id",
                table: "Users");
        }
    }
}
