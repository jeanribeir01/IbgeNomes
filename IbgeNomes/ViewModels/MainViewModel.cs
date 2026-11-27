using System.Windows.Input;
using IbgeNomes.Models;
using IbgeNomes.Services;

namespace IbgeNomes.ViewModels;

public enum CategoriaNome { Mulheres, Homens, Sobrenomes }

/// <summary>
/// Estado da tela principal. Fica entre a View (XAML) e a camada de serviços:
/// a View só faz binding nestas propriedades; quem chama as APIs são os Services.
///
/// Fluxo encadeado:
///   1. Ao abrir: API de Localidades → lista de estados no 1º Picker.
///   2. Ao escolher um estado: API de Nomes com o id do estado + API de Localidades
///      com os municípios desse estado no 2º Picker.
///   3. Ao escolher um município: API de Nomes com o id do município.
/// </summary>
public class MainViewModel : BaseViewModel
{
    private readonly ILocalidadesService _localidades;
    private readonly INomesService _nomes;

    private CancellationTokenSource? _ctsNomes;
    private CancellationTokenSource? _ctsMunicipios;
    private NomesLocalidade? _ultimoResultado;
    private bool _inicializado;

    public MainViewModel(ILocalidadesService localidades, INomesService nomes)
    {
        _localidades = localidades;
        _nomes = nomes;

        SelecionarCategoriaCommand = new Command<string>(c =>
        {
            if (Enum.TryParse(c, out CategoriaNome categoria))
                Categoria = categoria;
        });
        TentarNovamenteCommand = new Command(async () => await TentarNovamenteAsync());
    }

    // ---------- Seletores ----------

    private IList<Estado> _estados = new List<Estado>();
    public IList<Estado> Estados
    {
        get => _estados;
        private set => SetProperty(ref _estados, value);
    }

    private IList<Municipio> _municipios = new List<Municipio>();
    public IList<Municipio> Municipios
    {
        get => _municipios;
        private set => SetProperty(ref _municipios, value);
    }

    private Estado? _estadoSelecionado;
    public Estado? EstadoSelecionado
    {
        get => _estadoSelecionado;
        set
        {
            if (value is null || !SetProperty(ref _estadoSelecionado, value))
                return;
            OnPropertyChanged(nameof(PodeEscolherMunicipio));
            _ = AoSelecionarEstadoAsync(value);
        }
    }

    private Municipio? _municipioSelecionado;
    public Municipio? MunicipioSelecionado
    {
        get => _municipioSelecionado;
        set
        {
            // O Picker manda null quando a lista é trocada; isso não é uma escolha do usuário.
            if (value is null || !SetProperty(ref _municipioSelecionado, value) || EstadoSelecionado is null)
                return;

            if (value.RepresentaTodoEstado)
                _ = CarregarNomesAsync(EstadoSelecionado.Id, $"{EstadoSelecionado.Nome} ({EstadoSelecionado.Sigla})");
            else
                _ = CarregarNomesAsync(value.Id, $"{value.Nome} - {EstadoSelecionado.Sigla}");
        }
    }

    private bool _carregandoMunicipios;
    public bool CarregandoMunicipios
    {
        get => _carregandoMunicipios;
        private set
        {
            if (SetProperty(ref _carregandoMunicipios, value))
                OnPropertyChanged(nameof(PodeEscolherMunicipio));
        }
    }

    public bool PodeEscolherMunicipio => EstadoSelecionado is not null && !CarregandoMunicipios;

    // ---------- Resultado ----------

    private CategoriaNome _categoria = CategoriaNome.Mulheres;
    public CategoriaNome Categoria
    {
        get => _categoria;
        set
        {
            if (!SetProperty(ref _categoria, value))
                return;
            OnPropertyChanged(nameof(MulheresAtivo));
            OnPropertyChanged(nameof(HomensAtivo));
            OnPropertyChanged(nameof(SobrenomesAtivo));
            AtualizarListaExibida();
        }
    }

    public bool MulheresAtivo => Categoria == CategoriaNome.Mulheres;
    public bool HomensAtivo => Categoria == CategoriaNome.Homens;
    public bool SobrenomesAtivo => Categoria == CategoriaNome.Sobrenomes;

    private IList<NomeRanking> _nomesExibidos = new List<NomeRanking>();
    public IList<NomeRanking> NomesExibidos
    {
        get => _nomesExibidos;
        private set => SetProperty(ref _nomesExibidos, value);
    }

    private string _localidadeAtual = string.Empty;
    public string LocalidadeAtual
    {
        get => _localidadeAtual;
        private set => SetProperty(ref _localidadeAtual, value);
    }

    private string _topMulher = "-";
    public string TopMulher { get => _topMulher; private set => SetProperty(ref _topMulher, value); }

    private string _topHomem = "-";
    public string TopHomem { get => _topHomem; private set => SetProperty(ref _topHomem, value); }

    private string _topSobrenome = "-";
    public string TopSobrenome { get => _topSobrenome; private set => SetProperty(ref _topSobrenome, value); }

    private bool _temResultado;
    public bool TemResultado { get => _temResultado; private set => SetProperty(ref _temResultado, value); }

    // ---------- Estado da tela ----------

    private bool _carregando;
    public bool Carregando { get => _carregando; private set => SetProperty(ref _carregando, value); }

