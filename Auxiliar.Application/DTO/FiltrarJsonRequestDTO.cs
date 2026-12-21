using Microsoft.AspNetCore.Http;

namespace Auxiliar.Application.DTO
{
    public class FiltrarJsonRequestDTO
    {
        /// <summary>
        /// Arquivo .json a ser filtrado: uma lista de objetos (ou um único objeto).
        /// </summary>
        public IFormFile Arquivo { get; set; }

        /// <summary>
        /// Filtros no formato "Coluna": "Valor". Para mais de um valor na mesma coluna, separe por vírgula.
        /// Ex.: "XXXXXX": "0100", "YYYYYY": "AAA,BBB"
        /// </summary>
        public string Filtros { get; set; }
    }
}
