using System.Net.Http.Json;
using System.Text.Json;

namespace IbgeNomes.Services;

/// <summary>Helper compartilhado pelos serviços: faz o GET, desserializa o JSON e traduz os erros.</summary>
internal static class IbgeHttp
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static async Task<T> GetAsync<T>(HttpClient http, string url, CancellationToken ct)
    {
        try
        {
            var resultado = await http.GetFromJsonAsync<T>(url, JsonOptions, ct);
            return resultado ?? throw new IbgeApiException("A API do IBGE retornou uma resposta vazia.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw; // o usuário trocou a seleção antes da resposta chegar: não é erro
        }
        catch (TaskCanceledException ex)
        {
            throw new IbgeApiException("Tempo esgotado ao consultar a API do IBGE.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new IbgeApiException("Não foi possível conectar à API do IBGE. Verifique sua internet.", ex);
        }
        catch (JsonException ex)
        {
            throw new IbgeApiException("A API do IBGE retornou um formato inesperado.", ex);
        }
    }
}
