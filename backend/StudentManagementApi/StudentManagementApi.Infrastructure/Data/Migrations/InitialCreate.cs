using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentManagementApi.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Initial database migration creating the core student management tables.
    /// Creates students and userlog tables with their respective columns and constraints.
    /// </summary>
    public partial class InitialCreate : Migration
    {
        /// <summary>
        /// Applies the migration by creating the students and userlog tables.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    StudentRegno = table.Column<string>(maxLength: 255, nullable: false),
                    studentPhoto = table.Column<string>(maxLength: 255, nullable: true),
                    password = table.Column<string>(maxLength: 255, nullable: true),
                    studentName = table.Column<string>(maxLength: 255, nullable: true),
                    pincode = table.Column<string>(maxLength: 255, nullable: true),
                    session = table.Column<string>(maxLength: 255, nullable: true),
                    department = table.Column<string>(maxLength: 255, nullable: true),
                    semester = table.Column<string>(maxLength: 255, nullable: true),
                    cgpa = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    creationdate = table.Column<DateTime>(nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updationDate = table.Column<string>(maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.StudentRegno);
                });

            migrationBuilder.CreateTable(
                name: "userlog",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    studentRegno = table.Column<string>(maxLength: 255, nullable: true),
                    userip = table.Column<byte[]>(maxLength: 16, nullable: true),
                    loginTime = table.Column<DateTime>(nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    logout = table.Column<string>(maxLength: 255, nullable: true),
                    status = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userlog", x => x.id);
                });
        }

        /// <summary>
        /// Reverts the migration by dropping the userlog and students tables.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder instance.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "userlog");
            migrationBuilder.DropTable(name: "students");
        }
    }
}
