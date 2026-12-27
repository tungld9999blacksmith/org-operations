using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HRM.Platform.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OnboardingComplete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_onb_case_status",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.CreateSequence(
                name: "onb_portal_user_seq",
                schema: "hrm",
                startValue: 1000000L);

            migrationBuilder.CreateSequence(
                name: "tkt_ticket_code_seq",
                schema: "hrm");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "completed_at",
                schema: "hrm",
                table: "onb_step",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "creates_ticket",
                schema: "hrm",
                table: "onb_step",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "decline_reason",
                schema: "hrm",
                table: "onb_step",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<List<long>>(
                name: "document_ids",
                schema: "hrm",
                table: "onb_step",
                type: "bigint[]",
                nullable: false,
                defaultValueSql: "'{}'::bigint[]");

            migrationBuilder.AddColumn<bool>(
                name: "is_tracked",
                schema: "hrm",
                table: "onb_step",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "owner_department_id",
                schema: "hrm",
                table: "onb_step",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "owner_status",
                schema: "hrm",
                table: "onb_step",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "None");

            migrationBuilder.AddColumn<long>(
                name: "owner_user_id",
                schema: "hrm",
                table: "onb_step",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ticket_done_at",
                schema: "hrm",
                table: "onb_step",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phone",
                schema: "hrm",
                table: "onb_process_person",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "cancel_requested_at",
                schema: "hrm",
                table: "onb_case",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "closed_at",
                schema: "hrm",
                table: "onb_case",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "portal_user_id",
                schema: "hrm",
                table: "onb_case",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "probation_end_date",
                schema: "hrm",
                table: "onb_case",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "probation_review_date",
                schema: "hrm",
                table: "onb_case",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ready_day1_at",
                schema: "hrm",
                table: "onb_case",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ntf_notification",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: true),
                    role = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    link = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    read_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    read_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ntf_notification", x => x.id);
                    table.CheckConstraint("ck_ntf_notification_target", "(user_id IS NULL) <> (role IS NULL)");
                });

            migrationBuilder.CreateTable(
                name: "onb_ai_suggestion",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    feature = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    target_ref = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    output = table.Column<string>(type: "text", nullable: false),
                    model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    prompt_version = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    requested_by = table.Column<long>(type: "bigint", nullable: false),
                    requested_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    applied_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    applied_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_ai_suggestion", x => x.id);
                    table.CheckConstraint("ck_onb_ai_suggestion_status", "status IN ('Pending','Applied','Dismissed')");
                    table.ForeignKey(
                        name: "FK_onb_ai_suggestion_onb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_consent",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    policy_version = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    agreed_by = table.Column<long>(type: "bigint", nullable: false),
                    agreed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_consent", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_consent_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_document",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    doc_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    file_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ocr_pending = table.Column<bool>(type: "boolean", nullable: false),
                    supplement_due = table.Column<DateOnly>(type: "date", nullable: true),
                    supplement_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    on_behalf = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    accepted_by = table.Column<long>(type: "bigint", nullable: true),
                    original_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    original_verified_by = table.Column<long>(type: "bigint", nullable: true),
                    original_returned = table.Column<bool>(type: "boolean", nullable: false),
                    original_differences = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    superseded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_document", x => x.id);
                    table.CheckConstraint("ck_onb_document_file", "status = 'Deferred' OR file_key IS NOT NULL");
                    table.CheckConstraint("ck_onb_document_status", "status IN ('NotSubmitted','Submitted','NeedsSupplement','Accepted','OriginalVerified','Deferred')");
                    table.CheckConstraint("ck_onb_document_verified", "status <> 'OriginalVerified' OR (accepted_at IS NOT NULL AND original_returned)");
                    table.ForeignKey(
                        name: "FK_onb_document_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_integration_plan",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    buddy_user_id = table.Column<long>(type: "bigint", nullable: true),
                    buddy_set_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    goals_set_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    checkins = table.Column<string>(type: "jsonb", nullable: true),
                    goals = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_integration_plan", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_integration_plan_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_library_item",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    doc_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    source = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    content = table.Column<string>(type: "text", nullable: true),
                    ai_generated = table.Column<bool>(type: "boolean", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_library_item", x => x.id);
                    table.CheckConstraint("ck_onb_library_item_content", "(file_key IS NULL) <> (content IS NULL)");
                    table.ForeignKey(
                        name: "FK_onb_library_item_onb_process_process_id",
                        column: x => x.process_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_mail",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    mail_key = table.Column<Guid>(type: "uuid", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    template_id = table.Column<long>(type: "bigint", nullable: true),
                    recipients = table.Column<List<string>>(type: "text[]", nullable: false),
                    delivered_count = table.Column<int>(type: "integer", nullable: false),
                    subject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    body = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: false),
                    ai_generated = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sent_by = table.Column<long>(type: "bigint", nullable: false),
                    queued_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_mail", x => x.id);
                    table.CheckConstraint("ck_onb_mail_status", "status IN ('Queued','Sent','Failed')");
                    table.ForeignKey(
                        name: "FK_onb_mail_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_outcome",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    assignee_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    assignee_ref = table.Column<long>(type: "bigint", nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_by = table.Column<long>(type: "bigint", nullable: true),
                    completed_role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    on_behalf = table.Column<bool>(type: "boolean", nullable: false),
                    result_text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    step_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_outcome", x => x.id);
                    table.CheckConstraint("ck_onb_outcome_assignee_type", "assignee_type IN ('Dept','User','NewHire')");
                    table.ForeignKey(
                        name: "FK_onb_outcome_onb_step_step_id",
                        column: x => x.step_id,
                        principalSchema: "hrm",
                        principalTable: "onb_step",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_policy_ack",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    policy_id = table.Column<long>(type: "bigint", nullable: false),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_policy_ack", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_policy_ack_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_prep_note",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    author_id = table.Column<long>(type: "bigint", nullable: false),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    prep_task_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_prep_note", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_prep_note_onb_prep_task_prep_task_id",
                        column: x => x.prep_task_id,
                        principalSchema: "hrm",
                        principalTable: "onb_prep_task",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_session",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    start_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    room = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_session", x => x.id);
                    table.CheckConstraint("ck_onb_session_time", "end_at > start_at");
                });

            migrationBuilder.CreateTable(
                name: "onb_track_message",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    channel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    item_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    author_id = table.Column<long>(type: "bigint", nullable: false),
                    author_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    author_role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    pinned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_track_message", x => x.id);
                    table.CheckConstraint("ck_onb_track_message_channel", "channel IN ('Common','Internal')");
                    table.ForeignKey(
                        name: "FK_onb_track_message_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "org_department",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_org_department", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shared_asset_ledger",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_ref = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    asset_kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    asset_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    source_ticket_id = table.Column<long>(type: "bigint", nullable: false),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    issued_by = table.Column<long>(type: "bigint", nullable: false),
                    returned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    returned_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shared_asset_ledger", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shared_audit_log",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    actor_id = table.Column<long>(type: "bigint", nullable: false),
                    action = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    entity_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    entity_id = table.Column<long>(type: "bigint", nullable: true),
                    detail = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    on_behalf = table.Column<bool>(type: "boolean", nullable: false),
                    trace_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shared_audit_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shared_reminder_log",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    item_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    item_id = table.Column<long>(type: "bigint", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    milestone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shared_reminder_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tkt_ticket",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    description_source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    ai_suggestion_id = table.Column<long>(type: "bigint", nullable: true),
                    kind = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    source_module = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    source_ref = table.Column<long>(type: "bigint", nullable: false),
                    process_id = table.Column<long>(type: "bigint", nullable: false),
                    process_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    assignee_id = table.Column<long>(type: "bigint", nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    accept_due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    schedule_text = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    place = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    closed_by = table.Column<long>(type: "bigint", nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tkt_ticket", x => x.id);
                    table.CheckConstraint("ck_tkt_ticket_closed", "(closed_at IS NOT NULL) = (status IN ('Declined','Done'))");
                    table.CheckConstraint("ck_tkt_ticket_kind", "kind IN ('Task','Provision','Recovery')");
                    table.CheckConstraint("ck_tkt_ticket_recipient", "assignee_id IS NOT NULL OR department_id IS NOT NULL");
                    table.CheckConstraint("ck_tkt_ticket_status", "status IN ('Sent','Pending','Accepted','DeptAssigned','Declined','Done')");
                });

            migrationBuilder.CreateTable(
                name: "onb_document_field",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    field_key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ocr_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ocr_confidence = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: true),
                    final_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_identity = table.Column<bool>(type: "boolean", nullable: false),
                    confirmed_by = table.Column<long>(type: "bigint", nullable: true),
                    confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    document_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_document_field", x => x.id);
                    table.CheckConstraint("ck_onb_document_field_confidence", "ocr_confidence BETWEEN 0 AND 1");
                    table.ForeignKey(
                        name: "FK_onb_document_field_onb_document_document_id",
                        column: x => x.document_id,
                        principalSchema: "hrm",
                        principalTable: "onb_document",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "onb_document_flag",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    field_key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    message = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    related_document_id = table.Column<long>(type: "bigint", nullable: true),
                    resolved_by = table.Column<long>(type: "bigint", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    resolution_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    document_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_document_flag", x => x.id);
                    table.CheckConstraint("ck_onb_document_flag_kind", "kind IN ('Inconsistent','Missing','Expired','CheckOriginal')");
                    table.CheckConstraint("ck_onb_document_flag_resolved", "resolved_at IS NULL OR resolution_note IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_onb_document_flag_onb_document_document_id",
                        column: x => x.document_id,
                        principalSchema: "hrm",
                        principalTable: "onb_document",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "onb_outcome_ack",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    process_person_id = table.Column<long>(type: "bigint", nullable: false),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    outcome_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_outcome_ack", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_outcome_ack_onb_outcome_outcome_id",
                        column: x => x.outcome_id,
                        principalSchema: "hrm",
                        principalTable: "onb_outcome",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_onb_outcome_ack_onb_process_person_process_person_id",
                        column: x => x.process_person_id,
                        principalSchema: "hrm",
                        principalTable: "onb_process_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onb_session_attendee",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    present = table.Column<bool>(type: "boolean", nullable: true),
                    score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    passed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    session_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onb_session_attendee", x => x.id);
                    table.ForeignKey(
                        name: "FK_onb_session_attendee_onb_case_case_id",
                        column: x => x.case_id,
                        principalSchema: "hrm",
                        principalTable: "onb_case",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_onb_session_attendee_onb_session_session_id",
                        column: x => x.session_id,
                        principalSchema: "hrm",
                        principalTable: "onb_session",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "org_employee",
                schema: "hrm",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    job_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    department_id = table.Column<long>(type: "bigint", nullable: true),
                    is_lead = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_org_employee", x => x.user_id);
                    table.ForeignKey(
                        name: "FK_org_employee_org_department_department_id",
                        column: x => x.department_id,
                        principalSchema: "hrm",
                        principalTable: "org_department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tkt_ticket_history",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    actor_id = table.Column<long>(type: "bigint", nullable: false),
                    note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ticket_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tkt_ticket_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_tkt_ticket_history_tkt_ticket_ticket_id",
                        column: x => x.ticket_id,
                        principalSchema: "hrm",
                        principalTable: "tkt_ticket",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tkt_ticket_person",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    person_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    job_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    asset_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ticket_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tkt_ticket_person", x => x.id);
                    table.ForeignKey(
                        name: "FK_tkt_ticket_person_tkt_ticket_ticket_id",
                        column: x => x.ticket_id,
                        principalSchema: "hrm",
                        principalTable: "tkt_ticket",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "org_busy_slot",
                schema: "hrm",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_org_busy_slot", x => x.id);
                    table.CheckConstraint("ck_org_busy_slot_range", "ends_at > starts_at");
                    table.ForeignKey(
                        name: "FK_org_busy_slot_org_employee_employee_id",
                        column: x => x.employee_id,
                        principalSchema: "hrm",
                        principalTable: "org_employee",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_onb_step_due_open",
                schema: "hrm",
                table: "onb_step",
                column: "due_at",
                filter: "completed_at IS NULL AND deleted_at IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "ck_onb_step_owner",
                schema: "hrm",
                table: "onb_step",
                sql: "owner_user_id IS NULL OR owner_department_id IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "ck_onb_step_owner_status",
                schema: "hrm",
                table: "onb_step",
                sql: "owner_status IN ('None','Sent','DeptAssigned','Pending','Accepted','Declined')");

            migrationBuilder.CreateIndex(
                name: "ux_onb_case_portal_user",
                schema: "hrm",
                table: "onb_case",
                column: "portal_user_id",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_onb_case_closed",
                schema: "hrm",
                table: "onb_case",
                sql: "(closed_at IS NOT NULL) = (status IN ('Closed','Cancelled'))");

            migrationBuilder.AddCheckConstraint(
                name: "ck_onb_case_status",
                schema: "hrm",
                table: "onb_case",
                sql: "status IN ('Preparing','ReadyDay1','Integrating','Closed','Cancelled')");

            migrationBuilder.CreateIndex(
                name: "ix_ntf_notification_role",
                schema: "hrm",
                table: "ntf_notification",
                columns: new[] { "role", "read_at" });

            migrationBuilder.CreateIndex(
                name: "ix_ntf_notification_user",
                schema: "hrm",
                table: "ntf_notification",
                columns: new[] { "user_id", "read_at" });

            migrationBuilder.CreateIndex(
                name: "IX_onb_ai_suggestion_process_id",
                schema: "hrm",
                table: "onb_ai_suggestion",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ux_onb_consent_case_version",
                schema: "hrm",
                table: "onb_consent",
                columns: new[] { "case_id", "policy_version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onb_document_status",
                schema: "hrm",
                table: "onb_document",
                columns: new[] { "status", "case_id" });

            migrationBuilder.CreateIndex(
                name: "ux_onb_document_case_type_current",
                schema: "hrm",
                table: "onb_document",
                columns: new[] { "case_id", "doc_type" },
                unique: true,
                filter: "superseded_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_onb_document_field_key",
                schema: "hrm",
                table: "onb_document_field",
                columns: new[] { "document_id", "field_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onb_document_flag_open",
                schema: "hrm",
                table: "onb_document_flag",
                column: "document_id",
                filter: "resolved_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_onb_integration_plan_case",
                schema: "hrm",
                table: "onb_integration_plan",
                column: "case_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onb_library_item_process",
                schema: "hrm",
                table: "onb_library_item",
                columns: new[] { "process_id", "kind" });

            migrationBuilder.CreateIndex(
                name: "ix_onb_mail_case_status",
                schema: "hrm",
                table: "onb_mail",
                columns: new[] { "case_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ux_onb_mail_key",
                schema: "hrm",
                table: "onb_mail",
                column: "mail_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onb_outcome_step",
                schema: "hrm",
                table: "onb_outcome",
                column: "step_id");

            migrationBuilder.CreateIndex(
                name: "IX_onb_outcome_ack_process_person_id",
                schema: "hrm",
                table: "onb_outcome_ack",
                column: "process_person_id");

            migrationBuilder.CreateIndex(
                name: "ux_onb_outcome_ack_person",
                schema: "hrm",
                table: "onb_outcome_ack",
                columns: new[] { "outcome_id", "process_person_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_onb_policy_ack_case_policy",
                schema: "hrm",
                table: "onb_policy_ack",
                columns: new[] { "case_id", "policy_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_onb_prep_note_prep_task_id",
                schema: "hrm",
                table: "onb_prep_note",
                column: "prep_task_id");

            migrationBuilder.CreateIndex(
                name: "ix_onb_session_room",
                schema: "hrm",
                table: "onb_session",
                columns: new[] { "room", "start_at" });

            migrationBuilder.CreateIndex(
                name: "IX_onb_session_attendee_case_id",
                schema: "hrm",
                table: "onb_session_attendee",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "ux_onb_session_attendee_case",
                schema: "hrm",
                table: "onb_session_attendee",
                columns: new[] { "session_id", "case_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onb_track_message_case",
                schema: "hrm",
                table: "onb_track_message",
                columns: new[] { "case_id", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_org_busy_slot_employee",
                schema: "hrm",
                table: "org_busy_slot",
                columns: new[] { "employee_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ux_org_department_code",
                schema: "hrm",
                table: "org_department",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_org_employee_department",
                schema: "hrm",
                table: "org_employee",
                columns: new[] { "department_id", "is_lead" });

            migrationBuilder.CreateIndex(
                name: "ix_shared_asset_ledger_holder",
                schema: "hrm",
                table: "shared_asset_ledger",
                column: "employee_ref");

            migrationBuilder.CreateIndex(
                name: "ux_shared_asset_ledger_code_open",
                schema: "hrm",
                table: "shared_asset_ledger",
                column: "asset_code",
                unique: true,
                filter: "returned_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_shared_audit_log_entity",
                schema: "hrm",
                table: "shared_audit_log",
                columns: new[] { "entity_type", "entity_id", "at" });

            migrationBuilder.CreateIndex(
                name: "ux_shared_reminder_log_item_milestone",
                schema: "hrm",
                table: "shared_reminder_log",
                columns: new[] { "item_type", "item_id", "due_at", "milestone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tkt_ticket_assignee",
                schema: "hrm",
                table: "tkt_ticket",
                columns: new[] { "assignee_id", "status", "due_at" });

            migrationBuilder.CreateIndex(
                name: "ix_tkt_ticket_department",
                schema: "hrm",
                table: "tkt_ticket",
                columns: new[] { "department_id", "status", "due_at" });

            migrationBuilder.CreateIndex(
                name: "ix_tkt_ticket_process",
                schema: "hrm",
                table: "tkt_ticket",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ux_tkt_ticket_code",
                schema: "hrm",
                table: "tkt_ticket",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_tkt_ticket_source_open",
                schema: "hrm",
                table: "tkt_ticket",
                columns: new[] { "source_module", "source_ref" },
                unique: true,
                filter: "status NOT IN ('Declined','Done') AND kind <> 'Recovery'");

            migrationBuilder.CreateIndex(
                name: "ix_tkt_ticket_history_ticket",
                schema: "hrm",
                table: "tkt_ticket_history",
                column: "ticket_id");

            migrationBuilder.CreateIndex(
                name: "ux_tkt_ticket_person",
                schema: "hrm",
                table: "tkt_ticket_person",
                columns: new[] { "ticket_id", "person_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ntf_notification",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_ai_suggestion",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_consent",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_document_field",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_document_flag",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_integration_plan",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_library_item",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_mail",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_outcome_ack",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_policy_ack",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_prep_note",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_session_attendee",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_track_message",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "org_busy_slot",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "shared_asset_ledger",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "shared_audit_log",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "shared_reminder_log",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "tkt_ticket_history",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "tkt_ticket_person",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_document",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_outcome",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "onb_session",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "org_employee",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "tkt_ticket",
                schema: "hrm");

            migrationBuilder.DropTable(
                name: "org_department",
                schema: "hrm");

            migrationBuilder.DropIndex(
                name: "ix_onb_step_due_open",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropCheckConstraint(
                name: "ck_onb_step_owner",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropCheckConstraint(
                name: "ck_onb_step_owner_status",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropIndex(
                name: "ux_onb_case_portal_user",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropCheckConstraint(
                name: "ck_onb_case_closed",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropCheckConstraint(
                name: "ck_onb_case_status",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropColumn(
                name: "completed_at",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "creates_ticket",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "decline_reason",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "document_ids",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "is_tracked",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "owner_department_id",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "owner_status",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "owner_user_id",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "ticket_done_at",
                schema: "hrm",
                table: "onb_step");

            migrationBuilder.DropColumn(
                name: "phone",
                schema: "hrm",
                table: "onb_process_person");

            migrationBuilder.DropColumn(
                name: "cancel_requested_at",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropColumn(
                name: "closed_at",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropColumn(
                name: "portal_user_id",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropColumn(
                name: "probation_end_date",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropColumn(
                name: "probation_review_date",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropColumn(
                name: "ready_day1_at",
                schema: "hrm",
                table: "onb_case");

            migrationBuilder.DropSequence(
                name: "onb_portal_user_seq",
                schema: "hrm");

            migrationBuilder.DropSequence(
                name: "tkt_ticket_code_seq",
                schema: "hrm");

            migrationBuilder.AddCheckConstraint(
                name: "ck_onb_case_status",
                schema: "hrm",
                table: "onb_case",
                sql: "status IN ('Preparing')");
        }
    }
}
