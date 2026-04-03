using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AdminApi.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Initial migration creating the admin and news tables for the AdminApi microservice.
    /// </summary>
    public partial class InitialCreate : Migration
    {
        /// <summary>
        /// Applies the migration to create the database schema.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admin",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    username = table.Column<string>(maxLength: 255, nullable: true),
                    password = table.Column<string>(maxLength: 255, nullable: true),
                    creationDate = table.Column<DateTime>(nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updationDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "news",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    newstitle = table.Column<string>(maxLength: 255, nullable: true),
                    newsDescription = table.Column<string>(type: "mediumtext", nullable: true),
                    postingDate = table.Column<DateTime>(nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_news", x => x.id);
                });
        }

        /// <summary>
        /// Reverts the migration by dropping the created tables.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "news");
            
            migrationBuilder.DropTable(name: "admin");
        }
    }
}
