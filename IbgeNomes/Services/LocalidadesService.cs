using IbgeNomes.Models;

namespace IbgeNomes.Services;

/// <summary>
/// Cliente da API de Localidades do IBGE (v1).
/// Docs: https://servicodados.ibge.gov.br/api/docs/localidades
/// </summary>
public class LocalidadesService : ILocalidadesService
{
    private readonly HttpClient _http;

    public LocalidadesService(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<Estado>> ObterEstadosAsync(CancellationToken ct = default)
    {
        // GET /api/v1/localidades/estados (orderBy=nome devolve em ordem alfabética)
        return await IbgeHttp.GetAsync<List<Estado>>(_http, "api/v1/localidades/estados?orderBy=nome", ct);
    }

    public async Task<IReadOnlyList<Municipio>> ObterMunicipiosAsync(int idEstado, CancellationToken ct = default)
    {
        // GET /api/v1/localidades/estados/{UF}/municipios
        // Filtra pela UF para não colocar os 5.570 municípios do país num único Picker.
        return await IbgeHttp.GetAsync<List<Municipio>>(
            _http, $"api/v1/localidades/estados/{idEstado}/municipios?orderBy=nome", ct);
    }
}
