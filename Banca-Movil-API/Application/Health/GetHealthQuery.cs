using MediatR;

namespace Banca_Movil_API.Application.Health;

public sealed record GetHealthQuery : IRequest<HealthResponseDto>;

public sealed class HealthResponseDto
{
    public string Status { get; set; } = "ok";
}

internal sealed class GetHealthQueryHandler : IRequestHandler<GetHealthQuery, HealthResponseDto>
{
    public Task<HealthResponseDto> Handle(GetHealthQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new HealthResponseDto());
    }
}

