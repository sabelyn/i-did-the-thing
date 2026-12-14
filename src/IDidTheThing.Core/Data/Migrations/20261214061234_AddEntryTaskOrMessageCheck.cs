using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IDidTheThing.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEntryTaskOrMessageCheck : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Entries_TaskOrMessage",
                table: "Entries",
                sql: "(\"TaskType\" IS NULL) <> (\"MessageType\" IS NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Entries_TaskOrMessage",
                table: "Entries");
        }
    }
}
