using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Folha;
using System.Data;
using ApiMLSA2021.Models;

namespace ApiMLSA10.RepositoryEspecial
{
    public interface IDBEspecialTrabalhista
    {
        //IList<string> GeraArquivo(Modelos param);
        DataTable tabela_selecao(string sele);
        IEnumerable<List<List<object>>> FolhaDBML(string query);
        IEnumerable<List<object>> SelectStoreSimples(string query);
        PadraoDelphi SelectStoreSimplesDelphi(string query);
        PadraoDelphiMulti SelectStoreMultiDelphi(string query);
        IDictionary<string, object> SelectStoreSimples_Json(string query); // retorna uma lista discionario json

    }
}
