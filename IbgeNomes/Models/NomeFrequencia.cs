using System.Text.Json.Serialization;

namespace IbgeNomes.Models;

/// <summary>Um nome (ou sobrenome) e quantas pessoas o possuem. Ex.: {"nome":"maria","frequencia":741049}</summary>
public class NomeFrequencia
{
    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("frequencia")]
    public long Frequencia { get; set; }
}
