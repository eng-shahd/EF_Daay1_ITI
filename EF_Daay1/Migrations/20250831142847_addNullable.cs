using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Daay1.Migrations
{
    /// <inheritdoc />
    public partial class addNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "hours",
                table: "tasks",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "hours",
                table: "tasks");
        }
    }
}
