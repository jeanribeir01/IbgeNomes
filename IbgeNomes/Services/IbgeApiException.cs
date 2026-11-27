namespace IbgeNomes.Services;

/// <summary>Erro com mensagem amigável lançado pela camada de serviços quando a API do IBGE falha.</summary>
public class IbgeApiException : Exception
{
    public IbgeApiException(string message, Exception? inner = null) : base(message, inner) { }
}
