using IbgeNomes.Services;
using IbgeNomes.ViewModels;
using IbgeNomes.Views;
using Microsoft.Extensions.Logging;

namespace IbgeNomes;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Camada de Serviços: um HttpClient compartilhado apontando para a API do IBGE.
		builder.Services.AddSingleton(new HttpClient
		{
			BaseAddress = new Uri("https://servicodados.ibge.gov.br/"),
			Timeout = TimeSpan.FromSeconds(30)
		});
		builder.Services.AddSingleton<ILocalidadesService, LocalidadesService>();
		builder.Services.AddSingleton<INomesService, NomesService>();

		// Camada de Apresentação
		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
