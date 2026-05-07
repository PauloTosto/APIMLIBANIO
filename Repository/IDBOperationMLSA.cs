using ApiMLSA10.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Repository
{
    public interface IDBOperationMLSA
    {
        IEnumerable<List< object>> SelectDBML(string query);

        IEnumerable<Dictionary<string, object>> SelectDB(string query);

        IEnumerable<List<List<object>>> SelectDBMLMulti(string query);

        List<Tabela> SelectDBMLMultiJson(string query);
        public List<DataSet> SelectDBMLMultiCSharp(string query);

        public List<DataSet> SelectStoreProcedureCSharp(string query);

        public int SelectStoreProcedureExecuteNoQuery(string query);

        int GraveAltere(string query);
        int Insere(string query);

        // operação Excel

        IEnumerable<Dictionary<string, object>> SelectExcel(string pathToExcel, string sheetName);

        

    }
}
