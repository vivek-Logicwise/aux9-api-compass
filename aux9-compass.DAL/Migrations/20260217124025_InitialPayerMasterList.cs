using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aux9_compass.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialPayerMasterList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Table tblPayerMasterList already exists in ArxAllyNet; no-op to avoid duplicate create.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op: table is shared with Meda; do not drop.
        }
    }
}
