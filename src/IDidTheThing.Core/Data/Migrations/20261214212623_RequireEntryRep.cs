using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IDidTheThing.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class RequireEntryRep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entries_Reps_RepId",
                table: "Entries");

            migrationBuilder.AlterColumn<int>(
                name: "RepId",
                table: "Entries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_Reps_RepId",
                table: "Entries",
                column: "RepId",
                principalTable: "Reps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entries_Reps_RepId",
                table: "Entries");

            migrationBuilder.AlterColumn<int>(
                name: "RepId",
                table: "Entries",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_Reps_RepId",
                table: "Entries",
                column: "RepId",
                principalTable: "Reps",
                principalColumn: "Id");
        }
    }
}
