using Banca_Movil_API.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Banca_Movil_API.Application.Database;

public sealed record GetDbHealthQuery : IRequest<DbHealthResponseDto>;

public sealed class DbHealthResponseDto
{
    public string Status { get; set; } = "ok";

    public bool DatabaseConnected { get; set; }

    public string? DatabaseName { get; set; }

    public string? Host { get; set; }

    public int? Port { get; set; }
}

internal sealed class GetDbHealthQueryHandler : IRequestHandler<GetDbHealthQuery, DbHealthResponseDto>
{
    private readonly ActualCoreBoroContext _context;

    public GetDbHealthQueryHandler(ActualCoreBoroContext context)
    {
        _context = context;
    }

    public async Task<DbHealthResponseDto> Handle(GetDbHealthQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var shouldClose = connection.State != System.Data.ConnectionState.Open;

        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1, DATABASE()";

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var connected = await reader.ReadAsync(cancellationToken);
            var databaseName = connected && !reader.IsDBNull(1) ? reader.GetString(1) : null;

            var builder = new MySqlConnectionStringBuilder(connection.ConnectionString);

            return new DbHealthResponseDto
            {
                DatabaseConnected = connected,
                DatabaseName = databaseName ?? builder.Database,
                Host = builder.Server,
                Port = (int)builder.Port
            };
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }
}

