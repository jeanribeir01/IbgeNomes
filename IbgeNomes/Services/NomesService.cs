using IbgeNomes.Models;

namespace IbgeNomes.Services;

/// <summary>
/// Cliente da API de Nomes do IBGE (v3, Censo 2022).
/// Endpoint: https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id_localidade}
/// </summary>
public class NomesService : INomesService
{
    private readonly HttpClient _http;

    public NomesService(HttpClient http) => _http = http;

    public async Task<NomesLocalidade> ObterNomesPorLocalidadeAsync(long idLocalidade, CancellationToken ct = default)
    {
        var resultado = await IbgeHttp.GetAsync<NomesLocalidade>(
            _http, $"api/v3/nomes/2022/localidade/{idLocalidade}", ct);

        // Garante ordem decrescente de frequência, independente da ordem devolvida pela API.
        resultado.Mulheres = resultado.Mulheres.OrderByDescending(n => n.Frequencia).ToList();
        resultado.Homens = resultado.Homens.OrderByDescending(n => n.Frequencia).ToList();
        resultado.Sobrenomes = resultado.Sobrenomes.OrderByDescending(n => n.Frequencia).ToList();
        return resultado;
    }
}
