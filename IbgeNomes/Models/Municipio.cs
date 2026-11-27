using System.Text.Json.Serialization;

namespace IbgeNomes.Models;

/// <summary>
/// Mapeia um item de https://servicodados.ibge.gov.br/api/v1/localidades/estados/{UF}/municipios
/// Só os campos usados pelo app são mapeados (id e nome).
/// </summary>
public class Municipio
{
    /// <summary>Id do item especial do Picker que significa "usar o estado inteiro".</summary>
    public const int IdTodoEstado = 0;

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonIgnore]
    public bool RepresentaTodoEstado => Id == IdTodoEstado;
}
