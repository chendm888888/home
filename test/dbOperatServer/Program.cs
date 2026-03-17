using System.Data;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

var listenUrl = builder.Configuration["Server:Url"] ?? "http://0.0.0.0:5000";
builder.WebHost.UseUrls(listenUrl);

var connectionString = builder.Configuration.GetConnectionString("MySql")
    ?? builder.Configuration["ConnectionString"]
    ?? throw new InvalidOperationException("Missing ConnectionStrings:MySql or ConnectionString configuration.");

var logDirectory = builder.Configuration["Logging:File:Directory"] ?? "logs";
var maxLoggedBodyLength = int.TryParse(builder.Configuration["Logging:Payload:MaxBodyLength"], out var configuredMaxBodyLength)
    ? configuredMaxBodyLength
    : 8192;

builder.Logging.ClearProviders();
builder.Logging.AddProvider(new SimpleFileLoggerProvider(Path.Combine(builder.Environment.ContentRootPath, logDirectory)));

builder.Services.AddSingleton(sp =>
    new MySqlCrudService(
        connectionString,
        sp.GetRequiredService<ILogger<MySqlCrudService>>()));

var app = builder.Build();
var httpLogger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("HttpTraffic");

app.Use(async (context, next) =>
{
    var requestBody = await HttpLogFormatter.ReadRequestBodyAsync(context.Request, maxLoggedBodyLength);
    var requestLog = new
    {
        Type = "HTTP_REQUEST",
        Method = context.Request.Method,
        Path = context.Request.Path.Value,
        QueryString = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty,
        ContentType = context.Request.ContentType,
        Body = requestBody
    };
    httpLogger.LogInformation("{Entry}", HttpLogFormatter.ToJson(requestLog));

    var originalResponseBody = context.Response.Body;
    await using var responseBuffer = new MemoryStream();
    context.Response.Body = responseBuffer;
    var stopwatch = Stopwatch.StartNew();

    try
    {
        await next();
    }
    finally
    {
        stopwatch.Stop();
        responseBuffer.Position = 0;
        var responseBody = await HttpLogFormatter.ReadResponseBodyAsync(responseBuffer, maxLoggedBodyLength);
        var responseLog = new
        {
            Type = "HTTP_RESPONSE",
            Method = context.Request.Method,
            Path = context.Request.Path.Value,
            StatusCode = context.Response.StatusCode,
            DurationMs = stopwatch.ElapsedMilliseconds,
            ContentType = context.Response.ContentType,
            Body = responseBody
        };
        httpLogger.LogInformation("{Entry}", HttpLogFormatter.ToJson(responseLog));

        responseBuffer.Position = 0;
        await responseBuffer.CopyToAsync(originalResponseBody);
        context.Response.Body = originalResponseBody;
    }
});

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";

        await context.Response.WriteAsJsonAsync(new
        {
            message = exception?.Message ?? "Unexpected server error."
        });
    });
});

app.MapGet("/", () => Results.Ok(new
{
    message = "dbOperatServer is running.",
    endpoints = new[]
    {
        "GET /api/data/{table}",
        "POST /api/data/{table}",
        "PUT /api/data/{table}",
        "DELETE /api/data/{table}"
    }
}));

app.MapGet("/health", async ([FromServices] MySqlCrudService service, CancellationToken cancellationToken) =>
{
    var canConnect = await service.CanConnectAsync(cancellationToken);
    return Results.Ok(new
    {
        status = canConnect ? "ok" : "unavailable",
        database = canConnect ? "connected" : "disconnected"
    });
});

app.MapGet("/api/data/{table}", async (
    string table,
    HttpRequest request,
    [FromServices] MySqlCrudService service,
    CancellationToken cancellationToken) =>
{
    var filters = request.Query
        .Where(pair => !pair.Key.StartsWith('_'))
        .ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ToString(),
            StringComparer.OrdinalIgnoreCase);

    var options = QueryOptions.FromQuery(request.Query);
    var rows = await service.QueryAsync(table, filters, options, cancellationToken);
    return Results.Ok(rows);
});

