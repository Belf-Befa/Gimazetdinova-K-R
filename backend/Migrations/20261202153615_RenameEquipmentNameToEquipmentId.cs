using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class RenameEquipmentNameToEquipmentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assembly_equipment_models_equipment_name",
                table: "assembly");

            migrationBuilder.RenameColumn(
                name: "equipment_name",
                table: "assembly",
                newName: "equipment_id");

            migrationBuilder.RenameIndex(
                name: "IX_assembly_equipment_name",
                table: "assembly",
                newName: "IX_assembly_equipment_id");

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_equipment_models_equipment_id",
                table: "assembly",
                column: "equipment_id",
                principalTable: "equipment_models",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assembly_equipment_models_equipment_id",
                table: "assembly");

            migrationBuilder.RenameColumn(
                name: "equipment_id",
                table: "assembly",
                newName: "equipment_name");

            migrationBuilder.RenameIndex(
                name: "IX_assembly_equipment_id",
                table: "assembly",
                newName: "IX_assembly_equipment_name");

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_equipment_models_equipment_name",
                table: "assembly",
                column: "equipment_name",
                principalTable: "equipment_models",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
