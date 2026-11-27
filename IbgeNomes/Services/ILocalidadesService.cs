using IbgeNomes.Models;

namespace IbgeNomes.Services;

/// <summary>Contrato do cliente da API de Localidades do IBGE.</summary>
public interface ILocalidadesService
{
    Task<IReadOnlyList<Estado>> ObterEstadosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Municipio>> ObterMunicipiosAsync(int idEstado, CancellationToken ct = default);
}