app.MapPost("/api/data/{table}", async (
    string table,
    [FromBody] WriteRequest request,
    [FromServices] MySqlCrudService service,
    CancellationToken cancellationToken) =>
{
    var data = JsonValueConverter.ToDictionary(request.Data);
    if (data.Count == 0)
    {
        return Results.BadRequest(new { message = "Request body must include a non-empty data object." });
    }

    var insertedId = await service.InsertAsync(table, data, cancellationToken);
    return Results.Ok(new { insertedId });
});

app.MapPut("/api/data/{table}", async (
    string table,
    [FromBody] WriteRequest request,
    [FromServices] MySqlCrudService service,
    CancellationToken cancellationToken) =>
{
    var data = JsonValueConverter.ToDictionary(request.Data);
    var where = JsonValueConverter.ToDictionary(request.Where);

    if (data.Count == 0)
    {
        return Results.BadRequest(new { message = "Request body must include a non-empty data object." });
    }

    if (where.Count == 0)
    {
        return Results.BadRequest(new { message = "Update requires a non-empty where object." });
    }

    var affectedRows = await service.UpdateAsync(table, data, where, cancellationToken);
    return Results.Ok(new { affectedRows });
});

app.MapDelete("/api/data/{table}", async (
    string table,
    [FromBody] WriteRequest request,
    [FromServices] MySqlCrudService service,
    CancellationToken cancellationToken) =>
{
    var where = JsonValueConverter.ToDictionary(request.Where);
    if (where.Count == 0)
    {
        return Results.BadRequest(new { message = "Delete requires a non-empty where object." });
    }

    var affectedRows = await service.DeleteAsync(table, where, cancellationToken);
    return Results.Ok(new { affectedRows });
});

app.Run();

sealed record WriteRequest(
    Dictionary<string, JsonElement>? Data,
    Dictionary<string, JsonElement>? Where);

sealed record QueryOptions(int? Limit, int? Offset, string? OrderBy, bool Descending)
{
    public static QueryOptions FromQuery(IQueryCollection query)
    {
        int? limit = TryReadInt(query, "_limit");
        int? offset = TryReadInt(query, "_offset");
        var orderBy = query.TryGetValue("_orderBy", out var orderValues) ? orderValues.ToString() : null;
        var descending = query.TryGetValue("_desc", out var descValues)
            && bool.TryParse(descValues.ToString(), out var desc)
            && desc;

        return new QueryOptions(limit, offset, orderBy, descending);
    }

    private static int? TryReadInt(IQueryCollection query, string key)
    {
        return query.TryGetValue(key, out var values) && int.TryParse(values.ToString(), out var value)
            ? value
            : null;
    }
}

static class JsonValueConverter
{
    public static Dictionary<string, object?> ToDictionary(Dictionary<string, JsonElement>? source)
    {
        if (source is null)
        {
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        }

        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in source)
        {
            result[pair.Key] = ToValue(pair.Value);
        }

        return result;
    }

    private static object? ToValue(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Number when element.TryGetInt64(out var longValue) => longValue,
            JsonValueKind.Number when element.TryGetDecimal(out var decimalValue) => decimalValue,
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Array => element.GetRawText(),
            JsonValueKind.Object => element.GetRawText(),
            _ => element.GetRawText()
        };
    }
}

sealed class MySqlCrudService
{
    private static readonly Regex IdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly string _connectionString;
    private readonly ILogger<MySqlCrudService> _logger;

    private sealed record ColumnSchema(
        string Name,
        string DataType,
        string ColumnType,
        long? CharacterMaximumLength,
        bool IsNullable,
        bool IsPrimaryKey);

