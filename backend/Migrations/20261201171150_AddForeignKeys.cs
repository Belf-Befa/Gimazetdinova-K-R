using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_assembly",
                table: "assembly");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "assembly",
                newName: "number");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "assembly",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "assignee_user_id",
                table: "assembly",
                newName: "assembler_id");

            migrationBuilder.AddPrimaryKey(
                name: "assembly_pkey",
                table: "assembly",
                column: "id");

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "electricians",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_electricians", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "equipment_models",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    category_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_equipment_models", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    email = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "assemblers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assemblers", x => x.id);
                    table.ForeignKey(
                        name: "FK_assemblers_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_assembly_assembler_id",
                table: "assembly",
                column: "assembler_id");

            migrationBuilder.CreateIndex(
                name: "IX_assembly_created_by_user_id",
                table: "assembly",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_assembly_customer",
                table: "assembly",
                column: "customer");

            migrationBuilder.CreateIndex(
                name: "IX_assembly_electrician",
                table: "assembly",
                column: "electrician");

            migrationBuilder.CreateIndex(
                name: "IX_assembly_equipment_name",
                table: "assembly",
                column: "equipment_name");

            migrationBuilder.CreateIndex(
                name: "IX_assembly_status",
                table: "assembly",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_assemblers_user_id",
                table: "assemblers",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_assemblers_assembler_id",
                table: "assembly",
                column: "assembler_id",
                principalTable: "assemblers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_customers_customer",
                table: "assembly",
                column: "customer",
                principalTable: "customers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_electricians_electrician",
                table: "assembly",
                column: "electrician",
                principalTable: "electricians",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_equipment_models_equipment_name",
                table: "assembly",
                column: "equipment_name",
                principalTable: "equipment_models",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_statuses_status",
                table: "assembly",
                column: "status",
                principalTable: "statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_assembly_users_created_by_user_id",
                table: "assembly",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assembly_assemblers_assembler_id",
                table: "assembly");

            migrationBuilder.DropForeignKey(
                name: "FK_assembly_customers_customer",
                table: "assembly");

            migrationBuilder.DropForeignKey(
                name: "FK_assembly_electricians_electrician",
                table: "assembly");

            migrationBuilder.DropForeignKey(
                name: "FK_assembly_equipment_models_equipment_name",
                table: "assembly");

            migrationBuilder.DropForeignKey(
                name: "FK_assembly_statuses_status",
                table: "assembly");

            migrationBuilder.DropForeignKey(
                name: "FK_assembly_users_created_by_user_id",
                table: "assembly");

            migrationBuilder.DropTable(
                name: "assemblers");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "electricians");

            migrationBuilder.DropTable(
                name: "equipment_models");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropPrimaryKey(
                name: "assembly_pkey",
                table: "assembly");

            migrationBuilder.DropIndex(
                name: "IX_assembly_assembler_id",
                table: "assembly");

            migrationBuilder.DropIndex(
                name: "IX_assembly_created_by_user_id",
                table: "assembly");

            migrationBuilder.DropIndex(
                name: "IX_assembly_customer",
                table: "assembly");

            migrationBuilder.DropIndex(
                name: "IX_assembly_electrician",
                table: "assembly");

            migrationBuilder.DropIndex(
                name: "IX_assembly_equipment_name",
                table: "assembly");

            migrationBuilder.DropIndex(
                name: "IX_assembly_status",
                table: "assembly");

            migrationBuilder.RenameColumn(
                name: "number",
                table: "assembly",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "assembly",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "assembler_id",
                table: "assembly",
                newName: "assignee_user_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_assembly",
                table: "assembly",
                column: "Id");
        }
    }
}
