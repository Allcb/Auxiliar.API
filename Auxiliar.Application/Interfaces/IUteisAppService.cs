using Microsoft.AspNetCore.Http;

namespace Auxiliar.Application.Interfaces
{
    public interface IUteisAppService
    {
        #region Metodos Publicos

        string GerarCpf();

        bool ValidarCpf(string cpf);

        bool ValidarCnpj(string cnpj);

        string GerarSenhaForte(int quantidadeCaracteres);

        List<int> GerarMegaSena(List<List<int>> serieHistorica, int quantidadeItemAvaliar);

        string GerarMegaSenaIA();

        string ConverterImagemParaBase64(string caminhoImagem);

        #endregion Metodos Publicos
    }
}