using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EnrollmentApi.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Initial database migration for EnrollmentApi microservice.
    /// Creates the courseenrolls table for managing student course enrollments.
    /// </summary>
    public partial class InitialCreate : Migration
    {
        /// <summary>
        /// Applies the migration by creating all required tables.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "courseenrolls",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    studentRegno = table.Column<string>(maxLength: 255, nullable: true),
                    pincode = table.Column<string>(maxLength: 255, nullable: true),
                    session = table.Column<int>(nullable: true),
                    department = table.Column<int>(nullable: true),
                    level = table.Column<int>(nullable: true),
                    semester = table.Column<int>(nullable: true),
                    course = table.Column<int>(nullable: true),
                    enrollDate = table.Column<DateTime>(nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courseenrolls", x => x.id);
                });
        }

        /// <summary>
        /// Reverts the migration by dropping all created tables.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "courseenrolls");
        }
    }
}
