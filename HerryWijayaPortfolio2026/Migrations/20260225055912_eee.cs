using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HerryWijayaPortfolio2026.Migrations
{
    /// <inheritdoc />
    public partial class eee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "ToDo",
                newName: "IsCompleted");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ExpirationDate",
                table: "ToDo",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsCompleted",
                table: "ToDo",
                newName: "Status");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ExpirationDate",
                table: "ToDo",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
