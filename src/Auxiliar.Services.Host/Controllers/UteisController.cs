using Auxiliar.Application.DTO;
using Auxiliar.Application.Interfaces;
using Auxiliar.Domain.Core.Bus;
using Auxiliar.Domain.Core.Enum;
using Auxiliar.Domain.Core.Notifications;
using Auxiliar.Infra.CrossCutting.ExceptionHandler.Extensions;
using Auxiliar.Infra.CrossCutting.Helpers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Auxiliar.Services.Api.Controllers
{
    [Authorize, Route("[controller]")]
    public class UteisController : ApiController
    {
        #region Campos Privados

        private readonly IUteisAppService _uteisAppService;

        #endregion Campos Privados

        #region Construtores Publicos

        public UteisController(IUteisAppService uteisAppService,
                               INotificationHandler<DomainNotification> notifications,
                               IMediatorHandler mediator)
           : base(mediator, notifications)
        {
            _uteisAppService = uteisAppService;
        }

        #endregion Construtores Publicos

        #region POST

        /// <summary>
        /// Gerar GUID's.
        /// </summary>
        /// <param name="quantidadeGuids">Quantidade de GUID's a ser gerada</param>
        /// <returns></returns>
        [AllowAnonymous, HttpPost("guid")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(typeof(IEnumerable<Guid>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public IActionResult GerarGuid([FromQuery] int quantidadeGuids)
        {
            if (!ModelState.IsValid)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            List<Guid> _guids = new();

            for (int itens = 0; itens < quantidadeGuids; itens++)
            {
                _guids.Add(Guid.NewGuid());
            }

            return Response(_guids);
        }

        /// <summary>
        /// Gerar CPF fake.
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous, HttpPost("gerar/cpf")]
        [ProducesResponseType(typeof(string), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public IActionResult GerarCpf()
        {
            return Response(_uteisAppService.GerarCpf());
        }

        /// <summary>
        /// Validar Cpf ou Cnpj.
        /// </summary>
        /// <param name="documento">Dados do documento</param>
        /// <param name="tipoDocumento">Selecione o tipo do documento (0 = CPF e 1 = CNPJ) </param>
        /// <returns></returns>
        [AllowAnonymous, HttpPost("validar/documento")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(typeof(bool), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public IActionResult Validar(TipoDocumentoEnum tipoDocumento, [FromBody] string documento)
        {
            if (!ModelState.IsValid)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            bool _documentoValidado;

            switch (tipoDocumento)
            {
                case TipoDocumentoEnum.CPF:
                    _documentoValidado = _uteisAppService.ValidarCpf(cpf: documento);
                    break;

                default:
                    _documentoValidado = _uteisAppService.ValidarCnpj(cnpj: documento);
                    break;
            }

            return Response(_documentoValidado);
        }

        /// <summary>
        /// Gerar senha forte.
        /// </summary>
        /// <param name="quantidadeCaracteres">Quantidade de carecteres desejado para a senha a ser gerada</param>
        /// <returns></returns>
        [AllowAnonymous, HttpPost("gerar/Senha")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(typeof(IEnumerable<string>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public IActionResult GerarSenhaForte([FromQuery] int quantidadeCaracteres)
        {
            if (!ModelState.IsValid)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            return Response(_uteisAppService.GerarSenhaForte(quantidadeCaracteres: quantidadeCaracteres));
        }

        /// <summary>
        /// Gerar numero Mega sena.
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous, HttpPost("gerar/numero-mega-sena")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(typeof(List<int>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public IActionResult GerarMegaSena([FromBody] List<List<int>> serieHistorica, [FromQuery] int quantidadeItemAvaliar)
        {
            if (!ModelState.IsValid)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            return Response(_uteisAppService.GerarMegaSena(serieHistorica, quantidadeItemAvaliar));
        }

        /// <summary>
        /// Gerar numero Mega sena com IA.
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous, HttpPost("gerar/numero-mega-sena-IA")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(typeof(List<int>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public IActionResult GerarMegaSenaIA()
        {
            if (!ModelState.IsValid)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            return Response(_uteisAppService.GerarMegaSenaIA());
        }

        /// <summary>
        /// Converter imagem para Base64 a partir de um caminho de arquivo.
        /// </summary>
        /// <param name="caminhoImagem"></param>
        /// <returns></returns>
        /// <exception cref="ApiException"></exception>
        [AllowAnonymous, HttpPost("converter/imagem-base64")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(typeof(string), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(statusCode: StatusCodes.Status404NotFound)]
        public IActionResult ConverterImagemParaBase64([FromBody] string caminhoImagem)
        {
            if (!ModelState.IsValid)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            return Response(_uteisAppService.ConverterImagemParaBase64(caminhoImagem));
        }

        /// <summary>
        /// Filtrar um arquivo JSON por uma ou mais colunas.
        /// </summary>
        /// <remarks>
        /// Escolha o arquivo .json (uma lista de objetos) e informe os filtros no formato "Coluna": "Valor".
        /// Todos os filtros precisam ser atendidos. Para aceitar mais de um valor na mesma coluna, separe por vírgula.
        ///
        ///     "XXXXX": "0100", "YYYYYY": "AAA,BBB"
        /// </remarks>
        /// <param name="request">Arquivo .json e filtros</param>
        /// <returns>Lista JSON apenas com os itens que atendem aos filtros</returns>
        [AllowAnonymous, HttpPost("filtrar/json")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(object), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(statusCode: StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> FiltrarJson([FromForm] FiltrarJsonRequestDTO request)
        {
            if (!ModelState.IsValid || request is null)
                throw new ApiException(messages: ModelState.GetAllErrorsToString(),
                                       httpStatusCode: HttpStatusCode.BadRequest);

            return Response(await _uteisAppService.FiltrarArquivoJsonAsync(request.Arquivo, request.Filtros));
        }

        #endregion POST
    }
}