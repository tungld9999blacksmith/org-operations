using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HRM.Platform.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOnboardingTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "template_id",
                schema: "hrm",
                table: "onb_process",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "template_version_no",
                schema: "hrm",
                table: "onb_process",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "onb_template",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    position_group = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    location = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    contract_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    version_no = table.Column<int>(type: "integer", nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_template", x => x.id);
                    table.CheckConstraint("ck_onb_template_version_no", "version_no >= 1");
                });

            migrationBuilder.CreateTable(
                name: "onb_template_version",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    template_id = table.Column<long>(type: "bigint", nullable: false),
                    version_no = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    position_group = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    location = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    contract_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_template_version", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_template_version_onb_template_template_id",
                        column: x => x.template_id,
                        principalSchema: "hrm",
                        principalTable: "onb_template",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_template_step",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    template_version_id = table.Column<long>(type: "bigint", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phase = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    day_offset = table.Column<int>(type: "integer", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    default_department_id = table.Column<long>(type: "bigint", nullable: true),
                    required = table.Column<bool>(type: "boolean", nullable: false),
                    creates_ticket = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_template_step", x => x.id);
                    table.CheckConstraint("ck_onb_template_step_phase", "phase IN ('Before','Day1','Week1')");
                    table.ForeignKey(
                        name: "FK_onb_template_step_onb_template_version_template_version_id",
                        column: x => x.template_version_id,
                        principalSchema: "hrm",
                        principalTable: "onb_template_version",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_template_outcome",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    template_step_id = table.Column<long>(type: "bigint", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_template_outcome", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_template_outcome_onb_template_step_template_step_id",
                        column: x => x.template_step_id,
                        principalSchema: "hrm",
                        principalTable: "onb_template_step",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_onb_process_template_id",
                schema: "hrm",
                table: "onb_process",
                column: "template_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_onb_process_template",
                schema: "hrm",
                table: "onb_process",
                sql: "(template_id IS NULL) = (template_version_no IS NULL)");

            migrationBuilder.CreateIndex(
                name: "ix_onb_template_name",
                schema: "hrm",
                table: "onb_template",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "IX_onb_template_outcome_template_step_id",
                schema: "hrm",
                table: "onb_template_outcome",
                column: "template_step_id");

            migrationBuilder.CreateIndex(
                name: "ix_onb_template_step_version_sort",
                schema: "hrm",
                table: "onb_template_step",
                columns: new[] { "template_version_id", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ux_onb_template_version_effective",
                schema: "hrm",
                table: "onb_template_version",
                columns: new[] { "template_id", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_onb_template_version_no",
                schema: "hrm",
                table: "onb_template_version",
                columns: new[] { "template_id", "version_no" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_onb_process_onb_template_template_id",
                schema: "hrm",
                table: "onb_process",
                column: "template_id",
                principalSchema: "hrm",
                principalTable: "onb_template",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_onb_process_onb_template_template_id",
                schema: "hrm",
                table: "onb_process");

            migrationBuilder.DropTable(
                name: "onb_template_outcome",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_template_step",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_template_version",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_template",
                schema: "hrm");

            migrationBuilder.DropIndex(
                name: "IX_onb_process_template_id",
                schema: "hrm",
                table: "onb_process");

            migrationBuilder.DropCheckConstraint(
                name: "ck_onb_process_template",
                schema: "hrm",
                table: "onb_process");

            migrationBuilder.DropColumn(
                name: "template_id",
                schema: "hrm",
                table: "onb_process");

            migrationBuilder.DropColumn(
                name: "template_version_no",
                schema: "hrm",
                table: "onb_process");
        }
    }
}
