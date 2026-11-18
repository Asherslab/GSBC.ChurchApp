using GSBC.ChurchApp.Features.Outreach.Api.Data;
using GSBC.ChurchApp.Platform.Data;
using GSBC.ChurchApp.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace GSBC.ChurchApp.Features.Outreach.Api.Tests;

[Integration("Migrations move existing outreach data into v2, and every reporting view reads as the read-only login, which reaches nothing else")]
public sealed class ReportingTests : IAsyncLifetime
{
    private const string BeforeV2 = "20261117083935_DayMeetingPlace";
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private TestDatabase _database = null!;
    private ServiceProvider _services = null!;

    public async ValueTask InitializeAsync()
    {
        _database = await TestDatabase.CreateAsync();
        ServiceCollection services = new();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection([new($"ConnectionStrings:{Database.ConnectionStringName}", _database.ConnectionString)])
            .Build());
        services.AddSyncData();
        services.AddOutreachData();
        _services = services.BuildServiceProvider();
    }

    public async ValueTask DisposeAsync()
    {
        await _services.DisposeAsync();
        await _database.DisposeAsync();
    }

    [Fact]
    public async Task OldFollowUpsAndWalksComeAcrossAndEveryViewReadsAsTheReader()
    {
        await using (AsyncServiceScope scope = _services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<SyncDbContext>().Database.MigrateAsync(Cancel);
            await scope.ServiceProvider.GetRequiredService<OutreachDbContext>().GetService<IMigrator>().MigrateAsync(BeforeV2, Cancel);
        }
        Guid followUp = Guid.NewGuid();
        await ExecuteAsync($"""
            INSERT INTO outreach.follow_ups (id, campaign_id, address_key, region, street, side, along, lat, lng, label, first_name, contact, note, at, done_at)
            VALUES ('{followUp}', '{Guid.NewGuid()}', 7, 'church-area', '1/2/3', 0, 400, -27.35, 152.97, '12 Sample St', 'Jo', '0400 000 000', 'Her mum', now(), NULL);
            INSERT INTO outreach.walks (id, campaigns, mode, started_at, last_at, ended, metres, letterboxes, doors, conversations, with_partner, doubtful)
            VALUES ('{Guid.NewGuid()}', '{"{}"}', 0, now(), now(), true, 2500, 90, 0, 1, false, '');
            """);

        await using (AsyncServiceScope scope = _services.CreateAsyncScope())
        {
            OutreachDbContext db = scope.ServiceProvider.GetRequiredService<OutreachDbContext>();
            await db.Database.MigrateAsync(Cancel);
            ConversationRecord moved = await db.Conversations.SingleAsync(Cancel);
            Assert.Equal((followUp, true, true, "0400 000 000", "Her mum"), (moved.Id, moved.FollowUpWanted, moved.AtADoor, moved.Contact, moved.PrayerPoint));
            WalkRecord walk = await db.Walks.SingleAsync(Cancel);
            Assert.Equal(walk.Metres, walk.LetterboxingMetres);
        }

        List<string> views = await ReadAsync("SELECT table_name FROM information_schema.views WHERE table_schema = 'reporting' ORDER BY table_name");
        Assert.Equal(["outreach_campaigns", "outreach_conversations", "outreach_coverage", "outreach_days", "outreach_goals", "outreach_logged", "outreach_old_records", "outreach_walks"],
            views);
        foreach (string view in views)
            await ReadAsync($"SET ROLE reporting_reader; SELECT 'read' FROM reporting.{view} LIMIT 1");
        Assert.Equal(["Her mum"], await ReadAsync("SET ROLE reporting_reader; SELECT prayer_point FROM reporting.outreach_conversations"));
        PostgresException denied = await Assert.ThrowsAsync<PostgresException>(() => ReadAsync("SET ROLE reporting_reader; SELECT contact FROM outreach.conversations"));
        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, denied.SqlState);
    }

    private async Task ExecuteAsync(string sql)
    {
        await using NpgsqlConnection connection = new(_database.ConnectionString);
        await connection.OpenAsync(Cancel);
        await using NpgsqlCommand command = new(sql, connection);
        await command.ExecuteNonQueryAsync(Cancel);
    }

    private async Task<List<string>> ReadAsync(string sql)
    {
        await using NpgsqlConnection connection = new(_database.ConnectionString);
        await connection.OpenAsync(Cancel);
        await using NpgsqlCommand command = new(sql, connection);
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(Cancel);
        List<string> values = [];
        do
            while (await reader.ReadAsync(Cancel))
                values.Add(reader.GetValue(0).ToString() ?? "");
        while (await reader.NextResultAsync(Cancel));
        return values;
    }
}
