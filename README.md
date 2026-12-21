# API REST AUXILIAR
Ferramentas para Desenvolvedores em C# com .NET 10, Entity Framework, SQL Server, Swagger e docker 

![.NET](https://img.shields.io/badge/.NET-10-brightgreen) ![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Latest-blue) ![SQL Server](https://img.shields.io/badge/SQL%20Server-Latest-orange) ![Swagger](https://img.shields.io/badge/Swagger-green) ![Docker](https://img.shields.io/badge/Docker-blue)

 

Esta é uma API REST desenvolvida em C# com o framework .NET 10, usando Entity Framework e SQL Server como banco de dados. O principal objetivo desta API é fornecer uma coleção de ferramentas úteis para desenvolvedores, facilitando tarefas comuns e recorrentes no desenvolvimento de software.

## Funcionalidades Principais

A API oferece as seguintes funcionalidades:

### Geração de CPF Aleatório

- Rota para gerar números de CPF aleatórios válidos, úteis para testes e simulações.

### Validação de documento (CPF ou CNPJ)

- Rota para validar a autenticidade de números de CPF ou CNPJ, garantindo a integridade dos dados, será necessário fornecer o tipo do documento na requisição.

### Geração de IDs GUID

- Rota para criar identificadores únicos globalmente (GUIDs), essenciais para manter a integridade e unicidade dos registros em um sistema.

### Geração de senha forte

- Rota para gerar senhas fortes com a quantidade de caracteres desejada.

### Sugestão de números da Mega-Sena

- Rota que sugere números a partir de uma série histórica enviada na requisição.
- Rota que usa ML.NET (FastTree) para sugerir números a partir de uma planilha de resultados (`F:\Atividades\Mega\resultados.xlsx`, caminho fixo no `UteisAppService`).

### Filtro de JSON

- Rota que recebe um **arquivo .json** (upload, com botão "Escolher arquivo" no Swagger) e os filtros `"Coluna": "Valor"`, e devolve só os itens que atendem a todos os filtros. Para aceitar mais de um valor na mesma coluna, separe por vírgula. A comparação ignora maiúsculas/minúsculas e compara números pelo valor (`"0100"` = `100`).
- Campo `Filtros` (texto), por exemplo: `"XXXXX": "0100", "YYYYYY": "AAA,BBB"`
- Pelo terminal:

```shell
curl -X POST "{ambiente}/api/v1/uteis/filtrar/json" -F "Arquivo=@dados.json" --form-string "Filtros=\"XXXXX\": \"0100\", \"YYYYYY\": \"AAA\""
```

### Conversão de imagem para Base64

- Rota para converter uma imagem (caminho informado no corpo da requisição) em texto Base64.

### Orquestrador de agentes de IA (em desenvolvimento)

- Executa uma sequência de agentes (tabela `Agent`, por ordem) sobre um pedido do usuário. Cada agente chama uma LLM compatível com OpenAI e gera um artefato (`Artifact`), registrado como etapa (`Step`) de uma execução (`Execution`).
- Projetos envolvidos: `Auxiliar.Workflow` (motor), `Auxiliar.Infra.CrossCutting.LLM` (cliente da LLM) e os comandos `ExecuteWorkflowCommand` e `UpdateAgentPromptCommand` em `Auxiliar.Application`.
- Ainda não há rota exposta para o orquestrador.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Entity Framework](https://docs.microsoft.com/en-us/ef/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)

## Configuração da LLM (orquestrador)

No `appsettings.json`, seção `GitHub`:

- `BaseUrl`: endpoint compatível com OpenAI (padrão: `https://models.github.ai/inference/`).
- `Model`: modelo a ser usado (padrão: `openai/gpt-4.1`).
- `ApiKey`: token de acesso. Não coloque o token no arquivo versionado; prefira `dotnet user-secrets set "GitHub:ApiKey" "<token>"` ou a variável de ambiente `GitHub__ApiKey`.

## Rodando local

1. Clone este repositório em sua máquina local.
2. Certifique-se de ter os requisitos instalados.
3. Configure a conexão com o banco de dados SQL Server no arquivo `appsettings.json`.
4. Execute a migração inicial para criar o esquema do banco de dados.

```shell
dotnet ef database update
```

## Como Usar

1. Inicie o aplicativo.
   ```shell
   dotnet run
   ```

Acesse a API através do seu navegador ou cliente REST, como o Postman ou Insomnia.

## Documentação da API

A documentação da API está disponível através do Swagger. Para acessá-la, siga os passos abaixo:

1. Certifique-se de que o aplicativo está em execução.

2. Abra um navegador da web e acesse o seguinte URL:

`{ambiente}/api/v1/documentation/index.html`
Substitua `{ambiente}` pela porta em que o aplicativo está sendo executado, exemplo: `https://localhost:8080`

## Rotas da API

Todas as rotas abaixo são `POST` e não exigem autenticação.

| Rota | Parâmetros | Descrição |
|---|---|---|
| `{ambiente}/api/v1/uteis/guid?quantidadeGuids={n}` | `quantidadeGuids` (query) | Gera a quantidade desejada de GUIDs. |
| `{ambiente}/api/v1/uteis/gerar/cpf` | - | Gera um CPF válido aleatório. |
| `{ambiente}/api/v1/uteis/validar/documento?tipoDocumento={0\|1}` | `tipoDocumento` (0 = CPF, 1 = CNPJ) e o documento no corpo (string) | Valida CPF ou CNPJ. |
| `{ambiente}/api/v1/uteis/gerar/senha?quantidadeCaracteres={n}` | `quantidadeCaracteres` (query) | Gera uma senha forte. |
| `{ambiente}/api/v1/uteis/gerar/numero-mega-sena?quantidadeItemAvaliar={n}` | série histórica no corpo (`List<List<int>>`) | Sugere números da Mega-Sena com base no histórico enviado. |
| `{ambiente}/api/v1/uteis/gerar/numero-mega-sena-IA` | - | Sugere números da Mega-Sena com ML.NET a partir da planilha de resultados. |
| `{ambiente}/api/v1/uteis/converter/imagem-base64` | caminho da imagem no corpo (string) | Converte uma imagem para Base64. |
| `{ambiente}/api/v1/uteis/filtrar/json` | `multipart/form-data`: `Arquivo` (.json) e `Filtros` (`"Coluna": "Valor"`) | Filtra a lista e devolve só os itens que atendem a todos os filtros. Valores separados por vírgula na mesma coluna funcionam como OU. |

## Docker

Se preferir, você também pode executar a aplicação em um contêiner Docker. Certifique-se de que o Docker esteja instalado em sua máquina e siga os passos abaixo:

1. Clone este repositório em sua máquina local.

2. Navegue até o diretório do projeto.

3. Na raiz da solution, crie a imagem e suba o contêiner:
```shell
docker build -t auxiliar-api -f src/Auxiliar.Services.Host/Dockerfile .
docker run -d -p 8080:8080 auxiliar-api
```

A partir do .NET 8 as imagens oficiais escutam na porta `8080` por padrão. Troque `8080:8080` se quiser expor outra porta na sua máquina.

## Rotas HealthCheck

- `HttpPost {ambiente}/api/status` - Status.
- `HttpPost {ambiente}/api/api/dashboard` - dashboard.

## Contribuição

Fique à vontade para contribuir para este projeto. Se você tiver ideias para novas ferramentas ou melhorias, sinta-se à vontade para abrir uma issue ou enviar um pull request.

## Licença

Este projeto está sob a licença MIT. Consulte o arquivo LICENSE para obter detalhes.

Esperamos que esta API seja uma valiosa adição ao seu conjunto de ferramentas de desenvolvimento! Se você tiver alguma dúvida ou precisar de assistência, não hesite em entrar em contato conosco.

