using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aux9_compass.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCompassDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tables already exist in ArxAllyNet (shared with Meda); no-op to avoid duplicate create.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op: tables are shared with Meda; do not drop.
        }
    }
}
