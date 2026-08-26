using Npgsql;

const string connectionKey = "SAMPLE_DATABASE_CONNECTION_STRING";
var connectionString = Environment.GetEnvironmentVariable(connectionKey)
    ?? throw new InvalidOperationException($"{connectionKey} is required.");

if (args is ["migrate"])
{
    await ApplyMigrationAsync(connectionString);
    throw new InvalidOperationException(
        "Deliberate preview fixture migration failure.");
}

if (args is ["worker"])
{
    await RunWorkerAsync(connectionString);
    return;
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet(
    "/health",
    async (CancellationToken cancellationToken) =>
    {
        try
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            command.CommandTimeout = 5;
            await command.ExecuteScalarAsync(cancellationToken);
            return Results.Ok(new { status = "healthy" });
        }
        catch (Exception exception) when (exception is NpgsqlException or TimeoutException)
        {
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    });

app.MapGet(
    "/api/message",
    async (CancellationToken cancellationToken) =>
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "SELECT message FROM sample.messages WHERE id = 1",
            connection);
        command.CommandTimeout = 5;
        var message = (string?)await command.ExecuteScalarAsync(cancellationToken);
        return Results.Ok(
            new
            {
                message,
                sourceSha = Environment.GetEnvironmentVariable("SAMPLE_SOURCE_SHA") ?? "unknown",
            });
    });

await app.RunAsync();

static async Task RunWorkerAsync(string connectionString)
{
    while (true)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            "SELECT message FROM sample.messages WHERE id = 1",
            connection);
        command.CommandTimeout = 5;
        _ = await command.ExecuteScalarAsync();
        await Task.Delay(TimeSpan.FromSeconds(5));
    }
}

static async Task ApplyMigrationAsync(string connectionString)
{
    const string sql = """
        CREATE SCHEMA IF NOT EXISTS sample;
        CREATE TABLE IF NOT EXISTS sample.migrations
        (
            name text PRIMARY KEY,
            applied_at timestamptz NOT NULL DEFAULT transaction_timestamp()
        );
        CREATE TABLE IF NOT EXISTS sample.messages
        (
            id integer PRIMARY KEY,
            message text NOT NULL
        );
        INSERT INTO sample.migrations (name)
        VALUES ('0001_sample_message')
        ON CONFLICT (name) DO NOTHING;
        INSERT INTO sample.messages (id, message)
        VALUES (1, 'Hello from the Dokci sample stack')
        ON CONFLICT (id) DO NOTHING;
        """;

    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new NpgsqlCommand(sql, connection);
    command.CommandTimeout = 10;
    await command.ExecuteNonQueryAsync();
    Console.WriteLine("sample migration 0001 is present");
}
