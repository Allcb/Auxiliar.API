using Auxiliar.Application.Interfaces;
using Auxiliar.Domain.Core.Types;
using Auxiliar.Infra.CrossCutting.ExceptionHandler.Extensions;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Auxiliar.Application.Services
{
    public class UteisAppService : IUteisAppService
    {
        public class Sorteio
        {
            public float Numero1 { get; set; }
            public float Numero2 { get; set; }
            public float Numero3 { get; set; }
            public float Numero4 { get; set; }
            public float Numero5 { get; set; }
            public float Numero6 { get; set; }
            public float Label { get; set; }
        }

        public class PrevisaoSorteio
        {
            public float Numero1 { get; set; }
            public float Numero2 { get; set; }
            public float Numero3 { get; set; }
            public float Numero4 { get; set; }
            public float Numero5 { get; set; }
            public float Numero6 { get; set; }
        }

        // Classe auxiliar para montagem das linhas de treino (features = sorteio atual, labels = próximo sorteio)
        private class TreinoRow
        {
            public float Numero1 { get; set; }
            public float Numero2 { get; set; }
            public float Numero3 { get; set; }
            public float Numero4 { get; set; }
            public float Numero5 { get; set; }
            public float Numero6 { get; set; }

            public float Label1 { get; set; }
            public float Label2 { get; set; }
            public float Label3 { get; set; }
            public float Label4 { get; set; }
            public float Label5 { get; set; }
            public float Label6 { get; set; }
        }

        private class SinglePrediction
        {
            [ColumnName("Score")]
            public float Score { get; set; }
        }

        #region Metodos Publicos

        public string GerarCpf()
        {
            string _novoCpf = new Random().Next(100000000, 999999999).ToString();

            return _novoCpf += GerarDigitos(novoDocumento: _novoCpf,
                                            fatorMultiplicacao: new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 });
        }

        public bool ValidarCpf(string cpf)
        {
            cpf = cpf.Trim()
                     .Replace(".", string.Empty)
                     .Replace("-", string.Empty);

            if (cpf.Length != 11 || cpf.Equals("12345678909"))
                return false;

            return ValidarDocumento(documento: cpf,
                                    fatorMultiplicacao: new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 });
        }

        public bool ValidarCnpj(string cnpj)
        {
            cnpj = cnpj.Trim()
                       .Replace(".", string.Empty)
                       .Replace("/", string.Empty)
                       .Replace("-", string.Empty);

            if (cnpj.Length != 14)
                return false;

            int[] _fatorMultiplicacao = new int[13] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            return ValidarDocumento(cnpj, _fatorMultiplicacao);
        }

        public string GerarSenhaForte(int quantidadeCaracteres = 12)
        {
            StringBuilder _senha = new StringBuilder(quantidadeCaracteres);

            using (RandomNumberGenerator valorAleatorio = RandomNumberGenerator.Create())
            {
                byte[] _arrayByte = new byte[4];

                for (int indice = 0; indice < quantidadeCaracteres; indice++)
                {
                    valorAleatorio.GetBytes(_arrayByte);

                    _senha.Append(SenhaTypes.TODOS_CARACTERES[Convert.ToInt32(BitConverter.ToUInt32(_arrayByte, 0) % SenhaTypes.TODOS_CARACTERES.Length)]);
                }
            }

            return _senha.ToString();
        }

        public List<int> GerarMegaSena(List<List<int>> serieHistorica, int quantidadeItemAvaliar = default)
        {
            if (quantidadeItemAvaliar == default)
                quantidadeItemAvaliar = serieHistorica.Count;

            List<int> previsao = PreverProximaSequencia(serieHistorica, quantidadeItemAvaliar);

            return previsao;
        }

        public string GerarMegaSenaIA()
        {
            try
            {
                var mlContext = new MLContext();

                var caminho = @"F:\Atividades\Mega\resultados.xlsx";
                List<Sorteio> dados = LerPlanilhaParaSorteios(caminho);

                if (dados == null || dados.Count < 2)
                    return "Dados insuficientes para treinar o modelo.";

                var linhasTreino = new List<TreinoRow>();
                for (int i = 0; i < dados.Count - 1; i++)
                {
                    var atual = dados[i];
                    var proximo = dados[i + 1];
                    linhasTreino.Add(new TreinoRow
                    {
                        Numero1 = atual.Numero1,
                        Numero2 = atual.Numero2,
                        Numero3 = atual.Numero3,
                        Numero4 = atual.Numero4,
                        Numero5 = atual.Numero5,
                        Numero6 = atual.Numero6,

                        Label1 = proximo.Numero1,
                        Label2 = proximo.Numero2,
                        Label3 = proximo.Numero3,
                        Label4 = proximo.Numero4,
                        Label5 = proximo.Numero5,
                        Label6 = proximo.Numero6
                    });
                }

                var trainingData = mlContext.Data.LoadFromEnumerable(linhasTreino);

                ITransformer TreinarModelo(string labelPropertyName)
                {
                    var pipeline = mlContext.Transforms.Concatenate("Features", nameof(TreinoRow.Numero1), nameof(TreinoRow.Numero2), nameof(TreinoRow.Numero3), nameof(TreinoRow.Numero4), nameof(TreinoRow.Numero5), nameof(TreinoRow.Numero6))
                                               .Append(mlContext.Transforms.CopyColumns(outputColumnName: "Label", inputColumnName: labelPropertyName))
                                               .Append(mlContext.Regression.Trainers.FastTree());

                    return pipeline.Fit(trainingData);
                }

                var modelos = new List<ITransformer>
                {
                    TreinarModelo(nameof(TreinoRow.Label1)),
                    TreinarModelo(nameof(TreinoRow.Label2)),
                    TreinarModelo(nameof(TreinoRow.Label3)),
                    TreinarModelo(nameof(TreinoRow.Label4)),
                    TreinarModelo(nameof(TreinoRow.Label5)),
                    TreinarModelo(nameof(TreinoRow.Label6))
                };

                var ultimo = dados.Last();
                var entrada = new TreinoRow
                {
                    Numero1 = ultimo.Numero1,
                    Numero2 = ultimo.Numero2,
                    Numero3 = ultimo.Numero3,
                    Numero4 = ultimo.Numero4,
                    Numero5 = ultimo.Numero5,
                    Numero6 = ultimo.Numero6
                };

                var previsoes = new List<int>();

                for (int i = 0; i < modelos.Count; i++)
                {
                    var engine = mlContext.Model.CreatePredictionEngine<TreinoRow, SinglePrediction>(modelos[i]);
                    var score = engine.Predict(entrada).Score;
                    var valor = (int)Math.Round(score);

                    if (valor < 1) valor = 1;
                    if (valor > 60) valor = 60;

                    while (previsoes.Contains(valor))
                    {
                        valor = valor == 60 ? 1 : valor + 1;
                    }

                    previsoes.Add(valor);
                }

                return $"Previsão: {string.Join(", ", previsoes)}";
            }
            catch (Exception)
            {
                return "Erro ao gerar previsão.";
            }
        }

        public string ConverterImagemParaBase64(string caminhoImagem)
        {
            if (string.IsNullOrWhiteSpace(caminhoImagem) || !File.Exists(caminhoImagem))
                throw new ApiException(messages: "Arquivo de imagem não enviado ou não encontrado.", httpStatusCode: HttpStatusCode.BadRequest);

            var bytes = File.ReadAllBytes(caminhoImagem);
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Filtra uma lista de objetos JSON. Todos os filtros precisam bater (E); dentro de um filtro,
        /// valores separados por vírgula são alternativas (OU). A comparação ignora maiúsculas/minúsculas
        /// e, quando os dois lados são números, compara numericamente ("0100" = 100).
        /// </summary>
        public JArray FiltrarJson(JToken dados, IDictionary<string, string> filtros)
        {
            if (dados is null || dados.Type == JTokenType.Null)
                throw new ApiException(messages: "Informe o JSON a ser filtrado no campo \"dados\".", httpStatusCode: HttpStatusCode.BadRequest);

            IEnumerable<JToken> _itens = dados switch
            {
                JArray array => array,
                JObject objeto => new[] { objeto },
                _ => throw new ApiException(messages: "O campo \"dados\" precisa ser uma lista de objetos ou um objeto JSON.", httpStatusCode: HttpStatusCode.BadRequest)
            };

            List<(string Coluna, string[] Valores)> _filtros = (filtros ?? new Dictionary<string, string>())
                .Where(filtro => !string.IsNullOrWhiteSpace(filtro.Key))
                .Select(filtro => (Coluna: filtro.Key.Trim(),
                                   Valores: (filtro.Value ?? string.Empty).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)))
                .ToList();

            return new JArray(_itens.OfType<JObject>()
                                    .Where(item => _filtros.All(filtro => AtendeFiltro(item, filtro.Coluna, filtro.Valores)))
                                    .Select(item => item.DeepClone()));
        }

        /// <summary>
        /// Lê um arquivo .json enviado por upload e aplica os filtros (ver <see cref="FiltrarJson"/>).
        /// </summary>
        /// <param name="arquivo">Arquivo .json com uma lista de objetos</param>
        /// <param name="filtros">Texto no formato "Coluna": "Valor", "Coluna2": "Valor1,Valor2" (as chaves externas são opcionais)</param>
        public async Task<JArray> FiltrarArquivoJsonAsync(IFormFile arquivo, string filtros)
        {
            if (arquivo is null || arquivo.Length == 0)
                throw new ApiException(messages: "Selecione o arquivo .json a ser filtrado.", httpStatusCode: HttpStatusCode.BadRequest);

            JToken _dados;

            try
            {
                using StreamReader _leitor = new(arquivo.OpenReadStream(), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                using JsonTextReader _leitorJson = new(_leitor)
                {
                    // Mantém datas e decimais exatamente como estão no arquivo
                    DateParseHandling = DateParseHandling.None,
                    FloatParseHandling = FloatParseHandling.Decimal
                };

                _dados = await JToken.ReadFromAsync(_leitorJson);
            }
            catch (JsonException ex)
            {
                throw new ApiException(messages: $"O arquivo \"{arquivo.FileName}\" não é um JSON válido: {ex.Message}", httpStatusCode: HttpStatusCode.BadRequest);
            }

            return FiltrarJson(_dados, LerFiltros(filtros));
        }

        #endregion Metodos Publicos

        #region Metodos Privados

        private static Dictionary<string, string> LerFiltros(string filtros)
        {
            Dictionary<string, string> _resultado = new(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(filtros))
                return _resultado;

            string _texto = filtros.Trim();

            if (!_texto.StartsWith('{'))
                _texto = $"{{{_texto}}}";

            JObject _objeto;

            try
            {
                _objeto = JObject.Parse(_texto);
            }
            catch (JsonException)
            {
                throw new ApiException(messages: "Filtros inválidos. Use o formato \"Coluna\": \"Valor\", \"Coluna2\": \"Valor1,Valor2\".", httpStatusCode: HttpStatusCode.BadRequest);
            }

            foreach (JProperty propriedade in _objeto.Properties())
            {
                // Aceita também lista de valores: "YYYYY": ["AAA", "BBB"]
                _resultado[propriedade.Name] = propriedade.Value is JArray lista
                                                   ? string.Join(",", lista.Select(valor => valor.ToString()))
                                                   : propriedade.Value.ToString();
            }

            return _resultado;
        }

        private static bool AtendeFiltro(JObject item, string coluna, string[] valores)
        {
            // Procura a coluna ignorando maiúsculas/minúsculas; acessa propriedades aninhadas
            JToken _token = item.GetValue(coluna, StringComparison.OrdinalIgnoreCase)
                            ?? (coluna.Contains('.') ? item.SelectToken(coluna) : null);

            if (_token is null)
                return false;

            // Filtro sem valor ("Coluna": "") só exige que a coluna exista
            if (valores.Length == 0)
                return true;

            IEnumerable<JValue> _valoresItem = _token is JArray lista ? lista.OfType<JValue>() : _token is JValue valor ? new[] { valor } : Enumerable.Empty<JValue>();

            return _valoresItem.Any(valorItem => valores.Any(valorFiltro => ValoresIguais(valorItem, valorFiltro)));
        }

        private static bool ValoresIguais(JValue valorItem, string valorFiltro)
        {
            string _textoItem = valorItem.Type == JTokenType.Null
                                    ? "null"
                                    : Convert.ToString(valorItem.Value, CultureInfo.InvariantCulture);

            if (string.Equals(_textoItem, valorFiltro, StringComparison.OrdinalIgnoreCase))
                return true;

            return decimal.TryParse(_textoItem, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal _numeroItem)
                   && decimal.TryParse(valorFiltro, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal _numeroFiltro)
                   && _numeroItem == _numeroFiltro;
        }

        private string GerarDigitos(string novoDocumento, int[] fatorMultiplicacao)
        {
            int[] _soma = new int[2] { 0, 0 },
                  _resultado = new int[2] { 0, 0 },
                  _digitos = new int[novoDocumento.Length + 1];

            string _digitoVerificador = string.Empty;

            try
            {
                for (int _digito = 0; _digito < novoDocumento.Length; _digito++)
                {
                    _digitos[_digito] = int.Parse(novoDocumento.Substring(_digito, 1));

                    if (_digito <= novoDocumento.Length - 1)
                        _soma[0] += _digitos[_digito] * fatorMultiplicacao[_digito + 1];

                    if (_digito <= novoDocumento.Length)
                        _soma[1] += _digitos[_digito] * fatorMultiplicacao[_digito];
                }

                for (int _digito = 0; _digito < 2; _digito++)
                {
                    _resultado[_digito] = (_soma[_digito] % 11);

                    if ((_resultado[_digito] == 0) || (_resultado[_digito] == 1))
                        _digitoVerificador += "0";
                    else
                        _digitoVerificador += (11 - _resultado[_digito]).ToString();

                    if (_digito == 0)
                    {
                        _digitos[novoDocumento.Length] = int.Parse(_digitoVerificador);
                        _soma[1] += _digitos[novoDocumento.Length] * fatorMultiplicacao[novoDocumento.Length];
                    }
                }

                return _digitoVerificador;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private static bool ValidarDocumento(string documento, int[] fatorMultiplicacao)
        {
            int[] _soma = new int[2] { 0, 0 },
                  _resultado = new int[2] { 0, 0 },
                  _digitos = new int[documento.Length];

            bool _digitoIgual = true;

            string _digitoVerificador = string.Empty;

            try
            {
                for (int _digito = 0; _digito < documento.Length; _digito++)
                {
                    if (documento[_digito] != documento[0])
                        _digitoIgual = false;

                    _digitos[_digito] = int.Parse(documento.Substring(_digito, 1));

                    if (_digito <= documento.Length - 3)
                        _soma[0] += _digitos[_digito] * fatorMultiplicacao[_digito + 1];

                    if (_digito <= documento.Length - 2)
                        _soma[1] += _digitos[_digito] * fatorMultiplicacao[_digito];
                }

                if (_digitoIgual)
                    return false;

                for (int _digito = 0; _digito < 2; _digito++)
                {
                    _resultado[_digito] = (_soma[_digito] % 11);

                    if ((_resultado[_digito] == 0) || (_resultado[_digito] == 1))
                        _digitoVerificador += (0).ToString();
                    else
                        _digitoVerificador += (11 - _resultado[_digito]).ToString();
                }

                return documento.EndsWith(_digitoVerificador);
            }
            catch
            {
                return false;
            }
        }

        public static double PreverProximoResultado(List<double> serieHistorica, int janela = 3)
        {
            if (serieHistorica == null || serieHistorica.Count < janela)
                throw new ArgumentException("A série histórica deve ter pelo menos o número de elementos da janela.");

            // Calcula a média dos últimos 'n' elementos, onde 'n' é o tamanho da janela
            double mediaMovel = serieHistorica.Skip(serieHistorica.Count - janela).Average();

            return mediaMovel;
        }

        // Método para prever o próximo conjunto de resultados com base em média móvel
        public static List<int> PreverProximaSequencia(List<List<int>> serieHistorica, int janela = 5)
        {
            if (serieHistorica == null || serieHistorica.Count < janela)
                throw new ArgumentException("A série histórica deve conter pelo menos a quantidade de elementos especificada na janela.");

            int numerosPorSorteio = serieHistorica[0].Count;
            List<int> proximaSequencia = new List<int>();

            for (int i = 0; i < numerosPorSorteio; i++)
            {
                // Calcula a média dos últimos números da posição 'i' em cada sorteio
                double media = serieHistorica
                    .Skip(serieHistorica.Count - janela)
                    .Select(sorteio => sorteio[i])
                    .Average();

                // Arredonda a média para o inteiro mais próximo
                proximaSequencia.Add((int)Math.Round(media));
            }

            return proximaSequencia;
        }

        private List<Sorteio> LerPlanilhaParaSorteios(string caminhoArquivo, string nomeAba = null)
        {
            var lista = new List<Sorteio>();

            using (var fs = new FileStream(caminhoArquivo, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var ms = new MemoryStream())
            {
                fs.CopyTo(ms);
                ms.Position = 0;

                using (var workbook = new XLWorkbook(ms))
                {
                    var worksheet = nomeAba == null ? workbook.Worksheets.First() : workbook.Worksheet(nomeAba);
                    var primeiraLinhaDados = 2;
                    var ultimaLinha = worksheet.LastRowUsed().RowNumber();

                    for (int r = primeiraLinhaDados; r <= ultimaLinha; r++)
                    {
                        if (TryReadRowAsNumeros(worksheet, r, out float n1, out float n2, out float n3, out float n4, out float n5, out float n6))
                        {
                            lista.Add(new Sorteio
                            {
                                Numero1 = n1,
                                Numero2 = n2,
                                Numero3 = n3,
                                Numero4 = n4,
                                Numero5 = n5,
                                Numero6 = n6
                                // Label pode ser atribuído aqui se necessário
                            });
                        }
                        else
                        {
                            // opcional: logar a linha r ignorada
                        }
                    }
                }
            }

            return lista;
        }

        private bool TryReadRowAsNumeros(IXLWorksheet sheet, int row, out float n1, out float n2, out float n3, out float n4, out float n5, out float n6)
        {
            n1 = n2 = n3 = n4 = n5 = n6 = 0f;
            for (int c = 1; c <= 6; c++)
            {
                var cell = sheet.Cell(row, c);
                double value;

                // Preferir tentativa direta, depois parse com cultura corrente e InvariantCulture como fallback
                if (cell.DataType == XLDataType.Number)
                {
                    value = cell.GetDouble();
                }
                else
                {
                    var text = cell.GetString()?.Trim();
                    if (string.IsNullOrEmpty(text) ||
                        (!double.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out value) &&
                         !double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value)))
                    {
                        return false; // célula inválida -> falha na leitura da linha
                    }
                }

                switch (c)
                {
                    case 1: n1 = (float)value; break;
                    case 2: n2 = (float)value; break;
                    case 3: n3 = (float)value; break;
                    case 4: n4 = (float)value; break;
                    case 5: n5 = (float)value; break;
                    case 6: n6 = (float)value; break;
                }
            }

            return true;
        }

        #endregion Metodos Privados
    }
}