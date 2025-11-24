using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEST_Demo.Migrations
{
    /// <inheritdoc />
    public partial class EmpAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Sales");

            migrationBuilder.CreateTable(
                name: "EmployeeTable",
                columns: table => new
                {
                    EmpId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "10, 10"),
                    EmployeeName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpAddress_City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpAddress_Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpAddress_Country = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeTable", x => x.EmpId);
                    table.CheckConstraint("CK_Employee_Range", "[Age] between 20 and 50");
                });

            migrationBuilder.CreateTable(
                name: "DepartmentTable",
                schema: "Sales",
                columns: table => new
                {
                    DeptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "10, 10"),
                    DepartmentName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, defaultValue: "Nigga"),
                    DateOfCreation = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DeptManagerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentTable", x => x.DeptId);
                    table.ForeignKey(
                        name: "FK_DepartmentTable_EmployeeTable_DeptManagerId",
                        column: x => x.DeptManagerId,
                        principalTable: "EmployeeTable",
                        principalColumn: "EmpId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentTable_DeptManagerId",
                schema: "Sales",
                table: "DepartmentTable",
                column: "DeptManagerId",
                unique: true,
                filter: "[DeptManagerId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DepartmentTable",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "EmployeeTable");
        }
    }
}
