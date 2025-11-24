using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEST_Demo.Migrations
{
    /// <inheritdoc />
    public partial class EmpDep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "EmployeeTable",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeTable_DepartmentId",
                table: "EmployeeTable",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeTable_DepartmentTable_DepartmentId",
                table: "EmployeeTable",
                column: "DepartmentId",
                principalSchema: "Sales",
                principalTable: "DepartmentTable",
                principalColumn: "DeptId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeTable_DepartmentTable_DepartmentId",
                table: "EmployeeTable");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeTable_DepartmentId",
                table: "EmployeeTable");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "EmployeeTable");
        }
    }
}
