using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GSBC.ChurchApp.Features.Outreach.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class OutreachV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "walkers",
                schema: "outreach");

            migrationBuilder.DropColumn(
                name: "leaderboard",
                schema: "outreach",
                table: "campaigns");

            migrationBuilder.AddColumn<int>(
                name: "driven_metres",
                schema: "outreach",
                table: "walks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "freeform",
                schema: "outreach",
                table: "walks",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "letterboxing_metres",
                schema: "outreach",
                table: "walks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "tracts",
                schema: "outreach",
                table: "walks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "driven_metres",
                schema: "outreach",
                table: "walk_pieces",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "letterboxing",
                schema: "outreach",
                table: "walk_pieces",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "region",
                schema: "outreach",
                table: "walk_pieces",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "lapsed_at",
                schema: "outreach",
                table: "skips",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "batch_id",
                schema: "outreach",
                table: "coverage",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ended",
                schema: "outreach",
                table: "claims",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "deleted_at",
                schema: "outreach",
                table: "campaigns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "batches",
                schema: "outreach",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: false),
                    on = table.Column<DateOnly>(type: "date", nullable: false),
                    area_lats = table.Column<List<double>>(type: "double precision[]", nullable: false),
                    area_lngs = table.Column<List<double>>(type: "double precision[]", nullable: false),
                    stretches = table.Column<int>(type: "integer", nullable: false),
                    letterboxes = table.Column<int>(type: "integer", nullable: false),
                    entered_by = table.Column<Guid>(type: "uuid", nullable: true),
                    entered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_batches", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "boundaries",
                schema: "outreach",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    lats = table.Column<List<double>>(type: "double precision[]", nullable: false),
                    lngs = table.Column<List<double>>(type: "double precision[]", nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_boundaries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversations",
                schema: "outreach",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: false),
                    walk_id = table.Column<Guid>(type: "uuid", nullable: true),
                    log_id = table.Column<Guid>(type: "uuid", nullable: true),
                    at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    happened = table.Column<int[]>(type: "integer[]", nullable: false),
                    at_a_door = table.Column<bool>(type: "boolean", nullable: false),
                    address_key = table.Column<long>(type: "bigint", nullable: false),
                    region = table.Column<string>(type: "text", nullable: false),
                    street = table.Column<string>(type: "text", nullable: false),
                    side = table.Column<int>(type: "integer", nullable: false),
                    along = table.Column<int>(type: "integer", nullable: false),
                    lat = table.Column<double>(type: "double precision", nullable: false),
                    lng = table.Column<double>(type: "double precision", nullable: false),
                    label = table.Column<string>(type: "text", nullable: false),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    prayer_point = table.Column<string>(type: "text", nullable: false),
                    follow_up_wanted = table.Column<bool>(type: "boolean", nullable: false),
                    contact = table.Column<string>(type: "text", nullable: false),
                    followed_up_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    retired_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    retired_by = table.Column<Guid>(type: "uuid", nullable: true),
                    answered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    answer = table.Column<string>(type: "text", nullable: false),
                    install_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conversations", x => x.id);
                });

            migrationBuilder.Sql(MovedFollowUps);

            migrationBuilder.DropTable(
                name: "follow_ups",
                schema: "outreach");

            migrationBuilder.Sql("UPDATE outreach.walks SET letterboxing_metres = metres;");

            migrationBuilder.CreateTable(
                name: "goals",
                schema: "outreach",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: true),
                    area_lats = table.Column<List<double>>(type: "double precision[]", nullable: false),
                    area_lngs = table.Column<List<double>>(type: "double precision[]", nullable: false),
                    regions = table.Column<List<string>>(type: "text[]", nullable: false),
                    counts = table.Column<int>(type: "integer", nullable: false),
                    target = table.Column<int>(type: "integer", nullable: false),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: false),
                    target_on = table.Column<DateOnly>(type: "date", nullable: true),
                    area_letterboxes = table.Column<int>(type: "integer", nullable: false),
                    area_letterboxes_done = table.Column<int>(type: "integer", nullable: false),
                    counted = table.Column<int>(type: "integer", nullable: false),
                    share = table.Column<double>(type: "double precision", nullable: false),
                    reached_on = table.Column<DateOnly>(type: "date", nullable: true),
                    on_pace_for = table.Column<DateOnly>(type: "date", nullable: true),
                    worked_out_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_goals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "logs",
                schema: "outreach",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: false),
                    on = table.Column<DateOnly>(type: "date", nullable: false),
                    tracts = table.Column<int>(type: "integer", nullable: false),
                    at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    install_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "names",
                schema: "outreach",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_names", x => x.user_id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_coverage_batch_id",
                schema: "outreach",
                table: "coverage",
                column: "batch_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_install_id_at",
                schema: "outreach",
                table: "conversations",
                columns: new[] { "install_id", "at" });

            migrationBuilder.CreateIndex(
                name: "ix_conversations_log_id",
                schema: "outreach",
                table: "conversations",
                column: "log_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_user_id",
                schema: "outreach",
                table: "conversations",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_conversations_walk_id",
                schema: "outreach",
                table: "conversations",
                column: "walk_id");

            migrationBuilder.CreateIndex(
                name: "ix_logs_install_id_at",
                schema: "outreach",
                table: "logs",
                columns: new[] { "install_id", "at" });

            migrationBuilder.CreateIndex(
                name: "ix_logs_user_id",
                schema: "outreach",
                table: "logs",
                column: "user_id");

            migrationBuilder.Sql(ReportingViews);
            migrationBuilder.Sql(ReportingReader);
        }

        private const string MovedFollowUps = """
            INSERT INTO outreach.conversations (id, campaign_id, at, happened, at_a_door, address_key, region, street, side, along, lat, lng, label,
                first_name, prayer_point, follow_up_wanted, contact, followed_up_at, answer, install_id, user_id, changed_at)
            SELECT id, campaign_id, at, '{}', true, address_key, region, street, side, along, lat, lng, label,
                first_name, note, true, contact, done_at, '', install_id, user_id, at
            FROM outreach.follow_ups;
            """;

        private const string ReportingViews = """
            CREATE SCHEMA IF NOT EXISTS reporting;

            CREATE VIEW reporting.outreach_campaigns AS
            SELECT c.id, c.name, c.handed_out, c.starts_on, c.ends_on, c.general,
                CASE c.stage WHEN 0 THEN 'Ongoing' WHEN 1 THEN 'Preparing' WHEN 2 THEN 'Wrapping up' WHEN 3 THEN 'Finished' END AS stage,
                c.deleted_at IS NOT NULL AS deleted, c.deleted_at, c.created_at, cardinality(c.area_lats) > 0 AS has_area, c.regions
            FROM outreach.campaigns c;

            CREATE VIEW reporting.outreach_walks AS
            SELECT w.id, w.started_at, (w.started_at AT TIME ZONE 'Australia/Brisbane')::date AS walked_on, w.last_at, w.ended,
                w.campaigns AS campaign_ids,
                (SELECT string_agg(c.name, ', ' ORDER BY c.name) FROM outreach.campaigns c WHERE c.id = ANY (w.campaigns)) AS campaigns,
                CASE w.mode WHEN 1 THEN 'Doorknocking' ELSE 'Letterboxing' END AS planned_as,
                w.doors > 0 OR w.mode = 1 AS doorknocked, w.freeform, w.metres, w.letterboxing_metres,
                CASE WHEN w.metres > 0 THEN round(w.letterboxing_metres::numeric / w.metres, 2) END AS letterboxing_share,
                w.driven_metres, w.letterboxes, w.doors, w.conversations, w.tracts, w.with_partner, w.day_id, w.route_id,
                w.doubtful = '' AS counted, NULLIF(w.doubtful, '') AS doubtful_because, n.name AS walker
            FROM outreach.walks w
            LEFT JOIN outreach.names n ON n.user_id = w.user_id;

            CREATE VIEW reporting.outreach_coverage AS
            SELECT v.id, v.campaign_id, c.name AS campaign, v.region, v.street, CASE v.side WHEN 0 THEN 'Left' ELSE 'Right' END AS side,
                v."from" AS from_thousandths, v."to" AS to_thousandths, v.middle_lat, v.middle_lng, v.metres, v.letterboxes, v.at,
                (v.at AT TIME ZONE 'Australia/Brisbane')::date AS done_on,
                CASE v.source WHEN 0 THEN 'A walk' WHEN 1 THEN 'An outreach day''s route' WHEN 2 THEN 'An area' WHEN 3 THEN 'Old records' END AS source,
                v.walk_id, v.day_id, v.batch_id, v.expired_at
            FROM outreach.coverage v
            LEFT JOIN outreach.campaigns c ON c.id = v.campaign_id;

            CREATE VIEW reporting.outreach_conversations AS
            SELECT t.id, t.at, (t.at AT TIME ZONE 'Australia/Brisbane')::date AS said_on, t.campaign_id, c.name AS campaign, t.walk_id, t.log_id,
                t.at_a_door,
                ARRAY(SELECT CASE h WHEN 0 THEN 'Shared the gospel' WHEN 1 THEN 'Invited them to church' WHEN 2 THEN 'Prayed with them' ELSE 'Other' END
                      FROM unnest(t.happened) AS h) AS what_happened,
                NULLIF(t.first_name, '') AS first_name, NULLIF(t.prayer_point, '') AS prayer_point, t.follow_up_wanted, t.followed_up_at,
                t.retired_at, t.answered_at, NULLIF(t.answer, '') AS answer, n.name AS written_by
            FROM outreach.conversations t
            LEFT JOIN outreach.campaigns c ON c.id = t.campaign_id
            LEFT JOIN outreach.names n ON n.user_id = t.user_id;

            CREATE VIEW reporting.outreach_logged AS
            SELECT l.id, l."on" AS handed_out_on, l.campaign_id, c.name AS campaign, l.tracts, l.at AS logged_at, n.name AS logged_by,
                (SELECT count(*) FROM outreach.conversations t WHERE t.log_id = l.id) AS conversations
            FROM outreach.logs l
            LEFT JOIN outreach.campaigns c ON c.id = l.campaign_id
            LEFT JOIN outreach.names n ON n.user_id = l.user_id;

            CREATE VIEW reporting.outreach_days AS
            SELECT d.id, d.campaign_id, c.name AS campaign, d.starts_at, d.ends_at, (d.starts_at AT TIME ZONE 'Australia/Brisbane')::date AS held_on,
                d.meeting_place, CASE d.mode WHEN 1 THEN 'Doorknocking' ELSE 'Letterboxing' END AS planned_as, d.published,
                (SELECT count(*) FROM outreach.routes r WHERE r.day_id = d.id) AS routes,
                (SELECT count(*) FROM outreach.walks w WHERE w.day_id = d.id) AS walks,
                (SELECT coalesce(sum(w.letterboxes), 0) FROM outreach.walks w WHERE w.day_id = d.id AND w.doubtful = '') AS letterboxes
            FROM outreach.days d
            LEFT JOIN outreach.campaigns c ON c.id = d.campaign_id;

            CREATE VIEW reporting.outreach_goals AS
            SELECT g.id, g.name, g.campaign_id, coalesce(c.name, 'Any campaign') AS campaign,
                CASE g.counts WHEN 1 THEN 'Letterboxes' WHEN 2 THEN 'Tracts handed out' WHEN 3 THEN 'Conversations' END AS counts, NULLIF(g.target, 0) AS target,
                cardinality(g.area_lats) > 0 AS has_area, g.starts_on, g.target_on, g.area_letterboxes, g.area_letterboxes_done, g.counted,
                round(g.share::numeric, 3) AS share, g.reached_on, g.on_pace_for, g.worked_out_at
            FROM outreach.goals g
            LEFT JOIN outreach.campaigns c ON c.id = g.campaign_id;

            CREATE VIEW reporting.outreach_old_records AS
            SELECT b.id, b.name, b.campaign_id, c.name AS campaign, b."on" AS done_on, b.stretches, b.letterboxes, b.entered_at, n.name AS entered_by
            FROM outreach.batches b
            LEFT JOIN outreach.campaigns c ON c.id = b.campaign_id
            LEFT JOIN outreach.names n ON n.user_id = b.entered_by;
            """;

        private const string ReportingReader = """
            SELECT pg_advisory_xact_lock(hashtext('reporting_reader'));
            DO $$
            BEGIN
                CREATE ROLE reporting_reader NOLOGIN;
            EXCEPTION WHEN duplicate_object OR unique_violation THEN NULL;
            END
            $$;
            GRANT USAGE ON SCHEMA reporting TO reporting_reader;
            GRANT SELECT ON ALL TABLES IN SCHEMA reporting TO reporting_reader;
            ALTER DEFAULT PRIVILEGES IN SCHEMA reporting GRANT SELECT ON TABLES TO reporting_reader;
            """;

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP VIEW reporting.outreach_campaigns, reporting.outreach_walks, reporting.outreach_coverage, reporting.outreach_conversations,
                    reporting.outreach_logged, reporting.outreach_days, reporting.outreach_goals, reporting.outreach_old_records;
                """);

            migrationBuilder.DropTable(
                name: "batches",
                schema: "outreach");

            migrationBuilder.DropTable(
                name: "boundaries",
                schema: "outreach");

            migrationBuilder.DropTable(
                name: "conversations",
                schema: "outreach");

            migrationBuilder.DropTable(
                name: "goals",
                schema: "outreach");

            migrationBuilder.DropTable(
                name: "logs",
                schema: "outreach");

            migrationBuilder.DropTable(
                name: "names",
                schema: "outreach");

            migrationBuilder.DropIndex(
                name: "ix_coverage_batch_id",
                schema: "outreach",
                table: "coverage");

            migrationBuilder.DropColumn(
                name: "driven_metres",
                schema: "outreach",
                table: "walks");

            migrationBuilder.DropColumn(
                name: "freeform",
                schema: "outreach",
                table: "walks");

            migrationBuilder.DropColumn(
                name: "letterboxing_metres",
                schema: "outreach",
                table: "walks");

            migrationBuilder.DropColumn(
                name: "tracts",
                schema: "outreach",
                table: "walks");

            migrationBuilder.DropColumn(
                name: "driven_metres",
                schema: "outreach",
                table: "walk_pieces");

            migrationBuilder.DropColumn(
                name: "letterboxing",
                schema: "outreach",
                table: "walk_pieces");

            migrationBuilder.DropColumn(
                name: "region",
                schema: "outreach",
                table: "walk_pieces");

            migrationBuilder.DropColumn(
                name: "lapsed_at",
                schema: "outreach",
                table: "skips");

            migrationBuilder.DropColumn(
                name: "batch_id",
                schema: "outreach",
                table: "coverage");

            migrationBuilder.DropColumn(
                name: "ended",
                schema: "outreach",
                table: "claims");

            migrationBuilder.DropColumn(
                name: "deleted_at",
                schema: "outreach",
                table: "campaigns");

            migrationBuilder.AddColumn<bool>(
                name: "leaderboard",
                schema: "outreach",
                table: "campaigns",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "follow_ups",
                schema: "outreach",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    address_key = table.Column<long>(type: "bigint", nullable: false),
                    along = table.Column<int>(type: "integer", nullable: false),
                    at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    campaign_id = table.Column<Guid>(type: "uuid", nullable: false),
                    contact = table.Column<string>(type: "text", nullable: false),
                    done_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    install_id = table.Column<Guid>(type: "uuid", nullable: true),
                    label = table.Column<string>(type: "text", nullable: false),
                    lat = table.Column<double>(type: "double precision", nullable: false),
                    lng = table.Column<double>(type: "double precision", nullable: false),
                    note = table.Column<string>(type: "text", nullable: false),
                    region = table.Column<string>(type: "text", nullable: false),
                    side = table.Column<int>(type: "integer", nullable: false),
                    street = table.Column<string>(type: "text", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_follow_ups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "walkers",
                schema: "outreach",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    by_name = table.Column<bool>(type: "boolean", nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_walkers", x => x.user_id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_follow_ups_install_id_at",
                schema: "outreach",
                table: "follow_ups",
                columns: new[] { "install_id", "at" });

            migrationBuilder.CreateIndex(
                name: "ix_follow_ups_user_id",
                schema: "outreach",
                table: "follow_ups",
                column: "user_id");
        }
    }
}
