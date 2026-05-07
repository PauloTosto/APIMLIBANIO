using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    
    public class Tabela
    {
        public string nomeTable { get; set; }
        public IList<Coluna> colunas { get; set; }
        public IList<Registro> dados { get; set; }
        public Tabela()
        {
            this.colunas = new List<Coluna>();
            this.dados = new List<Registro>();
        }
    }
    
    public class Registro
    {
        public IList<Linha> registros { get; set; }
        public Registro()
        {
            registros = new List<Linha>();
        }
    }

    public class Coluna
    {
        public string ColumnName { get; set; } 
        public int DataType { get; set; }
        public Int16 ColumnSize { get; set; }
        public Int16 NumericPrecision { get; set; }
        
    }
    public class Linha
    {
        public string ColumnName { get; set; }
        public object Dado { get; set; }
    }

    public class PasseTabelas_CSharp
    {
        public IList<EstruturaDados> tabelas { get; set; }
        public PasseTabelas_CSharp()
        {
            tabelas = new List<EstruturaDados>();
        }

    }

    public class EstruturaDados
    {
        public DataTable dataschema { get; set; }
        public IList<Registro> dados { get; set; }
        public EstruturaDados()
        {
            dados = new List<Registro>();
        }

    }
}
