using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA2021.Models
{
    public class PesquisaSafra
    {
        public List<ItemColetaAmbiente> itemsColetaAmbiente { get; set; }
        public List<ItemColetaFrutos> itemsColetaFrutos { get; set; }
        public PesquisaSafra()
        {
            itemsColetaFrutos = new List<ItemColetaFrutos>();
            itemsColetaAmbiente = new List<ItemColetaAmbiente>();
        }
    }

    /*
flora,	refol,	copa,	,	ID_ANT
    */
    public class ItemColetaAmbiente
    {
        public int Id { get; set; } // id do xamarin
        public int Id_Server { get; set; }
        public string Setor { get; set; }
        public int? Id_Ant { get; set; }
        public int Grupo { get; set; }
        public int Coleta { get; set; }
        public DateTime DtaColeta { get; set; }
        public int Quadra { get; set; }
        public int Arvore { get; set; }
        public int? flora { get; set; }
        public int? refol { get; set; }
        public int? copa { get; set; }
        public string podada { get; set; }
        public string rocada { get; set; }
        public string capinada { get; set; }
        public string raleada { get; set; }
        public string renovada { get; set; }
        public string desbrota { get; set; }
        public string adubada { get; set; }
        public string pulveriz { get; set; }
        public string ControlPP { get; set; }
        public string vento { get; set; }
        public string estiagem { get; set; }
        public string chuva { get; set; }
        public string ratos { get; set; }
        public string enchente { get; set; }
        public string insetos { get; set; }
        public string passaros { get; set; }
        public string ausenciaSombra { get; set; }
        public string excessoSombra { get; set; }
        public string Outros { get; set; }
        public int? lancado { get; set; }

        public ItemColetaAmbiente() { }

        public ItemColetaAmbiente(SqlDataReader row)
        {
            try
            {
                this.Id = 0;
                this.Id_Server = Convert.ToInt32(row["ID_SERVER"]);
                this.Quadra = Convert.ToInt32(row["QUADRA"]);
                this.Setor = row["SETOR"].ToString();
                this.DtaColeta = Convert.ToDateTime(row["DtaColeta"]);
                this.Id_Ant = Convert.IsDBNull(row["Id_Ant"]) ? 0 : Convert.ToInt32(row["Id_Ant"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);
                this.Coleta = Convert.ToInt32(row["Coleta"]);
                this.Arvore = Convert.ToInt32(row["Arvore"]);
                this.flora = Convert.IsDBNull(row["flora"]) ? 0 : Convert.ToInt32(row["flora"]);
                this.refol = Convert.IsDBNull(row["refol"]) ? 0 : Convert.ToInt32(row["refol"]);
                this.copa = Convert.IsDBNull(row["copa"]) ? 0 : Convert.ToInt32(row["copa"]);
                this.podada = row["podada"].ToString();
                this.rocada = row["rocada"].ToString();
                this.capinada = row["capinada"].ToString();
                this.raleada = row["raleada"].ToString();
                this.renovada = row["renovada"].ToString();
                this.desbrota = row["desbrota"].ToString();
                this.adubada = row["adubada"].ToString();
                this.pulveriz = row["pulveriz"].ToString();
                this.ControlPP = row["ControlPP"].ToString();
                this.vento = row["vento"].ToString();
                this.estiagem = row["estiagem"].ToString();
                this.chuva = row["chuva"].ToString();
                this.ratos = row["ratos"].ToString();
                this.enchente = row["enchente"].ToString();
                this.insetos = row["insetos"].ToString();
                this.passaros = row["passaros"].ToString();
                this.ausenciaSombra = row["ausenciaSombra"].ToString();
                this.excessoSombra = row["excessoSombra"].ToString();
                this.Outros = row["Outros"].ToString();
                this.lancado = Convert.IsDBNull(row["lancado"]) ? 0 : Convert.ToInt32(row["lancado"]);
            }
            catch (Exception E)
            {

                throw;
            }

        }

    }





    public class ItemColetaFrutos
    {
        public int Id { get; set; } // id do xamarin
        public int Id_Server { get; set; }
        public string Setor { get; set; }
        public int? Id_Ant { get; set; }
        public int Grupo { get; set; }

        public int Coleta { get; set; }
        public DateTime DtaColeta { get; set; }

        public int Quadra { get; set; }

        public int Arvore { get; set; }

        public int col { get; set; }
        public int F210 { get; set; }
        public int F189_210 { get; set; }
        public int F168_189 { get; set; }
        public int F147_168 { get; set; }
        public int F126_147 { get; set; }
        public int F105_126 { get; set; }
        public int F84_105 { get; set; }
        public int F63_84 { get; set; }
        public int F42_63 { get; set; }
        public int F21_42 { get; set; }
        public int F0_21 { get; set; }
        //public DateTime DtaColetaReal { get; set; }
        public int Podre { get; set; }
        public int Rato { get; set; }
        public int Peco { get; set; }
        public int Vas { get; set; }
        public int Perda { get; set; }

        public int N_COL { get; set; }
        public int C210 { get; set; }
        public int C189_210 { get; set; }
        public int C168_189 { get; set; }
        public int C147_168 { get; set; }
        public int C126_147 { get; set; }
        public int C105_126 { get; set; }
        public int C84_105 { get; set; }
        public int C63_84 { get; set; }
        public int C42_63 { get; set; }
        /*
         public int C210_Calc { get; set; }
        public int C189_210_Calc { get; set; }
        public int C168_189_Calc { get; set; }
        public int C147_168_Calc { get; set; }
        public int C126_147_Calc { get; set; }
        public int C105_126_Calc { get; set; }
        public int C84_105_Calc { get; set; }
        public int C63_84_Calc { get; set; }
        public int C42_63_Calc { get; set; } 
         */
        public int Erro { get; set; }

        public string Distribuir { get; set; }
        public int Err0_21 { get; set; }
        public int Err21_42 { get; set; }

        public int Err42_63 { get; set; }
        public int Err63_84 { get; set; }
        public int Err84_105 { get; set; }
        public int Err105_126 { get; set; }
        public int Err126_147 { get; set; }
        public int Err147_168 { get; set; }
        public int Err168_189 { get; set; }

        public int Err189_210 { get; set; }

        public int Pod210 { get; set; }
        public int Pod42_63 { get; set; }
        public int Pod63_84 { get; set; }
        public int Pod84_105 { get; set; }
        public int Pod105_126 { get; set; }
        public int Pod126_147 { get; set; }
        public int Pod147_168 { get; set; }
        public int Pod168_189 { get; set; }
        public int Pod189_210 { get; set; }

        public int Rat42_63 { get; set; }
        public int Rat63_84 { get; set; }
        public int Rat84_105 { get; set; }
        public int Rat105_126 { get; set; }
        public int Rat126_147 { get; set; }
        public int Rat147_168 { get; set; }
        public int Rat168_189 { get; set; }
        public int Rat189_210 { get; set; }
        public int Rat210 { get; set; }

        public int Vas0_21 { get; set; }
        public int Vas42_63 { get; set; }
        public int Vas63_84 { get; set; }
        public int Vas84_105 { get; set; }
        public int Vas105_126 { get; set; }
        public int Vas126_147 { get; set; }
        public int Vas147_168 { get; set; }
        public int Vas168_189 { get; set; }
        public int Vas189_210 { get; set; }
        public int Vas210 { get; set; }


        public int Peco0_21 { get; set; }
        public int Peco21_42 { get; set; }
        public int Peco42_63 { get; set; }
       
        public int Peco63_84 { get; set; }  // ABSOLETO


        public int Perda0_21 { get; set; }
        public int Perda21_42 { get; set; }
        public int Perda42_63 { get; set; }
        public int Perda63_84 { get; set; }
        public int Perda84_105 { get; set; }
        public int Perda105_126 { get; set; }
        public int Perda126_147 { get; set; }
        public int Perda147_168 { get; set; }
        public int Perda168_189 { get; set; }
        public int Perda189_210 { get; set; }
        public int Perda210 { get; set; }

        public int Estrag0_21 { get; set; }
        public int Estrag21_42 { get; set; }
        public int Estrag42_63 { get; set; }
        public int Estrag63_84 { get; set; }
        public int Estrag84_105 { get; set; }
        public int Estrag105_126 { get; set; }
        public int Estrag126_147 { get; set; }
        public int Estrag147_168 { get; set; }
        public int Estrag168_189 { get; set; }
        public int Estrag189_210 { get; set; }
        public int Estrag210 { get; set; }
        public string Safra { get; set; }

        public int Estrago { get; set; }
        public string Codigo { get; set; }

        public int? F210_Ant { get; set; }
        public int? F189_210_Ant { get; set; }
        public int? F168_189_Ant { get; set; }
        public int? F147_168_Ant { get; set; }
        public int? F126_147_Ant { get; set; }
        public int? F105_126_Ant { get; set; }
        public int? F84_105_Ant { get; set; }
        public int? F63_84_Ant { get; set; }
        public int? F42_63_Ant { get; set; }
        public int? F21_42_Ant { get; set; }
        public int? F0_21_Ant { get; set; }


        public ItemColetaFrutos()
        { }
        public ItemColetaFrutos(SqlDataReader row)
        {
            try
            {
                this.Id = 0;
                this.Id_Server = Convert.ToInt32(row["ID_SERVER"]);
                this.Quadra = Convert.ToInt32(row["QUADRA"]);
                this.Setor = row["SETOR"].ToString();
                this.Safra = row["SAFRA"].ToString();
                this.Codigo = row["CODIGO"].ToString();
                this.Distribuir = row["DISTRIBUIR"].ToString();
                this.DtaColeta = Convert.ToDateTime(row["DtaColeta"]);


                this.Id_Ant = Convert.IsDBNull(row["Id_Ant"]) ? 0 : Convert.ToInt32(row["Id_Ant"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);
                this.Coleta = Convert.ToInt32(row["Coleta"]);
                this.Arvore = Convert.ToInt32(row["Arvore"]);
                this.col = Convert.ToInt32(row["col"]);
                this.F210 = Convert.ToInt32(row["F210"]);
                this.F189_210 = Convert.ToInt32(row["F189_210"]);
                this.F168_189 = Convert.ToInt32(row["F168_189"]);
                this.F147_168 = Convert.ToInt32(row["F147_168"]);
                this.F126_147 = Convert.ToInt32(row["F126_147"]);
                this.F105_126 = Convert.ToInt32(row["F105_126"]);
                this.F84_105 = Convert.ToInt32(row["F84_105"]);
                this.F63_84 = Convert.ToInt32(row["F63_84"]);
                this.F42_63 = Convert.ToInt32(row["F42_63"]);
                this.F21_42 = Convert.ToInt32(row["F21_42"]);
                this.F0_21 = Convert.ToInt32(row["F0_21"]);
                this.Podre = Convert.ToInt32(row["Podre"]);
                this.Rato = Convert.ToInt32(row["Rato"]);
                this.Peco = Convert.ToInt32(row["Peco"]);
                this.Vas = Convert.ToInt32(row["Vas"]);
                this.Perda = Convert.ToInt32(row["Perda"]);
                this.N_COL = Convert.ToInt32(row["N_COL"]);
                this.C210 = Convert.ToInt32(row["C210"]);
                this.C189_210 = Convert.ToInt32(row["C189_210"]);
                this.C168_189 = Convert.ToInt32(row["C168_189"]);
                this.C147_168 = Convert.ToInt32(row["C147_168"]);
                this.C126_147 = Convert.ToInt32(row["C126_147"]);
                this.C105_126 = Convert.ToInt32(row["C105_126"]);
                this.C84_105 = Convert.ToInt32(row["C84_105"]);
                this.C63_84 = Convert.ToInt32(row["C63_84"]);
                this.C42_63 = Convert.ToInt32(row["C42_63"]);
                this.Erro = Convert.ToInt32(row["Erro"]);
                this.Err0_21 = Convert.ToInt32(row["Err0_21"]);
                this.Err21_42 = Convert.ToInt32(row["Err21_42"]);
                this.Err42_63 = Convert.ToInt32(row["Err42_63"]);
                this.Err63_84 = Convert.ToInt32(row["Err63_84"]);
                this.Err84_105 = Convert.ToInt32(row["Err84_105"]);
                this.Err105_126 = Convert.ToInt32(row["Err105_126"]);
                this.Err126_147 = Convert.ToInt32(row["Err126_147"]);
                this.Err147_168 = Convert.ToInt32(row["Err147_168"]);
                this.Err168_189 = Convert.ToInt32(row["Err168_189"]);
                this.Err189_210 = Convert.ToInt32(row["Err189_210"]);
                this.Pod210 = Convert.ToInt32(row["Pod210"]);
                this.Pod42_63 = Convert.ToInt32(row["Pod42_63"]);
                this.Pod63_84 = Convert.ToInt32(row["Pod63_84"]);
                this.Pod84_105 = Convert.ToInt32(row["Pod84_105"]);
                this.Pod105_126 = Convert.ToInt32(row["Pod105_126"]);
                this.Pod126_147 = Convert.ToInt32(row["Pod126_147"]);
                this.Pod147_168 = Convert.ToInt32(row["Pod147_168"]);
                this.Pod168_189 = Convert.ToInt32(row["Pod168_189"]);
                this.Pod189_210 = Convert.ToInt32(row["Pod189_210"]);
                this.Rat42_63 = Convert.ToInt32(row["Rat42_63"]);
                this.Rat63_84 = Convert.ToInt32(row["Rat63_84"]);
                this.Rat84_105 = Convert.ToInt32(row["Rat84_105"]);
                this.Rat105_126 = Convert.ToInt32(row["Rat105_126"]);
                this.Rat126_147 = Convert.ToInt32(row["Rat126_147"]);
                this.Rat147_168 = Convert.ToInt32(row["Rat147_168"]);
                this.Rat168_189 = Convert.ToInt32(row["Rat168_189"]);
                this.Rat189_210 = Convert.ToInt32(row["Rat189_210"]);
                this.Rat210 = Convert.ToInt32(row["Rat210"]);
                this.Vas0_21 = Convert.ToInt32(row["Vas0_21"]);
                this.Vas42_63 = Convert.ToInt32(row["Vas42_63"]);
                this.Vas63_84 = Convert.ToInt32(row["Vas63_84"]);
                this.Vas84_105 = Convert.ToInt32(row["Vas84_105"]);
                this.Vas105_126 = Convert.ToInt32(row["Vas105_126"]);
                this.Vas126_147 = Convert.ToInt32(row["Vas126_147"]);
                this.Vas147_168 = Convert.ToInt32(row["Vas147_168"]);
                this.Vas168_189 = Convert.ToInt32(row["Vas168_189"]);
                this.Vas189_210 = Convert.ToInt32(row["Vas189_210"]);
                this.Vas210 = Convert.ToInt32(row["Vas210"]);
                this.Peco0_21 = Convert.ToInt32(row["Peco0_21"]);
                this.Peco21_42 = Convert.ToInt32(row["Peco21_42"]);
                this.Peco42_63 = Convert.ToInt32(row["Peco42_63"]);
                try
                {
                    this.Peco63_84 = Convert.ToInt32(row["Peco63_84"]);  // ABSOLETO
                }
                catch (Exception)
                {
                }
               
                this.Perda0_21 = Convert.ToInt32(row["Perda0_21"]);
                this.Perda21_42 = Convert.ToInt32(row["Perda21_42"]);
                this.Perda42_63 = Convert.ToInt32(row["Perda42_63"]);
                this.Perda63_84 = Convert.ToInt32(row["Perda63_84"]);
                this.Perda84_105 = Convert.ToInt32(row["Perda84_105"]);
                this.Perda105_126 = Convert.ToInt32(row["Perda105_126"]);
                this.Perda126_147 = Convert.ToInt32(row["Perda126_147"]);
                this.Perda147_168 = Convert.ToInt32(row["Perda147_168"]);
                this.Perda168_189 = Convert.ToInt32(row["Perda168_189"]);
                this.Perda189_210 = Convert.ToInt32(row["Perda189_210"]);
                this.Perda210 = Convert.ToInt32(row["Perda210"]);
                this.Estrag0_21 = Convert.ToInt32(row["Estrag0_21"]);
                this.Estrag21_42 = Convert.ToInt32(row["Estrag21_42"]);
                this.Estrag42_63 = Convert.ToInt32(row["Estrag42_63"]);
                this.Estrag63_84 = Convert.ToInt32(row["Estrag63_84"]);
                this.Estrag84_105 = Convert.ToInt32(row["Estrag84_105"]);
                this.Estrag105_126 = Convert.ToInt32(row["Estrag105_126"]);
                this.Estrag126_147 = Convert.ToInt32(row["Estrag126_147"]);
                this.Estrag147_168 = Convert.ToInt32(row["Estrag147_168"]);
                this.Estrag168_189 = Convert.ToInt32(row["Estrag168_189"]);
                this.Estrag189_210 = Convert.ToInt32(row["Estrag189_210"]);
                this.Estrag210 = Convert.ToInt32(row["Estrag210"]);
                this.Estrago = Convert.ToInt32(row["Estrago"]);
                this.F210_Ant = Convert.IsDBNull(row["F210_Ant"]) ? 0 : Convert.ToInt32(row["F210_Ant"]); //Convert.ToInt32(row["F210_Ant"]);
                this.F189_210_Ant = Convert.IsDBNull(row["F189_210_Ant"]) ? 0 : Convert.ToInt32(row["F189_210_Ant"]);
                this.F168_189_Ant = Convert.IsDBNull(row["F168_189_Ant"]) ? 0 : Convert.ToInt32(row["F168_189_Ant"]);
                this.F147_168_Ant = Convert.IsDBNull(row["F147_168_Ant"]) ? 0 : Convert.ToInt32(row["F147_168_Ant"]);
                this.F126_147_Ant = Convert.IsDBNull(row["F126_147_Ant"]) ? 0 : Convert.ToInt32(row["F126_147_Ant"]);
                this.F105_126_Ant = Convert.IsDBNull(row["F105_126_Ant"]) ? 0 : Convert.ToInt32(row["F105_126_Ant"]);
                this.F84_105_Ant = Convert.IsDBNull(row["F84_105_Ant"]) ? 0 : Convert.ToInt32(row["F84_105_Ant"]);
                this.F63_84_Ant = Convert.IsDBNull(row["F63_84_Ant"]) ? 0 : Convert.ToInt32(row["F63_84_Ant"]);
                this.F42_63_Ant = Convert.IsDBNull(row["F42_63_Ant"]) ? 0 : Convert.ToInt32(row["F42_63_Ant"]);
                this.F21_42_Ant = Convert.IsDBNull(row["F21_42_Ant"]) ? 0 : Convert.ToInt32(row["F21_42_Ant"]);
                this.F0_21_Ant = Convert.IsDBNull(row["F0_21_Ant"]) ? 0 : Convert.ToInt32(row["F0_21_Ant"]);

            }
            catch (Exception ex)
            {
                throw;
            }

        }
       
    }


}
