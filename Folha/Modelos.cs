using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Folha
{
    public class Modelos
    {
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public DateTime Datadigitada { get; set; }
        public string Tipo { get; set; }
        public bool Naograve { get; set; }
    }

    public class ModeloParam
    {
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public string Prod { get; set; }
        public int nvezes { get; set; }
        public int sp_numero { get; set; }
    }



    public class ListaDados
    {
        public string Codcad { get; set; }
        public string Nomecad { get; set; }
        public string Gleba { get; set; }

        public DateTime Datademi { get; set; }
        public DateTime Dataadmi { get; set; }
        public decimal Tsal { get; set; }
        public DateTime Ult_atual { get; set; }
        public bool Ret_demi { get; set; }
        public bool Ret_admi { get; set; }
        public bool Emferias  { get; set; }
        public int Dias_trab { get; set; }
        public int Ndepend { get; set; }
        public int Irdepend { get; set; }
     }




    public class Codigo
    {
        public string Indcod { get; set; }
        public string Desccod { get; set; }
        public decimal Diarias { get; set; }
        public decimal Horas_efetivas { get; set; }
        public decimal Horas50 { get; set; }
        public decimal Horas100 { get; set; }
        public decimal Horasfe { get; set; }
        public string Compati { get; set; }
    }

    public class ObjFi
    {
        public int Fi { get; set; }
        public int Doenca { get; set; }
        public int Fe { get; set; }
    }

    public class DiaCodigo
    {
        public List<string> Vetcod;
        public decimal Diarias { get; set; }
        public decimal Horas_extra { get; set; }
        public decimal Diariasn { get; set; }
        public decimal Horas_extran { get; set; }
        public decimal Diarias_adc { get; set; }
        public decimal Gratif_adc { get; set; }
        public  DiaCodigo()
        {
            Vetcod = new List<string>();
            for (var i=0;i<1; i++)
                Vetcod.Add("  ");
        }

  }
    

    public class ObjVet3
    {
        public List<DiaCodigo> Dados { get; set; }
        public string Ponto { get; set; }
        public ObjVet3()
        {
            Dados = new List<DiaCodigo>();
        }
    }


   

    public class ObjTrab
    {
        public List<ObjVet3> Vet3 { get; set; }
        public ObjFi Vet7 { get; set; }
        public Dictionary<string,ObjGleba> Vet2 { get; set; }
        public bool Ret_demi { get; set; }
        public bool Ret_admi { get; set; }
        public DateTime Datademi { get; set; }
        public DateTime Dataadmi { get; set; }
        public ObjTrab()
        {
            Vet3 = new List<ObjVet3>();
            Vet2 = new Dictionary<string, ObjGleba>();
            Vet7 = new ObjFi();
        }
    }
    public class CltGleba
    {
        public decimal Diarias { get; set; }
        public decimal Diarias_adc { get; set; }
        public decimal Gratif_adc { get; set; }
        public decimal Horas50 { get; set; }
        public decimal Horas100 { get; set; }
        public decimal Horasfe { get; set; }
        public decimal Diariasn { get; set; }
        public decimal Horas50n { get; set; }
        public decimal Horasfen { get; set; }
        public decimal Horas_efetivas { get; set; }
        public decimal Quant { get; set; }
        public decimal Vlrdiaria { get; set; }
        public string Ok { get; set; } 
    }

    
    public class ObjGleba
    {
        public List<CltGleba> Semana { get; set; }
        public string Fazmov { get; set; }
        public string Bl { get; set; }
        public string Nummod { get; set; }
        public string Codser { get; set; }
        public ObjGleba()
        {
            Semana = new List<CltGleba>();
        }
    }

    public class CltGratif
    {
        public string Num_mod { get; set; }
        public string Codser { get; set; }
        public string Setor { get; set; }
        public decimal Perc_diaria { get; set; }
        public decimal Vlr_real { get; set; }
        public DateTime  Dta_ini { get; set; }
        public DateTime Dta_fim { get; set; }


    }


    public class CltFolha
    {
        public decimal Hx { get; set; }
        public decimal Salario { get; set; }
        public decimal Gratif { get; set; }
        public decimal Hxs { get; set; }
        public decimal Vlr_hxs { get; set; }
        public decimal Hxa { get; set; }
        public decimal Vlr_hxa { get; set; }
        public decimal Hxn { get; set; }
        public decimal Vlr_hxn { get; set; }
        public decimal Hefetiva { get; set; }
        public decimal Quant { get; set; }

        public decimal Ferias { get; set; }
        public decimal Decimo { get; set; }
        public decimal Fgts { get; set; }
        public decimal Salfam { get; set; }
        public decimal Inss { get; set; }
        public decimal Irfonte { get; set; }

        public decimal Fgts_fe { get; set; }
        public decimal Fgts_dec { get; set; }

        public string Trab { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public string Num_mod { get; set; }
        public string Codser { get; set; }
        public string Ponto { get; set; }
        public DateTime Data { get; set; }
        public string Setor { get; set; }

        public int Faltas { get; set; }
    }
    public class ObjFerias
    {
        public Boolean Ferias { get; set; }
        public decimal Salcontrib { get; set; }
        public decimal Salfam { get; set; }

        public decimal Prov_ferias { get; set; }
        public decimal Prov_decimo { get; set; }
        public decimal Inss { get; set; }

    }

    

}