    public MySqlCrudService(string connectionString, ILogger<MySqlCrudService>? logger = null)
    {
        _connectionString = connectionString;
        _logger = logger ?? NullLogger<MySqlCrudService>.Instance;
    }

    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            return connection.State == ConnectionState.Open;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<Dictionary<string, object?>>> QueryAsync(
        string table,
        IReadOnlyDictionary<string, string> filters,
        QueryOptions options,
        CancellationToken cancellationToken)
    {
        var safeTable = EnsureIdentifier(table, nameof(table));
        var sql = new StringBuilder($"SELECT * FROM `{safeTable}`");
        var filterValues = filters.ToDictionary(pair => pair.Key, pair => (object?)pair.Value, StringComparer.OrdinalIgnoreCase);

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();

        AppendWhereClause(sql, command, filterValues, "w");

        if (!string.IsNullOrWhiteSpace(options.OrderBy))
        {
            var orderBy = EnsureIdentifier(options.OrderBy, "orderBy");
            sql.Append($" ORDER BY `{orderBy}` {(options.Descending ? "DESC" : "ASC")}");
        }

        if (options.Limit is int limit)
        {
            sql.Append(" LIMIT @__limit");
            command.Parameters.AddWithValue("@__limit", limit);
        }

        if (options.Offset is int offset)
        {
            if (options.Limit is null)
            {
                sql.Append(" LIMIT 18446744073709551615");
            }

            sql.Append(" OFFSET @__offset");
            command.Parameters.AddWithValue("@__offset", offset);
        }

        command.CommandText = sql.ToString();
        LogDbOperation("QUERY", "start", safeTable, new
        {
            Filters = filterValues,
            Options = options
        });
        LogDbOperation("QUERY", "execute", safeTable, new
        {
            Sql = command.CommandText,
            Parameters = GetParameterSnapshot(command)
        });

        var rows = new List<Dictionary<string, object?>>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = await reader.IsDBNullAsync(i, cancellationToken)
                    ? null
                    : reader.GetValue(i);
            }