    private string? _mensagemErro;
    public string? MensagemErro
    {
        get => _mensagemErro;
        private set
        {
            if (SetProperty(ref _mensagemErro, value))
                OnPropertyChanged(nameof(TemErro));
        }
    }
    public bool TemErro => !string.IsNullOrEmpty(MensagemErro);

    private string _mensagemVazia = "Selecione um estado para ver os nomes mais comuns.";
    public string MensagemVazia { get => _mensagemVazia; private set => SetProperty(ref _mensagemVazia, value); }

    public ICommand SelecionarCategoriaCommand { get; }
    public ICommand TentarNovamenteCommand { get; }

    // ---------- Fluxo ----------

    /// <summary>Chamado pela View quando a tela aparece. Busca os estados uma única vez.</summary>
    public async Task InicializarAsync()
    {
        if (_inicializado)
            return;
        await CarregarEstadosAsync();
    }

    private async Task CarregarEstadosAsync()
    {
        Carregando = true;
        MensagemErro = null;
        try
        {
            Estados = (await _localidades.ObterEstadosAsync()).ToList();
            _inicializado = true;
        }
        catch (IbgeApiException ex)
        {
            MensagemErro = ex.Message;
        }
        finally
        {
            Carregando = false;
        }
    }

    private async Task AoSelecionarEstadoAsync(Estado estado)
    {
        // Enquanto os municípios chegam, o 2º Picker já mostra a opção "Todo o estado".
        var todoEstado = new Municipio { Id = Municipio.IdTodoEstado, Nome = $"Todo o estado ({estado.Sigla})" };
        Municipios = new List<Municipio> { todoEstado };
        _municipioSelecionado = todoEstado;
        OnPropertyChanged(nameof(MunicipioSelecionado));

        // Consulta encadeada: o id do estado escolhido vai direto para a API de Nomes.
        var tarefaNomes = CarregarNomesAsync(estado.Id, $"{estado.Nome} ({estado.Sigla})");
        var tarefaMunicipios = CarregarMunicipiosAsync(estado, todoEstado);
        await Task.WhenAll(tarefaNomes, tarefaMunicipios);
    }

    private async Task CarregarMunicipiosAsync(Estado estado, Municipio todoEstado)
    {
        _ctsMunicipios?.Cancel();
        var cts = _ctsMunicipios = new CancellationTokenSource();

        CarregandoMunicipios = true;
        try
        {
            var lista = await _localidades.ObterMunicipiosAsync(estado.Id, cts.Token);
            if (cts.IsCancellationRequested)
                return;

            var municipios = new List<Municipio>(lista.Count + 1) { todoEstado };
            municipios.AddRange(lista);
            Municipios = municipios;

            // Trocar o ItemsSource limpa a seleção do Picker: volta para "Todo o estado"
            // só se o usuário ainda não tiver escolhido outra coisa.
            _municipioSelecionado ??= todoEstado;
            OnPropertyChanged(nameof(MunicipioSelecionado));
        }
        catch (OperationCanceledException) { }
        catch (IbgeApiException ex)
        {
            MensagemErro = $"Municípios: {ex.Message}";
        }
        finally
        {
            if (!cts.IsCancellationRequested)
                CarregandoMunicipios = false;
        }
    }

    private async Task CarregarNomesAsync(long idLocalidade, string descricao)
    {
        // Se o usuário troca a seleção rápido, a consulta anterior é cancelada.
        _ctsNomes?.Cancel();
        var cts = _ctsNomes = new CancellationTokenSource();

        Carregando = true;
        MensagemErro = null;
        LocalidadeAtual = descricao;
        try
        {
            var resultado = await _nomes.ObterNomesPorLocalidadeAsync(idLocalidade, cts.Token);
            if (cts.IsCancellationRequested)
                return;

            _ultimoResultado = resultado;
            TopMulher = PrimeiroNome(resultado.Mulheres);
            TopHomem = PrimeiroNome(resultado.Homens);
            TopSobrenome = PrimeiroNome(resultado.Sobrenomes);
            AtualizarListaExibida();
        }
        catch (OperationCanceledException) { }
        catch (IbgeApiException ex)
        {
            _ultimoResultado = null;
            AtualizarListaExibida();
            MensagemErro = ex.Message;
        }
        finally
        {
            if (!cts.IsCancellationRequested)
                Carregando = false;
        }
    }

    private void AtualizarListaExibida()
    {
        if (_ultimoResultado is null)
        {
            NomesExibidos = new List<NomeRanking>();
            TemResultado = false;
            return;
        }

        var origem = Categoria switch
        {
            CategoriaNome.Homens => _ultimoResultado.Homens,
            CategoriaNome.Sobrenomes => _ultimoResultado.Sobrenomes,
            _ => _ultimoResultado.Mulheres
        };

        NomesExibidos = NomeRanking.CriarLista(origem);
        TemResultado = true;
        MensagemVazia = "O IBGE não tem dados desta categoria para a localidade escolhida.";
    }

    private async Task TentarNovamenteAsync()
    {
        if (!_inicializado)
        {
            await CarregarEstadosAsync();
            return;
        }

        if (EstadoSelecionado is not null)
            await AoSelecionarEstadoAsync(EstadoSelecionado);
    }

    private static string PrimeiroNome(IReadOnlyList<NomeFrequencia> nomes)
        => nomes.Count > 0 ? NomeRanking.FormatarNome(nomes[0].Nome) : "-";
}
