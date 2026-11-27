using System.Text.Json.Serialization;

namespace IbgeNomes.Models;

/// <summary>
/// Mapeia um item de https://servicodados.ibge.gov.br/api/v1/localidades/estados
/// Ex.: {"id":33,"sigla":"RJ","nome":"Rio de Janeiro","regiao":{...}}
/// </summary>
public class Estado
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("sigla")]
    public string Sigla { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("regiao")]
    public Regiao? Regiao { get; set; }

    /// <summary>Texto exibido no Picker.</summary>
    [JsonIgnore]
    public string Descricao => $"{Sigla} - {Nome}";
}
