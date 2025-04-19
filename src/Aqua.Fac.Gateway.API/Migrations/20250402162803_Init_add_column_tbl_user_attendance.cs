using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aqua.Fac.Gateway.API.Migrations
{
    /// <inheritdoc />
    public partial class Init_add_column_tbl_user_attendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "gate_id",
                table: "tbl_User_Attendances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "remark",
                table: "tbl_User_Attendances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "status",
                table: "tbl_User_Attendances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "time_last_sync",
                table: "tbl_Configurations",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gate_id",
                table: "tbl_User_Attendances");

            migrationBuilder.DropColumn(
                name: "remark",
                table: "tbl_User_Attendances");

            migrationBuilder.DropColumn(
                name: "status",
                table: "tbl_User_Attendances");

            migrationBuilder.DropColumn(
                name: "time_last_sync",
                table: "tbl_Configurations");
        }
    }
}