            rows.Add(row);
        }

        LogDbOperation("QUERY", "completed", safeTable, new { RowCount = rows.Count });
        return rows;
    }

    public async Task<long> InsertAsync(
        string table,
        IReadOnlyDictionary<string, object?> data,
        CancellationToken cancellationToken)
    {
        var safeTable = EnsureIdentifier(table, nameof(table));
        LogDbOperation("UPSERT", "start", safeTable, new { Data = data });
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await EnsureTableSchemaAsync(connection, safeTable, data, cancellationToken);
        var existingColumns = await GetExistingColumnsAsync(connection, safeTable, cancellationToken);

        var columns = data.Keys.Select(key => $"`{EnsureIdentifier(key, "column")}`").ToArray();
        var parameters = data.Keys.Select((_, index) => $"@v{index}").ToArray();
        var primaryKeyColumns = existingColumns.Values
            .Where(column => column.IsPrimaryKey)
            .Select(column => column.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var upsertClauses = data.Keys
            .Where(key => !primaryKeyColumns.Contains(key))
            .Select(key =>
            {
                var safeColumn = EnsureIdentifier(key, "column");
                return $"`{safeColumn}` = VALUES(`{safeColumn}`)";
            })
            .ToArray();

        if (upsertClauses.Length == 0)
        {
            var safeColumn = EnsureIdentifier(data.Keys.First(), "column");
            upsertClauses = [$"`{safeColumn}` = `{safeColumn}`"];
        }

        var sql = $"""
            INSERT INTO `{safeTable}` ({string.Join(", ", columns)})
            VALUES ({string.Join(", ", parameters)})
            ON DUPLICATE KEY UPDATE {string.Join(", ", upsertClauses)};
            """;

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        var index = 0;
        foreach (var pair in data)
        {
            command.Parameters.AddWithValue($"@v{index}", pair.Value ?? DBNull.Value);
            index++;
        }

        LogDbOperation("UPSERT", "execute", safeTable, new
        {
            Sql = command.CommandText,
            Parameters = GetParameterSnapshot(command)
        });
        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        LogDbOperation("UPSERT", "completed", safeTable, new
        {
            LastInsertedId = command.LastInsertedId,
            AffectedRows = affectedRows
        });
        return command.LastInsertedId;
    }

    public async Task<int> UpdateAsync(
        string table,
        IReadOnlyDictionary<string, object?> data,
        IReadOnlyDictionary<string, object?> where,
        CancellationToken cancellationToken)
    {
        var safeTable = EnsureIdentifier(table, nameof(table));
        var sql = new StringBuilder($"UPDATE `{safeTable}` SET ");
        LogDbOperation("UPDATE", "start", safeTable, new
        {
            Data = data,
            Where = where
        });

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await EnsureTableSchemaAsync(connection, safeTable, data, cancellationToken);
        await using var command = connection.CreateCommand();

        var setClauses = new List<string>();
        var index = 0;
        foreach (var pair in data)
        {
            var safeColumn = EnsureIdentifier(pair.Key, "column");
            var parameterName = $"@s{index}";
            setClauses.Add($"`{safeColumn}` = {parameterName}");
            command.Parameters.AddWithValue(parameterName, pair.Value ?? DBNull.Value);
            index++;
        }

        sql.Append(string.Join(", ", setClauses));
        AppendWhereClause(sql, command, where, "w");
        command.CommandText = sql.ToString();
        LogDbOperation("UPDATE", "execute", safeTable, new
        {
            Sql = command.CommandText,
            Parameters = GetParameterSnapshot(command)
        });
        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        LogDbOperation("UPDATE", "completed", safeTable, new { AffectedRows = affectedRows });
        return affectedRows;
    }

    public async Task<int> DeleteAsync(
        string table,
        IReadOnlyDictionary<string, object?> where,
        CancellationToken cancellationToken)
    {
        var safeTable = EnsureIdentifier(table, nameof(table));
        var sql = new StringBuilder($"DELETE FROM `{safeTable}`");
        LogDbOperation("DELETE", "start", safeTable, new { Where = where });

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();

        AppendWhereClause(sql, command, where, "w");
        command.CommandText = sql.ToString();
        LogDbOperation("DELETE", "execute", safeTable, new
        {
            Sql = command.CommandText,
            Parameters = GetParameterSnapshot(command)
        });
        var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        LogDbOperation("DELETE", "completed", safeTable, new { AffectedRows = affectedRows });
        return affectedRows;
    }

    private static void AppendWhereClause(
        StringBuilder sql,
        MySqlCommand command,
        IReadOnlyDictionary<string, object?> values,
        string prefix)
    {
        if (values.Count == 0)
        {
            return;
        }

        var clauses = new List<string>();
        var index = 0;
        foreach (var pair in values)
        {
            var safeColumn = EnsureIdentifier(pair.Key, "column");
            var parameterName = $"@{prefix}{index}";
            if (pair.Value is null)
            {
                clauses.Add($"`{safeColumn}` IS NULL");
            }
            else
            {
                clauses.Add($"`{safeColumn}` = {parameterName}");
                command.Parameters.AddWithValue(parameterName, pair.Value);
            }

            index++;
        }

        sql.Append(" WHERE ");
        sql.Append(string.Join(" AND ", clauses));
    }

    private async Task EnsureTableSchemaAsync(
        MySqlConnection connection,
        string table,
        IReadOnlyDictionary<string, object?> data,
        CancellationToken cancellationToken)
    {
        var existingColumns = await GetExistingColumnsAsync(connection, table, cancellationToken);
        if (existingColumns.Count == 0)
        {
            LogSchemaOperation("CREATE_TABLE", "start", table, new { Columns = data.Keys.ToArray() });
            await CreateTableAsync(connection, table, data, cancellationToken);
            LogSchemaOperation("CREATE_TABLE", "completed", table, new { Columns = data.Keys.ToArray() });
            return;
        }

        var missingColumns = data
            .Where(pair => !existingColumns.ContainsKey(pair.Key))
            .ToArray();

        if (missingColumns.Length > 0)
        {
            LogSchemaOperation("ADD_COLUMNS", "start", table, new { Columns = missingColumns.Select(pair => pair.Key).ToArray() });
            await AddMissingColumnsAsync(connection, table, missingColumns, cancellationToken);
            LogSchemaOperation("ADD_COLUMNS", "completed", table, new { Columns = missingColumns.Select(pair => pair.Key).ToArray() });
        }

        var modifiedColumns = data
            .Select(pair => BuildColumnModificationClause(existingColumns, pair.Key, pair.Value))
            .Where(clause => !string.IsNullOrWhiteSpace(clause))
            .ToArray();

        if (modifiedColumns.Length == 0)
        {
            return;
        }

        LogSchemaOperation("MODIFY_COLUMNS", "start", table, new { Clauses = modifiedColumns });
        await ModifyColumnsAsync(connection, table, modifiedColumns!, cancellationToken);
        LogSchemaOperation("MODIFY_COLUMNS", "completed", table, new { Clauses = modifiedColumns });
    }

    private static async Task<Dictionary<string, ColumnSchema>> GetExistingColumnsAsync(
        MySqlConnection connection,
        string table,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COLUMN_NAME, DATA_TYPE, COLUMN_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE, COLUMN_KEY
            FROM information_schema.columns
            WHERE table_schema = DATABASE()
              AND table_name = @table;
            """;
        command.Parameters.AddWithValue("@table", table);

        var columns = new Dictionary<string, ColumnSchema>(StringComparer.OrdinalIgnoreCase);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var name = reader.GetString(0);
            var dataType = reader.GetString(1);
            var columnType = reader.GetString(2);
            var maxLength = await reader.IsDBNullAsync(3, cancellationToken) ? (long?)null : reader.GetInt64(3);
            var isNullable = string.Equals(reader.GetString(4), "YES", StringComparison.OrdinalIgnoreCase);
            var isPrimaryKey = string.Equals(reader.GetString(5), "PRI", StringComparison.OrdinalIgnoreCase);

            columns[name] = new ColumnSchema(name, dataType, columnType, maxLength, isNullable, isPrimaryKey);
        }

        return columns;
    }

    private static async Task CreateTableAsync(
        MySqlConnection connection,
        string table,
        IReadOnlyDictionary<string, object?> data,
        CancellationToken cancellationToken)
    {
        var primaryKey = ChoosePrimaryKeyColumn(data.Keys);
        var columnDefinitions = data
            .Select(pair => BuildColumnDefinition(pair.Key, pair.Value, pair.Key.Equals(primaryKey, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (!string.IsNullOrWhiteSpace(primaryKey))
        {
            columnDefinitions.Add($"PRIMARY KEY (`{EnsureIdentifier(primaryKey, "column")}`)");
        }

        var sql = $"CREATE TABLE IF NOT EXISTS `{table}` ({string.Join(", ", columnDefinitions)}) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task AddMissingColumnsAsync(
        MySqlConnection connection,
        string table,
        IReadOnlyCollection<KeyValuePair<string, object?>> missingColumns,
        CancellationToken cancellationToken)
    {
        var clauses = missingColumns
            .Select(pair => $"ADD COLUMN {BuildColumnDefinition(pair.Key, pair.Value, isPrimaryKey: false)}")
            .ToArray();

        var sql = $"ALTER TABLE `{table}` {string.Join(", ", clauses)};";

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task ModifyColumnsAsync(
        MySqlConnection connection,
        string table,
        IReadOnlyCollection<string> clauses,
        CancellationToken cancellationToken)
    {
        var sql = $"ALTER TABLE `{table}` {string.Join(", ", clauses)};";

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string BuildColumnDefinition(string column, object? value, bool isPrimaryKey)
    {
        var safeColumn = EnsureIdentifier(column, "column");
        var sqlType = InferColumnType(column, value, isPrimaryKey);
        var nullability = isPrimaryKey ? "NOT NULL" : "NULL";
        return $"`{safeColumn}` {sqlType} {nullability}";
    }

    private static string? BuildColumnModificationClause(
        IReadOnlyDictionary<string, ColumnSchema> existingColumns,
        string column,
        object? value)
    {
        if (!existingColumns.TryGetValue(column, out var existingColumn))
        {
            return null;
        }

        if (value is not string text)
        {
            return null;
        }

        var desiredType = InferRequiredStringStorageType(column, text, existingColumn.IsPrimaryKey);
        if (!NeedsStringColumnExpansion(existingColumn, desiredType))
        {
            return null;
        }

        var safeColumn = EnsureIdentifier(column, "column");
        var nullability = existingColumn.IsNullable ? "NULL" : "NOT NULL";
        return $"MODIFY COLUMN `{safeColumn}` {desiredType} {nullability}";
    }

    private static string? ChoosePrimaryKeyColumn(IEnumerable<string> columns)
    {
        var columnSet = new HashSet<string>(columns, StringComparer.OrdinalIgnoreCase);
        if (columnSet.Contains("id"))
        {
            return "id";
        }

        if (columnSet.Contains("issue_id"))
        {
            return "issue_id";
        }

        return columnSet.FirstOrDefault(column => column.EndsWith("_id", StringComparison.OrdinalIgnoreCase));
    }

    private static string InferColumnType(string column, object? value, bool isPrimaryKey)
    {
        if (value is null)
        {
            return isPrimaryKey ? "VARCHAR(128)" : "TEXT";
        }

        return value switch
        {
            bool => "TINYINT(1)",
            byte or sbyte or short or ushort or int or uint or long or ulong => isPrimaryKey ? "VARCHAR(128)" : "BIGINT",
            decimal or double or float => "DECIMAL(30,10)",
            DateTime or DateTimeOffset => "DATETIME(6)",
            string text => InferStringColumnType(column, text, isPrimaryKey),
            _ => "LONGTEXT"
        };
    }

    private static string InferStringColumnType(string column, string text, bool isPrimaryKey)
    {
        if (isPrimaryKey)
        {
            return "VARCHAR(128)";
        }

        if (LooksLikeDateTimeColumn(column) && DateTime.TryParse(text, out _))
        {
            return "DATETIME(6)";
        }

        if (text.Length <= 255)
        {
            return "VARCHAR(255)";
        }

        if (text.Length <= 16383)
        {
            return "TEXT";
        }

        return "LONGTEXT";
    }

    private static string InferRequiredStringStorageType(string column, string text, bool isPrimaryKey)
    {
        if (!isPrimaryKey)
        {
            return InferStringColumnType(column, text, isPrimaryKey: false);
        }

        return text.Length <= 128 ? "VARCHAR(128)" : "VARCHAR(255)";
    }

    private static bool NeedsStringColumnExpansion(ColumnSchema existingColumn, string desiredType)
    {
        var existingRank = GetStringTypeRank(existingColumn.DataType);
        var desiredRank = GetStringTypeRank(desiredType);
        if (existingRank == 0 || desiredRank == 0)
        {
            return false;
        }

        if (desiredRank > existingRank)
        {
            return true;
        }

        if (desiredRank < existingRank)
        {
            return false;
        }

        if (desiredRank != 1)
        {
            return false;
        }

        return TryGetVarcharLength(desiredType) is int desiredLength
            && existingColumn.CharacterMaximumLength is long currentLength
            && desiredLength > currentLength;
    }

    private static int GetStringTypeRank(string sqlType)
    {
        var normalized = sqlType.Trim().ToLowerInvariant();
        if (normalized.StartsWith("varchar", StringComparison.Ordinal))
        {
            return 1;
        }

        return normalized switch
        {
            "char" => 1,
            "tinytext" => 2,
            "text" => 3,
            "mediumtext" => 4,
            "longtext" => 5,
            _ => 0
        };
    }

    private static int? TryGetVarcharLength(string sqlType)
    {
        var match = Regex.Match(sqlType, @"varchar\((\d+)\)", RegexOptions.IgnoreCase);
        return match.Success && int.TryParse(match.Groups[1].Value, out var length)
            ? length
            : null;
    }

    private static bool LooksLikeDateTimeColumn(string column)
    {
        return column.Contains("time", StringComparison.OrdinalIgnoreCase)
            || column.Contains("date", StringComparison.OrdinalIgnoreCase)
            || column.EndsWith("_at", StringComparison.OrdinalIgnoreCase);
    }

    private static string EnsureIdentifier(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value) || !IdentifierPattern.IsMatch(value))
        {
            throw new ArgumentException($"Invalid {parameterName}: {value}", parameterName);
        }

        return value;
    }

    private void LogDbOperation(string operation, string stage, string table, object detail)
    {
        _logger.LogInformation(
            "{Entry}",
            HttpLogFormatter.ToJson(new
            {
                Type = "DB_OPERATION",
                Operation = operation,
                Stage = stage,
                Table = table,
                Detail = detail
            }));
    }

    private void LogSchemaOperation(string operation, string stage, string table, object detail)
    {
        _logger.LogInformation(
            "{Entry}",
            HttpLogFormatter.ToJson(new
            {
                Type = "DB_SCHEMA",
                Operation = operation,
                Stage = stage,
                Table = table,
                Detail = detail
            }));
    }

    private static Dictionary<string, object?> GetParameterSnapshot(MySqlCommand command)
    {
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (MySqlParameter parameter in command.Parameters)
        {
            result[parameter.ParameterName] = parameter.Value is DBNull ? null : parameter.Value;
        }

        return result;
    }
}

static class HttpLogFormatter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false
    };

    public static async Task<string> ReadRequestBodyAsync(HttpRequest request, int maxLength)
    {
        if (request.ContentLength is null or 0)
        {
            return string.Empty;
        }

        request.EnableBuffering();
        request.Body.Position = 0;

        using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return Truncate(body, maxLength);
    }

    public static async Task<string> ReadResponseBodyAsync(Stream responseBody, int maxLength)
    {
        responseBody.Position = 0;
        using var reader = new StreamReader(responseBody, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        responseBody.Position = 0;
        return Truncate(body, maxLength);
    }

    public static string ToJson(object value)
    {
        return JsonSerializer.Serialize(value, JsonOptions);
    }

    private static string Truncate(string value, int maxLength)
    {
        var singleLine = value.Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);

        if (singleLine.Length <= maxLength)
        {
            return singleLine;
        }

        return $"{singleLine[..maxLength]}...(truncated)";
    }
}

sealed class SimpleFileLoggerProvider : ILoggerProvider
{
    private readonly string _directory;
    private readonly object _syncRoot = new();

    public SimpleFileLoggerProvider(string directory)
    {
        _directory = directory;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new SimpleFileLogger(categoryName, WriteLogLine);
    }

    public void Dispose()
    {
    }

    private void WriteLogLine(string categoryName, LogLevel logLevel, string message, Exception? exception)
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, $"dbOperatServer-{DateTime.Now:yyyyMMdd}.log");
        var line = new StringBuilder()
            .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
            .Append(" [")
            .Append(logLevel)
            .Append("] ")
            .Append(categoryName)
            .Append(" ")
            .Append(message);

        if (exception is not null)
        {
            line.Append(" | Exception=").Append(exception);
        }

        lock (_syncRoot)
        {
            File.AppendAllText(path, line.AppendLine().ToString(), Encoding.UTF8);
        }
    }
}

sealed class SimpleFileLogger : ILogger
{
    private readonly string _categoryName;
    private readonly Action<string, LogLevel, string, Exception?> _writeLogLine;

    public SimpleFileLogger(string categoryName, Action<string, LogLevel, string, Exception?> writeLogLine)
    {
        _categoryName = categoryName;
        _writeLogLine = writeLogLine;
    }

    public IDisposable BeginScope<TState>(TState state) where TState : notnull
    {
        return NullScope.Instance;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel != LogLevel.None;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        _writeLogLine(_categoryName, logLevel, formatter(state, exception), exception);
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();

        public void Dispose()
        {
        }
    }
}
