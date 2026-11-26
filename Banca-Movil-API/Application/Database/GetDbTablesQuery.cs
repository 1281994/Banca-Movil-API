using Banca_Movil_API.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Banca_Movil_API.Application.Database;

public sealed record GetDbTablesQuery : IRequest<DbTablesResponseDto>;

public sealed class DbTablesResponseDto
{
    public IReadOnlyList<string> Tables { get; set; } = Array.Empty<string>();
}

internal sealed class GetDbTablesQueryHandler : IRequestHandler<GetDbTablesQuery, DbTablesResponseDto>
{
    private readonly ActualCoreBoroContext _context;

    public GetDbTablesQueryHandler(ActualCoreBoroContext context)
    {
        _context = context;
    }

    public async Task<DbTablesResponseDto> Handle(GetDbTablesQuery request, CancellationToken cancellationToken)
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
            command.CommandText = @"
                        SELECT TABLE_NAME
                        FROM INFORMATION_SCHEMA.TABLES
                        WHERE TABLE_SCHEMA = DATABASE()
                          AND TABLE_TYPE = 'BASE TABLE'
                        ORDER BY TABLE_NAME";

            var tables = new List<string>();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                if (!reader.IsDBNull(0))
                {
                    tables.Add(reader.GetString(0));
                }
            }

            return new DbTablesResponseDto { Tables = tables };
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