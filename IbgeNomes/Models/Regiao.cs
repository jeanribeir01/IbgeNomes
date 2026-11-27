using System.Text.Json.Serialization;

namespace IbgeNomes.Models;

/// <summary>Região geográfica (Norte, Nordeste...). Vem dentro do JSON de Estado.</summary>
public class Regiao
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("sigla")]
    public string Sigla { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;
}
