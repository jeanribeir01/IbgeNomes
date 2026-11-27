# Nomes do Brasil — Censo 2022 (IBGE)

Aplicativo **.NET MAUI** que consome **duas APIs públicas do IBGE em cadeia** para mostrar os
nomes femininos, masculinos e sobrenomes mais comuns de cada **estado** ou **município** brasileiro.

## 👥 Integrantes

> ⚠️ Preencha com o nome completo de todos os integrantes antes de entregar.

- NOME COMPLETO DO INTEGRANTE 1
- NOME COMPLETO DO INTEGRANTE 2
- NOME COMPLETO DO INTEGRANTE 3 (se for trio)

🎥 **Vídeo de demonstração:** _cole aqui o link do YouTube / Google Drive_

---

## ✨ Funcionalidades

1. **Seleção de localidade:** ao abrir, o app chama a API de Localidades e preenche o Picker de **estados**.
2. **Consulta encadeada:** ao escolher um estado, o `id` dele é enviado automaticamente para a
   API de Nomes. Ao mesmo tempo, o app busca os **municípios** daquele estado e preenche um segundo Picker.
   Ao escolher um município, o `id` do município vai para a API de Nomes.
3. **Exibição dos dados:** o JSON é separado em três listas — **Mulheres**, **Homens** e **Sobrenomes** —
   com posição no ranking, nome, quantidade de pessoas e uma barra proporcional ao 1º colocado.
   No topo aparecem cards com o nome mais comum de cada categoria.

Também trata: indicador de carregamento, mensagem de erro com botão "Tentar de novo" (sem internet / API fora)
e cancelamento da consulta anterior quando o usuário troca a seleção rapidamente.

## 🌐 APIs utilizadas

| Etapa | Endpoint |
|---|---|
| Estados | `GET https://servicodados.ibge.gov.br/api/v1/localidades/estados?orderBy=nome` |
| Municípios do estado | `GET https://servicodados.ibge.gov.br/api/v1/localidades/estados/{idEstado}/municipios?orderBy=nome` |
| Nomes da localidade | `GET https://servicodados.ibge.gov.br/api/v3/nomes/2022/localidade/{id_localidade}` |

Documentação: <https://servicodados.ibge.gov.br/api/docs>

> Os municípios são buscados **por estado** (variação do endpoint `/localidades/municipios`) para não
> colocar os 5.570 municípios do país num único Picker.

Exemplo de resposta da API de Nomes:

```json
{
  "localidade": 33,
  "mulheres":   [{ "nome": "maria", "frequencia": 741049 }, ...],
  "homens":     [{ "nome": "jose",  "frequencia": 250172 }, ...],
  "sobrenomes": [{ "nome": "silva", "frequencia": 2515895 }, ...]
}
```

## 🏛️ Arquitetura em camadas

```
IbgeNomes/
├── Models/                  ← Camada de Modelos (mapeiam o JSON)
│   ├── Estado.cs
│   ├── Regiao.cs
│   ├── Municipio.cs
│   ├── NomeFrequencia.cs
│   └── NomesLocalidade.cs
├── Services/                ← Camada de Serviços / Integração (HttpClient + JSON)
│   ├── ILocalidadesService.cs / LocalidadesService.cs
│   ├── INomesService.cs      / NomesService.cs
│   ├── IbgeHttp.cs            (GET + desserialização + tratamento de erros)
│   └── IbgeApiException.cs
├── ViewModels/              ← Camada de Apresentação (estado e lógica da tela)
│   ├── BaseViewModel.cs
│   ├── MainViewModel.cs
│   └── NomeRanking.cs
├── Views/                   ← Camada de Apresentação (UI)
│   └── MainPage.xaml(.cs)     (Pickers, abas e CollectionView)
└── MauiProgram.cs           ← Injeção de dependência (liga as camadas)
```

**Fluxo:** `View (Picker)` → `MainViewModel` → `ILocalidadesService` / `INomesService` → `HttpClient` → API do IBGE
→ JSON desserializado nos `Models` → `MainViewModel` → `CollectionView`.

- A **View** não faz nenhuma chamada HTTP: só faz *data binding* com o ViewModel.
- Os **Services** são registrados por interface em `MauiProgram.cs` e recebem o `HttpClient` por injeção de dependência.
- Os **Models** usam `[JsonPropertyName]` para mapear os campos do JSON (`nome`, `frequencia`, `sigla`...).

## ▶️ Como executar

### Pré-requisitos
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Workload do MAUI: `dotnet workload install maui`
- **Visual Studio 2022/2026** com a carga *Desenvolvimento de interface do usuário de aplicativo multiplataforma .NET*
  (ou VS Code com a extensão .NET MAUI)
- Para Android: Android SDK + um emulador criado no Android Device Manager (ou celular com depuração USB)
- Conexão com a internet (os dados vêm da API do IBGE em tempo real)

### Pelo Visual Studio
1. Abra `IbgeNomes.slnx`.
2. Na barra de cima escolha o destino: **Android Emulator** (ou **Windows Machine**).
3. Aperte **F5**.

### Pela linha de comando
```bash
# Android (com um emulador aberto ou celular conectado)
dotnet build IbgeNomes/IbgeNomes.csproj -t:Run -f net10.0-android

# Windows
dotnet build IbgeNomes/IbgeNomes.csproj -t:Run -f net10.0-windows10.0.19041.0
```

> **Windows:** se der erro `XamlCompiler.exe ... código 1` na compilação, o caminho da pasta está longo demais.
> Clone o repositório num caminho curto, por exemplo `C:\dev\IbgeNomes`.

## 🧪 Como usar
1. Abra o app — a lista de estados é carregada automaticamente.
2. Escolha um estado → aparecem os nomes mais comuns do estado inteiro.
3. (Opcional) Escolha um município → a lista é atualizada para aquele município.
4. Toque em **Mulheres**, **Homens** ou **Sobrenomes** para trocar a lista.
