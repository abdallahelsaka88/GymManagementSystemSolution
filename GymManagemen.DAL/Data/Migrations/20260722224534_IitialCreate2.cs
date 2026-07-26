using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagemen.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class IitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Specialicty",
                table: "Trainers",
                newName: "Speciality");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Speciality",
                table: "Trainers",
                newName: "Specialicty");
        }
    }
}
