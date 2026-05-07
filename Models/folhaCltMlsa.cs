using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    public class Api_FolhaClt
    {
        public string kind { get; set; }
        public int totalitems { get; set; }
        public IList<FolhaMensal> folhaMensal { get; set; }
        // public IList<Periodo> Periodos { get; set; }
    }

    public class FolhaMensal
    {  // para cada setor
        public string id { get; set; }
        public FolhaTrab folha { get; set; }

        public FolhaMensal()
        {
            folha = new FolhaTrab();

        }

    }



    public class FolhaTrab
    {
        public string cod { get; set; }
        public string nome { get; set; }
        public string  setor { get; set; }
        public string setorDescr { get; set; }
        public string  centro { get; set; }
	    public  string categoria { get; set; }
        public string cbo { get; set; }
        public string mensalista { get; set; }
        public string conta1 { get; set; }
        public string banco1 { get; set; }
        public string agencia1 { get; set; }
        public string cpf { get; set; }
        public string end_rua { get; set; }
        public string end_cid { get; set; }
        public string end_uf { get; set; }
        public string end_cep { get; set; }
        public double salbase { get; set; }
        public int id { get; set; }
        public double salario { get; set; } 
        public DateTime data { get; set; } // data da folha
        public DateTime admi { get; set; }
        public DateTime demi { get; set; }
        public double inss { get; set; }
        public double txinss { get; set; }
        public double baseIRF { get; set; }
        public double iRFonte { get; set; }
        public double salFam { get; set; }
        public double educ { get; set; }
        public double terc { get; set; }
        public double fgts { get; set; }
        public double decimo { get; set; }
        public double ferias { get; set; }
        public double vlr_HXA { get; set; }
        public double vlr_HXN { get; set; }
        public double vlr_HXS { get; set; }
        public double hXA { get; set; }
        public double hXN { get; set; }
        public double salLiq { get; set; }
        public double gratif { get; set; }
        public double iSind { get; set; }
        public double adiant { get; set; }
        public string ponto { get; set; }
        public double salarioAtual { get; set; }
        public double percConf { get; set; }
        public double horas_Dom { get; set; }
        public double horas_Fer { get; set; }
        public double vlr_Dom { get; set; }
        public double vlr_Fer { get; set; }
        public double fgts_Dec { get; set; }
        public double fgts_Fe { get; set; }
        public double educ_Dec { get; set; }
        public double educ_Fe { get; set; }
        public double multa_fgts { get; set; }
        public double hxs { get; set; }
        public double hefetiva { get; set; }
        public double faltas { get; set; }
        public double dias { get; set; }
    }
}
