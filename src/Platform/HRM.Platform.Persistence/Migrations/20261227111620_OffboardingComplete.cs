using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRM.Platform.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OffboardingComplete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "return_condition",
                schema: "hrm",
                table: "shared_asset_ledger",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ofb_file",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    uploaded_by = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_file", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ofb_reminder_log",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    item_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    item_id = table.Column<long>(type: "bigint", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    milestone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_reminder_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ofb_template",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    default_for_reasons = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_template", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "org_employment",
                schema: "hrm",
                columns: table => new
                {
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    contract_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    manager_id = table.Column<long>(type: "bigint", nullable: true),
                    unused_leave_days = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    training_commitments = table.Column<int>(type: "integer", nullable: false),
                    worked_days = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    timesheet_through = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_org_employment", x => x.employee_id);
                    table.ForeignKey(
                        name: "FK_org_employment_org_employee_employee_id",
                        column: x => x.employee_id,
                        principalSchema: "hrm",
                        principalTable: "org_employee",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_org_employment_org_employee_manager_id",
                        column: x => x.manager_id,
                        principalSchema: "hrm",
                        principalTable: "org_employee",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_resignation",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    reason_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    contract_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    manager_id = table.Column<long>(type: "bigint", nullable: true),
                    submitted_on = table.Column<DateOnly>(type: "date", nullable: false),
                    desired_lwd = table.Column<DateOnly>(type: "date", nullable: false),
                    earliest_lwd = table.Column<DateOnly>(type: "date", nullable: false),
                    approved_lwd = table.Column<DateOnly>(type: "date", nullable: true),
                    agreed_earlier = table.Column<bool>(type: "boolean", nullable: false),
                    agreement_file_id = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    withdraw_reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_resignation", x => x.id);
                    table.CheckConstraint("ck_ofb_resignation_approved", "status <> 'Approved' OR approved_lwd IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_ofb_resignation_ofb_file_agreement_file_id",
                        column: x => x.agreement_file_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_file",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_process",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    reason = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    last_working_day = table.Column<DateOnly>(type: "date", nullable: false),
                    payment_due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    template_id = table.Column<long>(type: "bigint", nullable: true),
                    published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    closed_by = table.Column<long>(type: "bigint", nullable: true),
                    outstanding_owner_id = table.Column<long>(type: "bigint", nullable: true),
                    close_note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_process", x => x.id);
                    table.CheckConstraint("ck_ofb_process_outstanding", "status <> 'ClosedWithOutstanding' OR outstanding_owner_id IS NOT NULL");
                    table.CheckConstraint("ck_ofb_process_status", "status IN ('Draft','Running','AwaitingSettlement','Closed','ClosedWithOutstanding','Cancelled')");
                    table.ForeignKey(
                        name: "FK_ofb_process_ofb_template_template_id",
                        column: x => x.template_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_template",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_template_step",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    template_id = table.Column<long>(type: "bigint", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phase = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    lwd_offset = table.Column<int>(type: "integer", nullable: false),
                    purpose = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    department_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    outcome = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    outcome_assignee = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    leaver_action = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_template_step", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_template_step_ofb_template_template_id",
                        column: x => x.template_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_template",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ofb_resignation_approval",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    step_no = table.Column<int>(type: "integer", nullable: false),
                    role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approver_id = table.Column<long>(type: "bigint", nullable: true),
                    approved = table.Column<bool>(type: "boolean", nullable: true),
                    note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    decided_by = table.Column<long>(type: "bigint", nullable: true),
                    resignation_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_resignation_approval", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_resignation_approval_ofb_resignation_resignation_id",
                        column: x => x.resignation_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_resignation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ofb_leaver",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    job_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    department_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    contract_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    manager_id = table.Column<long>(type: "bigint", nullable: true),
                    submitted_at = table.Column<DateOnly>(type: "date", nullable: false),
                    source = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    resignation_id = table.Column<long>(type: "bigint", nullable: true),
                    earliest_lwd = table.Column<DateOnly>(type: "date", nullable: false),
                    agreed_earlier = table.Column<bool>(type: "boolean", nullable: false),
                    agreement_file_id = table.Column<long>(type: "bigint", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    handover_confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    handover_confirmed_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_leaver", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_leaver_ofb_file_agreement_file_id",
                        column: x => x.agreement_file_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_file",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ofb_leaver_ofb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ofb_leaver_ofb_resignation_resignation_id",
                        column: x => x.resignation_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_resignation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_library_item",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    doc_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content = table.Column<string>(type: "text", nullable: true),
                    file_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ai_generated = table.Column<bool>(type: "boolean", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_library_item", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_library_item_ofb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_message",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    channel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    task_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    author_id = table.Column<long>(type: "bigint", nullable: false),
                    author_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    author_role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_message", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_message_ofb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_step",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phase = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    purpose = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    lwd_offset = table.Column<int>(type: "integer", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    is_deadline_only = table.Column<bool>(type: "boolean", nullable: false),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    leaver_action = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    owner_user_id = table.Column<long>(type: "bigint", nullable: true),
                    owner_department_id = table.Column<long>(type: "bigint", nullable: true),
                    owner_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    decline_reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ticket_done_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    is_tracked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_step", x => x.id);
                    table.CheckConstraint("ck_ofb_step_owner", "owner_user_id IS NULL OR owner_department_id IS NULL");
                    table.CheckConstraint("ck_ofb_step_phase", "phase IN ('BeforeLwd','Lwd','AfterLwd')");
                    table.ForeignKey(
                        name: "FK_ofb_step_ofb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ofb_task_progress",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    task_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    percent = table.Column<int>(type: "integer", nullable: false),
                    result = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    actor_id = table.Column<long>(type: "bigint", nullable: false),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_task_progress", x => x.id);
                    table.CheckConstraint("ck_ofb_task_progress_percent", "percent BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_ofb_task_progress_ofb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_access_revocation",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    system = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    account = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    ledger_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    done_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    done_by = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    forwarding_until = table.Column<DateOnly>(type: "date", nullable: true),
                    forward_to = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    forwarding_requested_by = table.Column<long>(type: "bigint", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_access_revocation", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_access_revocation_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_clearance",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    department_id = table.Column<long>(type: "bigint", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    amount = table.Column<long>(type: "bigint", nullable: true),
                    basis = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    evidence_file_id = table.Column<long>(type: "bigint", nullable: true),
                    disputed = table.Column<bool>(type: "boolean", nullable: false),
                    responded_by = table.Column<long>(type: "bigint", nullable: true),
                    responded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_clearance", x => x.id);
                    table.CheckConstraint("ck_ofb_clearance_outstanding", "status <> 'Outstanding' OR (amount > 0 AND basis IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ofb_clearance_ofb_file_evidence_file_id",
                        column: x => x.evidence_file_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_file",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ofb_clearance_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_document",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    doc_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ai_generated = table.Column<bool>(type: "boolean", nullable: false),
                    body = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    issued_by = table.Column<long>(type: "bigint", nullable: true),
                    originals_returned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    signed_at = table.Column<DateOnly>(type: "date", nullable: true),
                    signature_recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    signed_file_id = table.Column<long>(type: "bigint", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_document", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_document_ofb_file_signed_file_id",
                        column: x => x.signed_file_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_file",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ofb_document_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_exit_interview",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    result = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    encrypted_answers = table.Column<byte[]>(type: "bytea", nullable: true),
                    reason_codes = table.Column<List<string>>(type: "text[]", nullable: false),
                    group_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    recorded_by = table.Column<long>(type: "bigint", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_exit_interview", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_exit_interview_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_handover_item",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    receiver_id = table.Column<long>(type: "bigint", nullable: false),
                    details = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    link = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    custom_due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    question = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    return_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    responded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_handover_item", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_handover_item_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_handover_session",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    receiver_id = table.Column<long>(type: "bigint", nullable: false),
                    start_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    place = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    topic = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_handover_session", x => x.id);
                    table.CheckConstraint("ck_ofb_handover_session_range", "end_at > start_at");
                    table.ForeignKey(
                        name: "FK_ofb_handover_session_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_return_item",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    asset_kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    asset_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: false),
                    added_manually_by = table.Column<long>(type: "bigint", nullable: true),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    condition = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    evidence_file_ids = table.Column<List<long>>(type: "bigint[]", nullable: false),
                    received_by = table.Column<long>(type: "bigint", nullable: true),
                    received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_return_item", x => x.id);
                    table.CheckConstraint("ck_ofb_return_item_received", "(status = 'Received') = (condition IS NOT NULL AND received_at IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ofb_return_item_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_settlement_input",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    last_working_day = table.Column<DateOnly>(type: "date", nullable: false),
                    payment_due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    export_file_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    locked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    sent_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    leaver_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_settlement_input", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_settlement_input_ofb_leaver_leaver_id",
                        column: x => x.leaver_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_leaver",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ofb_outcome",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    text = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    assignee_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    assignee_ref = table.Column<long>(type: "bigint", nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_by = table.Column<long>(type: "bigint", nullable: true),
                    completed_role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    on_behalf = table.Column<bool>(type: "boolean", nullable: false),
                    result_text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    done_by_leaver_ids = table.Column<List<long>>(type: "bigint[]", nullable: false),
                    step_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_outcome", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_outcome_ofb_step_step_id",
                        column: x => x.step_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_step",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ofb_prep_task",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    text = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    assignee_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    assignee_ref = table.Column<long>(type: "bigint", nullable: true),
                    lwd_offset = table.Column<int>(type: "integer", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    step_id = table.Column<long>(type: "bigint", nullable: true),
                    done_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    done_by = table.Column<long>(type: "bigint", nullable: true),
                    not_applicable_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_prep_task", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_prep_task_ofb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ofb_prep_task_ofb_step_step_id",
                        column: x => x.step_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_step",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ofb_handover_event",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    actor_id = table.Column<long>(type: "bigint", nullable: false),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    item_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_handover_event", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_handover_event_ofb_handover_item_item_id",
                        column: x => x.item_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_handover_item",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ofb_settlement_line",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    source = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                    settlement_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ofb_settlement_line", x => x.id);
                    table.ForeignKey(
                        name: "FK_ofb_settlement_line_ofb_settlement_input_settlement_id",
                        column: x => x.settlement_id,
                        principalSchema: "hrm",
                        principalTable: "ofb_settlement_input",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "hrm",
                table: "ofb_template",
                columns: new[] { "id", "default_for_reasons", "name" },
                values: new object[,]
                {
                    { 1L, "Resignation,ContractEnd,MutualAgreement,EntityTransfer", "Standard departure" },
                    { 2L, "ProbationFailed", "Probation not passed" },
                    { 3L, "Retirement", "Retirement" },
                    { 4L, "CompanyTermination", "Company termination" },
                    { 5L, "Abandonment", "Job abandonment" }
                });

            migrationBuilder.InsertData(
                schema: "hrm",
                table: "ofb_template_step",
                columns: new[] { "id", "department_code", "leaver_action", "location", "lwd_offset", "outcome", "outcome_assignee", "phase", "purpose", "sort_order", "template_id", "title" },
                values: new object[,]
                {
                    { 101L, null, null, "Online", -5, "The team and the partners know the last working day and the new contact", "Dept", "BeforeLwd", "General", 1, 1L, "Tell the team and partners" },
                    { 102L, "FIN", null, "Accounting", -3, "Advances and debts confirmed", "Dept", "BeforeLwd", "Clearance", 2, 1L, "Confirm advances and debts" },
                    { 103L, "LND", null, "L&D", -3, "Training commitments and repayments confirmed", "Dept", "BeforeLwd", "Clearance", 3, 1L, "Confirm training commitments" },
                    { 104L, null, "Remove personal data and collect the assets", "Workplace", -1, "Personal data removed and assets ready to return", "Leaver", "BeforeLwd", "General", 4, 1L, "Prepare the assets to return" },
                    { 105L, "IT", "Bring the laptop and other devices", "IT service desk", 0, "Every device is received and its condition is recorded", "Dept", "Lwd", "Recovery", 5, 1L, "Take back work equipment" },
                    { 106L, "IT", null, "Online", 0, "Every account is locked", "Dept", "Lwd", "AccountLock", 6, 1L, "Lock accounts and email, take back licenses" },
                    { 107L, "IT", null, "Online", 0, "The new owners have access", "Dept", "Lwd", "General", 7, 1L, "Transfer ownership of documents, groups and repositories" },
                    { 108L, "ADM", "Return cards, uniform and the locker key", "Administration desk", 0, "Cards, uniform and locker are received", "Dept", "Lwd", "Recovery", 8, 1L, "Take back cards, parking pass, uniform and locker" },
                    { 109L, null, null, "HR office", 0, "The decision and the handover minutes are issued and the originals are returned", "Dept", "Lwd", "General", 9, 1L, "Issue the decision and return original papers" },
                    { 110L, "CNB", null, "Online", 3, "The timesheet and the leave balance are closed", "Dept", "AfterLwd", "General", 10, 1L, "Close the timesheet and unused leave" },
                    { 111L, "CNB", null, "Online", 14, "The insurance period is confirmed and the book is returned", "Dept", "AfterLwd", "General", 11, 1L, "Close the social insurance book" },
                    { 201L, "FIN", null, "Accounting", -3, "Advances and debts confirmed", "Dept", "BeforeLwd", "Clearance", 1, 2L, "Confirm advances and debts" },
                    { 202L, null, "Remove personal data and collect the assets", "Workplace", -1, "Personal data removed and assets ready to return", "Leaver", "BeforeLwd", "General", 2, 2L, "Prepare the assets to return" },
                    { 203L, "IT", "Bring the laptop and other devices", "IT service desk", 0, "Every device is received and its condition is recorded", "Dept", "Lwd", "Recovery", 3, 2L, "Take back work equipment" },
                    { 204L, "IT", null, "Online", 0, "Every account is locked", "Dept", "Lwd", "AccountLock", 4, 2L, "Lock accounts and email, take back licenses" },
                    { 205L, "IT", null, "Online", 0, "The new owners have access", "Dept", "Lwd", "General", 5, 2L, "Transfer ownership of documents, groups and repositories" },
                    { 206L, "ADM", "Return cards, uniform and the locker key", "Administration desk", 0, "Cards, uniform and locker are received", "Dept", "Lwd", "Recovery", 6, 2L, "Take back cards, parking pass, uniform and locker" },
                    { 207L, null, null, "HR office", 0, "The decision and the handover minutes are issued and the originals are returned", "Dept", "Lwd", "General", 7, 2L, "Issue the decision and return original papers" },
                    { 208L, "CNB", null, "Online", 3, "The timesheet and the leave balance are closed", "Dept", "AfterLwd", "General", 8, 2L, "Close the timesheet and unused leave" },
                    { 301L, null, null, "Online", -5, "The team and the partners know the last working day and the new contact", "Dept", "BeforeLwd", "General", 1, 3L, "Tell the team and partners" },
                    { 302L, "FIN", null, "Accounting", -3, "Advances and debts confirmed", "Dept", "BeforeLwd", "Clearance", 2, 3L, "Confirm advances and debts" },
                    { 303L, "LND", null, "L&D", -3, "Training commitments and repayments confirmed", "Dept", "BeforeLwd", "Clearance", 3, 3L, "Confirm training commitments" },
                    { 304L, null, "Remove personal data and collect the assets", "Workplace", -1, "Personal data removed and assets ready to return", "Leaver", "BeforeLwd", "General", 4, 3L, "Prepare the assets to return" },
                    { 305L, "IT", "Bring the laptop and other devices", "IT service desk", 0, "Every device is received and its condition is recorded", "Dept", "Lwd", "Recovery", 5, 3L, "Take back work equipment" },
                    { 306L, "IT", null, "Online", 0, "Every account is locked", "Dept", "Lwd", "AccountLock", 6, 3L, "Lock accounts and email, take back licenses" },
                    { 307L, "IT", null, "Online", 0, "The new owners have access", "Dept", "Lwd", "General", 7, 3L, "Transfer ownership of documents, groups and repositories" },
                    { 308L, "ADM", "Return cards, uniform and the locker key", "Administration desk", 0, "Cards, uniform and locker are received", "Dept", "Lwd", "Recovery", 8, 3L, "Take back cards, parking pass, uniform and locker" },
                    { 309L, null, null, "HR office", 0, "The decision and the handover minutes are issued and the originals are returned", "Dept", "Lwd", "General", 9, 3L, "Issue the decision and return original papers" },
                    { 310L, "CNB", null, "Online", 3, "The timesheet and the leave balance are closed", "Dept", "AfterLwd", "General", 10, 3L, "Close the timesheet and unused leave" },
                    { 311L, "CNB", null, "Online", 14, "The insurance period is confirmed and the book is returned", "Dept", "AfterLwd", "General", 11, 3L, "Close the social insurance book" },
                    { 401L, "FIN", null, "Accounting", -3, "Advances and debts confirmed", "Dept", "BeforeLwd", "Clearance", 1, 4L, "Confirm advances and debts" },
                    { 402L, "LND", null, "L&D", -3, "Training commitments and repayments confirmed", "Dept", "BeforeLwd", "Clearance", 2, 4L, "Confirm training commitments" },
                    { 403L, "IT", null, "Online", 0, "Every account is locked", "Dept", "Lwd", "AccountLock", 3, 4L, "Lock accounts and email, take back licenses" },
                    { 404L, "IT", "Bring the laptop and other devices", "IT service desk", 0, "Every device is received and its condition is recorded", "Dept", "Lwd", "Recovery", 4, 4L, "Take back work equipment" },
                    { 405L, "IT", null, "Online", 0, "The new owners have access", "Dept", "Lwd", "General", 5, 4L, "Transfer ownership of documents, groups and repositories" },
                    { 406L, "ADM", "Return cards, uniform and the locker key", "Administration desk", 0, "Cards, uniform and locker are received", "Dept", "Lwd", "Recovery", 6, 4L, "Take back cards, parking pass, uniform and locker" },
                    { 407L, null, null, "HR office", 0, "The decision and the handover minutes are issued and the originals are returned", "Dept", "Lwd", "General", 7, 4L, "Issue the decision and return original papers" },
                    { 408L, "CNB", null, "Online", 3, "The timesheet and the leave balance are closed", "Dept", "AfterLwd", "General", 8, 4L, "Close the timesheet and unused leave" },
                    { 409L, "CNB", null, "Online", 14, "The insurance period is confirmed and the book is returned", "Dept", "AfterLwd", "General", 9, 4L, "Close the social insurance book" },
                    { 501L, "IT", null, "Online", 0, "Every account is locked", "Dept", "Lwd", "AccountLock", 1, 5L, "Lock accounts and email, take back licenses" },
                    { 502L, "FIN", null, "Accounting", -3, "Advances and debts confirmed", "Dept", "BeforeLwd", "Clearance", 2, 5L, "Confirm advances and debts" },
                    { 503L, "LND", null, "L&D", -3, "Training commitments and repayments confirmed", "Dept", "BeforeLwd", "Clearance", 3, 5L, "Confirm training commitments" },
                    { 504L, "IT", "Bring the laptop and other devices", "IT service desk", 0, "Every device is received and its condition is recorded", "Dept", "Lwd", "Recovery", 4, 5L, "Take back work equipment" },
                    { 505L, "IT", null, "Online", 0, "The new owners have access", "Dept", "Lwd", "General", 5, 5L, "Transfer ownership of documents, groups and repositories" },
                    { 506L, "ADM", "Return cards, uniform and the locker key", "Administration desk", 0, "Cards, uniform and locker are received", "Dept", "Lwd", "Recovery", 6, 5L, "Take back cards, parking pass, uniform and locker" },
                    { 507L, null, null, "HR office", 0, "The decision and the handover minutes are issued and the originals are returned", "Dept", "Lwd", "General", 7, 5L, "Issue the decision and return original papers" },
                    { 508L, "CNB", null, "Online", 3, "The timesheet and the leave balance are closed", "Dept", "AfterLwd", "General", 8, 5L, "Close the timesheet and unused leave" },
                    { 509L, "CNB", null, "Online", 14, "The insurance period is confirmed and the book is returned", "Dept", "AfterLwd", "General", 9, 5L, "Close the social insurance book" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_ofb_access_revocation_leaver",
                schema: "hrm",
                table: "ofb_access_revocation",
                column: "leaver_id");

            migrationBuilder.CreateIndex(
                name: "IX_ofb_clearance_evidence_file_id",
                schema: "hrm",
                table: "ofb_clearance",
                column: "evidence_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_clearance_leaver",
                schema: "hrm",
                table: "ofb_clearance",
                column: "leaver_id");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_clearance_leaver_department",
                schema: "hrm",
                table: "ofb_clearance",
                columns: new[] { "leaver_id", "department_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ofb_document_leaver",
                schema: "hrm",
                table: "ofb_document",
                column: "leaver_id");

            migrationBuilder.CreateIndex(
                name: "IX_ofb_document_signed_file_id",
                schema: "hrm",
                table: "ofb_document",
                column: "signed_file_id");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_document_draft",
                schema: "hrm",
                table: "ofb_document",
                columns: new[] { "leaver_id", "doc_type" },
                unique: true,
                filter: "status = 'Draft'");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_exit_interview_recorded",
                schema: "hrm",
                table: "ofb_exit_interview",
                column: "recorded_at");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_exit_interview_leaver",
                schema: "hrm",
                table: "ofb_exit_interview",
                column: "leaver_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ofb_handover_event_item_id",
                schema: "hrm",
                table: "ofb_handover_event",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_handover_item_leaver",
                schema: "hrm",
                table: "ofb_handover_item",
                column: "leaver_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_handover_item_receiver",
                schema: "hrm",
                table: "ofb_handover_item",
                column: "receiver_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_handover_session_leaver",
                schema: "hrm",
                table: "ofb_handover_session",
                column: "leaver_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_handover_session_receiver",
                schema: "hrm",
                table: "ofb_handover_session",
                column: "receiver_id");

            migrationBuilder.CreateIndex(
                name: "IX_ofb_leaver_agreement_file_id",
                schema: "hrm",
                table: "ofb_leaver",
                column: "agreement_file_id");

            migrationBuilder.CreateIndex(
                name: "IX_ofb_leaver_process_id",
                schema: "hrm",
                table: "ofb_leaver",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_leaver_resignation",
                schema: "hrm",
                table: "ofb_leaver",
                column: "resignation_id");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_leaver_employee_open",
                schema: "hrm",
                table: "ofb_leaver",
                column: "employee_id",
                unique: true,
                filter: "status = 'Active'");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_library_item_process",
                schema: "hrm",
                table: "ofb_library_item",
                columns: new[] { "process_id", "kind" });

            migrationBuilder.CreateIndex(
                name: "ix_ofb_message_process",
                schema: "hrm",
                table: "ofb_message",
                columns: new[] { "process_id", "channel", "id" });

            migrationBuilder.CreateIndex(
                name: "IX_ofb_outcome_step_id",
                schema: "hrm",
                table: "ofb_outcome",
                column: "step_id");

            migrationBuilder.CreateIndex(
                name: "IX_ofb_prep_task_process_id",
                schema: "hrm",
                table: "ofb_prep_task",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "IX_ofb_prep_task_step_id",
                schema: "hrm",
                table: "ofb_prep_task",
                column: "step_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_process_status_lwd",
                schema: "hrm",
                table: "ofb_process",
                columns: new[] { "status", "last_working_day" });

            migrationBuilder.CreateIndex(
                name: "IX_ofb_process_template_id",
                schema: "hrm",
                table: "ofb_process",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_process_code",
                schema: "hrm",
                table: "ofb_process",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_ofb_reminder_log",
                schema: "hrm",
                table: "ofb_reminder_log",
                columns: new[] { "item_type", "item_id", "due_at", "milestone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ofb_resignation_agreement_file_id",
                schema: "hrm",
                table: "ofb_resignation",
                column: "agreement_file_id");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_resignation_employee_pending",
                schema: "hrm",
                table: "ofb_resignation",
                column: "employee_id",
                unique: true,
                filter: "status IN ('Submitted','InApproval')");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_resignation_approval_step",
                schema: "hrm",
                table: "ofb_resignation_approval",
                columns: new[] { "resignation_id", "step_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ofb_return_item_leaver",
                schema: "hrm",
                table: "ofb_return_item",
                column: "leaver_id");

            migrationBuilder.CreateIndex(
                name: "ux_ofb_settlement_input_leaver",
                schema: "hrm",
                table: "ofb_settlement_input",
                column: "leaver_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ofb_settlement_line_settlement_id",
                schema: "hrm",
                table: "ofb_settlement_line",
                column: "settlement_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_step_due",
                schema: "hrm",
                table: "ofb_step",
                columns: new[] { "completed_at", "due_at" });

            migrationBuilder.CreateIndex(
                name: "IX_ofb_step_process_id",
                schema: "hrm",
                table: "ofb_step",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ix_ofb_task_progress_task",
                schema: "hrm",
                table: "ofb_task_progress",
                columns: new[] { "process_id", "task_code", "id" });

            migrationBuilder.CreateIndex(
                name: "IX_ofb_template_step_template_id",
                schema: "hrm",
                table: "ofb_template_step",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "ix_org_employment_manager",
                schema: "hrm",
                table: "org_employment",
                column: "manager_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ofb_access_revocation",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_clearance",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_document",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_exit_interview",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_handover_event",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_handover_session",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_library_item",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_message",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_outcome",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_prep_task",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_reminder_log",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_resignation_approval",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_return_item",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_settlement_line",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_task_progress",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_template_step",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "org_employment",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_handover_item",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_step",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_settlement_input",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_leaver",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_process",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_resignation",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_template",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "ofb_file",
                schema: "hrm");

            migrationBuilder.DropColumn(
                name: "return_condition",
                schema: "hrm",
                table: "shared_asset_ledger");
        }
    }
}
