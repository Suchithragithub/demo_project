using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CourseManagementApi.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Initial migration creating the course table for the Course Management API.
    /// </summary>
    public partial class InitialCreate : Migration
    {
        /// <summary>
        /// Builds the database schema by creating all required tables.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "course",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    courseCode = table.Column<string>(maxLength: 255, nullable: true),
                    courseName = table.Column<string>(maxLength: 255, nullable: true),
                    courseUnit = table.Column<string>(maxLength: 255, nullable: true),
                    noofSeats = table.Column<int>(nullable: true),
                    creationDate = table.Column<DateTime>(nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updationDate = table.Column<string>(maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_course", x => x.id);
                });
        }

        /// <summary>
        /// Reverts the database schema by dropping all tables created in the Up method.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "course");
        }
    }
}
