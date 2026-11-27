using System.Globalization;
using IbgeNomes.Models;

namespace IbgeNomes.ViewModels;

/// <summary>
/// Linha exibida na lista: o NomeFrequencia da API já formatado para a tela
/// (posição no ranking, nome com inicial maiúscula, número com separador de milhar e
/// proporção em relação ao 1º colocado, usada na barra).
/// </summary>
public class NomeRanking
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    public int Posicao { get; init; }
    public string Nome { get; init; } = string.Empty;
    public long Frequencia { get; init; }
    public double Proporcao { get; init; }

    public string PosicaoTexto => $"{Posicao}º";
    public string FrequenciaTexto => $"{Frequencia.ToString("N0", PtBr)} pessoas";

    public static string FormatarNome(string nome)
        => PtBr.TextInfo.ToTitleCase(nome.Trim().ToLower(PtBr));

    public static List<NomeRanking> CriarLista(IReadOnlyList<NomeFrequencia> nomes)
    {
        if (nomes.Count == 0)
            return new List<NomeRanking>();

        double maior = Math.Max(1, nomes.Max(n => n.Frequencia));
        return nomes
            .Select((n, i) => new NomeRanking
            {
                Posicao = i + 1,
                Nome = FormatarNome(n.Nome),
                Frequencia = n.Frequencia,
                Proporcao = n.Frequencia / maior
            })
            .ToList();
    }
}
