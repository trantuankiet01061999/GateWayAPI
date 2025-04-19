using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aqua.Fac.Gateway.API.Migrations
{
    /// <inheritdoc />
    public partial class Init_add_table_tbl_configuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_Configurations",
                columns: table => new
                {
                    Index = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    previous_day = table.Column<int>(type: "int", nullable: true),
                    time_pos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    event_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    proceed_affter_event = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Configurations", x => x.Index);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_Configurations");
        }
    }
}
