using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBorrowingDateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BorrowingStartDate",
                table: "BookBorrowings",
                newName: "StartedAt");

            migrationBuilder.RenameColumn(
                name: "BorrowingEndDate",
                table: "BookBorrowings",
                newName: "ExpectedReturnDate");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReturnedAt",
                table: "BookBorrowings",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReturnedAt",
                table: "BookBorrowings");

            migrationBuilder.RenameColumn(
                name: "StartedAt",
                table: "BookBorrowings",
                newName: "BorrowingStartDate");

            migrationBuilder.RenameColumn(
                name: "ExpectedReturnDate",
                table: "BookBorrowings",
                newName: "BorrowingEndDate");
        }
    }
}
