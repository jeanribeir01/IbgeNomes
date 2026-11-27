using IbgeNomes.Models;

namespace IbgeNomes.Services;

/// <summary>Contrato do cliente da API de Nomes (Censo 2022) do IBGE.</summary>
public interface INomesService
{
    /// <param name="idLocalidade">Id do estado (2 dígitos) ou do município (7 dígitos).</param>
    Task<NomesLocalidade> ObterNomesPorLocalidadeAsync(long idLocalidade, CancellationToken ct = default);
}
