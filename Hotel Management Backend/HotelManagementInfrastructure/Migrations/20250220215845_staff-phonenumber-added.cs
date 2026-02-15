using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelManagementInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class staffphonenumberadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "PhoneNumber",
                table: "Staffs",
                type: "decimal(20,0)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
        /// <inheritdoc /> 