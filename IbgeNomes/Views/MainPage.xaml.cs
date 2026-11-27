using IbgeNomes.ViewModels;

namespace IbgeNomes.Views;

/// <summary>
/// Camada de apresentação: a página só liga o XAML ao ViewModel.
/// Nenhuma chamada HTTP acontece aqui.
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InicializarAsync(); // 1ª chamada: API de Localidades (estados)
    }
}
