using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HRM.Platform.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialOnboarding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "hrm");

            migrationBuilder.CreateTable(
                name: "onb_process",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_process", x => x.id);
                    table.CheckConstraint("ck_onb_process_published", "status = 'Draft' OR published_at IS NOT NULL");
                    table.CheckConstraint("ck_onb_process_status", "status IN ('Draft','Running','Done')");
                    table.CheckConstraint("ck_onb_process_type", "type IN ('Single','Batch')");
                });

            migrationBuilder.CreateTable(
                name: "onb_case",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    process_person_id = table.Column<long>(type: "bigint", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    opened_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_case", x => x.id);
                    table.CheckConstraint("ck_onb_case_status", "status IN ('Preparing')");
                    table.ForeignKey(
                        name: "FK_onb_case_onb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_process_person",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    job_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    manager_id = table.Column<long>(type: "bigint", nullable: true),
                    source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    removed_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_process_person", x => x.id);
                    table.CheckConstraint("ck_onb_process_person_status", "status IN ('Active','Removed')");
                    table.ForeignKey(
                        name: "FK_onb_process_person_onb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_step",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phase = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    day_offset = table.Column<int>(type: "integer", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    is_deadline_only = table.Column<bool>(type: "boolean", nullable: false),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    new_hire_action = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    has_variants = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_step", x => x.id);
                    table.CheckConstraint("ck_onb_step_phase", "phase IN ('Before','Day1','Week1')");
                    table.ForeignKey(
                        name: "FK_onb_step_onb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_prep_task",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    text = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    assignee_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    assignee_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    day_offset = table.Column<int>(type: "integer", nullable: true),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    done_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    done_by = table.Column<long>(type: "bigint", nullable: true),
                    step_id = table.Column<long>(type: "bigint", nullable: true),
                    na_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_prep_task", x => x.id);
                    table.CheckConstraint("ck_onb_prep_task_assignee", "assignee_type IN ('Hr','User','Dept','NewHire')");
                    table.ForeignKey(
                        name: "FK_onb_prep_task_onb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_onb_prep_task_onb_step_step_id",
                        column: x => x.step_id,
                        principalSchema: "hrm",
                        principalTable: "onb_step",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_step_variant",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_person_id = table.Column<long>(type: "bigint", nullable: false),
                    variant_kind = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    step_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_step_variant", x => x.id);
                    table.CheckConstraint("ck_onb_step_variant_kind", "variant_kind IN ('Device','Logistics','Documents','Department')");
                    table.ForeignKey(
                        name: "FK_onb_step_variant_onb_process_person_process_person_id",
                        column: x => x.process_person_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_onb_step_variant_onb_step_step_id",
                        column: x => x.step_id,
                        principalSchema: "hrm",
                        principalTable: "onb_step",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_onb_case_process_id",
                schema: "hrm",
                table: "onb_case",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ux_onb_case_person_open",
                schema: "hrm",
                table: "onb_case",
                column: "process_person_id",
                unique: true,
                filter: "status NOT IN ('Closed','Cancelled')");

            migrationBuilder.CreateIndex(
                name: "ix_onb_prep_task_due_open",
                schema: "hrm",
                table: "onb_prep_task",
                column: "due_at",
                filter: "done_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_onb_prep_task_process_id",
                schema: "hrm",
                table: "onb_prep_task",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "IX_onb_prep_task_step_id",
                schema: "hrm",
                table: "onb_prep_task",
                column: "step_id");

            migrationBuilder.CreateIndex(
                name: "ix_onb_process_status_start_date",
                schema: "hrm",
                table: "onb_process",
                columns: new[] { "status", "start_date" });

            migrationBuilder.CreateIndex(
                name: "ux_onb_process_code",
                schema: "hrm",
                table: "onb_process",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_onb_process_person_email",
                schema: "hrm",
                table: "onb_process_person",
                columns: new[] { "process_id", "email" },
                unique: true,
                filter: "status = 'Active' AND email IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_onb_step_process_sort",
                schema: "hrm",
                table: "onb_step",
                columns: new[] { "process_id", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "IX_onb_step_variant_process_person_id",
                schema: "hrm",
                table: "onb_step_variant",
                column: "process_person_id");

            migrationBuilder.CreateIndex(
                name: "ux_onb_step_variant_person_kind",
                schema: "hrm",
                table: "onb_step_variant",
                columns: new[] { "step_id", "variant_kind", "process_person_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "onb_case",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_prep_task",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_step_variant",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_process_person",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_step",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_process",
                schema: "hrm");
        }
    }
}
