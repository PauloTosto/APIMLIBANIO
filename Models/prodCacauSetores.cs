using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    //public class prodCacauSetores
    // {

    /*public class Padrao_Google
    {
        public string kind { get; set; }
        public int totalitems { get; set; }
        public IEnumerable<Trab_Api> items { get; set; }
    }
    */



    public class Api_Cacau_Setores
    {
        public string kind { get; set; }
        public int totalitems { get; set; }
        public IList<DadosSetores> Setores { get; set; }
        public IList<Periodo> Periodos { get; set; }
    }


    public class DadosSetores
    {  // para cada setor
        public string id { get; set; }
        public DadosCadastrais cadastrais { get; set; }
       
        public DadosSetores()
        {
            cadastrais = new DadosCadastrais();
            
        }
        
    }
    
    public class DadosCadastrais
    {
        public string Setor { get; set; }
        public string Descricao { get; set; }
        public double Totplantio { get; set; }
        public double Novas { get; set; }
        public double Adultas { get; set; }
        public double Area { get; set; }
        public double Densidade { get; set; }
        public DadosGeraisCacau geraisCacau { get; set; }
        public DadosCadastrais()
        {
            geraisCacau = new DadosGeraisCacau();
        }
    }
    public class DadosGeraisCacau
    {

        public IList<setorProducao> SetoresProducao { get; set; }
        public IList<setorEmCurso> SetoresEmCurso { get; set; }
        public DadosGeraisCacau()
        {
            SetoresProducao = new List<setorProducao>();
            SetoresEmCurso = new List<setorEmCurso>();
        }

    }
    public class Periodo
    {
        public string id { get; set; }
        public DadoPeriodo DadoPeriodo { get; set; }
        public Periodo()
        {
            DadoPeriodo = new DadoPeriodo();
        }
    }

    public class DadoPeriodo
    {
        public int NPeriodo { get; set; }
        public DateTime DataDe { get; set; }
        public DateTime DataAte { get; set; }
    }

    public class setorProducao
    {
       // public string Setor { get; set; }
        public int NPeriodo { get; set; }
        public double TotNQuant { get; set; }
        public double AcumProd { get; set; }
       // public double AcumPrev { get; set; }

    }
    public class setorEmCurso
    {
       // public string Setor { get; set; }
        public int NPeriodo { get; set; }
        public int GrupoProd { get; set; }
        public string GrupoDesc { get; set; }
        public double Previsto { get; set; }

    }

}
//}
