using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA2021.Models
{
    public class ColetaDadosPrevSafra
    {
        public List<ColetaDados> coletaDados { get; set; }
        
        // listas para a comparação entre dois periodos de coleta
        // dados da coleta anterior
         public ColetaCamparadaAnterior coletaCamparadaAnterior { get; set; }
        public ColetaDadosPrevSafra()
        {
            coletaDados = new List<ColetaDados>();
            
            coletaCamparadaAnterior = new ColetaCamparadaAnterior();
        }
    }

    public class ColetaCamparadaAnterior
    {
        public List<DadosProducaoSetorGrupo> dadosProducaoSetorGrupo { get; set; }
        public List<ColetaDadosMatriz> coletaDadosMatriz { get; set; }
        public List<ColetaDadosDireto> coletaDadosDireto { get; set; }

        public List<ColetaDadosMatrizFora> coletaDadosMatrizFora { get; set; }

        public ColetaCamparadaAnterior()
        {
            dadosProducaoSetorGrupo = new List<DadosProducaoSetorGrupo>();
            coletaDadosMatriz = new List<ColetaDadosMatriz>();
            coletaDadosDireto = new List<ColetaDadosDireto>();
            coletaDadosMatrizFora = new List<ColetaDadosMatrizFora>();

        }

    }



    public class DadosProducaoSetorGrupo
    {
        public Int32 Id { get; set; }
        public Int32 Periodo { get; set; }

        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public string Setor { get; set; }
        public Int32 Grupo { get; set; }
        public double Kilos { get; set; }

        public DadosProducaoSetorGrupo(SqlDataReader row)
        {
            try
            {
                this.Id = 0;
                this.Setor = row["SETOR"].ToString();
                this.Inicio = Convert.ToDateTime(row["Inicio"]);
                this.Fim = Convert.ToDateTime(row["Fim"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);
                this.Setor = this.Setor.Trim() == "1" ? " 2" : this.Setor;
                this.Periodo = Convert.ToInt32(row["Periodo"]);
                this.Kilos = Convert.ToDouble(row["Kilos"]);
            }
            catch (Exception E)
            {

                throw;
            }
        }
    }
    public class ColetaDados
    {
        public Int32 Id { get; set; }
        public Int32 Coleta { get; set; }
        public DateTime DtaColeta { get; set; }
        public Int32 Quadra { get; set; }
        public Int32 Grupo { get; set; }
        public string Setor { get; set; }
        public double Bil21 { get; set; }
        public double Peq42 { get; set; }
        public double Med63 { get; set; }
        public double Med84 { get; set; }
        public double Med105 { get; set; }
        public double Adu126 { get; set; }
        public double Adu147 { get; set; }
        public double Adu168 { get; set; }
        public double Maduros { get; set; }
        public double Tot_colhidos { get; set; }
        public double EstragBil21 { get; set; }
        public double EstragPeq42 { get; set; }
        public double EstragMed63 { get; set; }
        public double EstragMed84 { get; set; }
        public double EstragMed105 { get; set; }
        public double EstragAdu126 { get; set; }
        public double EstragAdu147 { get; set; }
        public double EstragAdu168 { get; set; }
        public double EstragMaduros { get; set; }

        public double PerdaBil21 { get; set; }
        public double PerdaPeq42 { get; set; }
        public double PerdaMed63 { get; set; }
        public double PerdaMed84 { get; set; }
        public double PerdaMed105 { get; set; }
        public double PerdaAdu126 { get; set; }
        public double PerdaAdu147 { get; set; }
        public double PerdaAdu168 { get; set; }
        public double PerdaMaduros { get; set; }

        public double PecoBil21 { get; set; }
        public double PecoPeq42 { get; set; }
        public double PecoMed63 { get; set; }
        public double PecoMed84 { get; set; }

        public double VasBil21 { get; set; }
        public double VasMed63 { get; set; }
        public double VasMed84 { get; set; }
        public double VasMed105 { get; set; }
        public double VasAdu126 { get; set; }
        public double VasAdu147 { get; set; }
        public double VasAdu168 { get; set; }
        public double VasMaduros { get; set; }

        public double RatMed63 { get; set; }
        public double RatMed84 { get; set; }
        public double RatMed105 { get; set; }
        public double RatAdu126 { get; set; }
        public double RatAdu147 { get; set; }
        public double RatAdu168 { get; set; }
        public double RatMaduros { get; set; }

        public double PodMed63 { get; set; }
        public double PodMed84 { get; set; }
        public double PodMed105 { get; set; }
        public double PodAdu126 { get; set; }
        public double PodAdu147 { get; set; }
        public double PodAdu168 { get; set; }
        public double PodMaduros { get; set; }

        public double ColhidoMaduro { get; set; }
        public double C147_168 { get; set; }
        public double C126_147 { get; set; }
        public double C105_126 { get; set; }
        public double C84_105 { get; set; }
        public double C84Menos { get; set; }

        public ColetaDados(SqlDataReader row)
        {

            try
            {
                this.Id = 0;
                this.Quadra = Convert.ToInt32(row["QUADRA"]);
                this.Setor = row["SETOR"].ToString();
                this.DtaColeta = Convert.ToDateTime(row["DtaColeta"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);
                this.Coleta = Convert.ToInt32(row["Coleta"]);
                
                
                this.Setor = this.Setor.Trim() == "1" ? " 2" : this.Setor;
                this.Med84 = Convert.ToDouble(row["Med84"]);
                this.Med63 = Convert.ToDouble(row["Med63"]);
                this.Med105 = Convert.ToDouble(row["Med105"]);
                this.Adu126 = Convert.ToDouble(row["Adu126"]);
                this.Adu147 = Convert.ToDouble(row["Adu147"]);
                this.Adu168 = Convert.ToDouble(row["Adu168"]);
                this.Bil21 = Convert.ToDouble(row["Bil21"]);
                this.Peq42 = Convert.ToDouble(row["Peq42"]);
                this.Maduros = Convert.ToDouble(row["Maduros"]);
                this.Tot_colhidos = Convert.ToDouble(row["Tot_colhidos"]);

                this.EstragMed84 = Convert.ToDouble(row["EstragMed84"]);
                this.EstragMed63 = Convert.ToDouble(row["EstragMed63"]);
                this.EstragMed105 = Convert.ToDouble(row["EstragMed105"]);
                this.EstragAdu126 = Convert.ToDouble(row["EstragAdu126"]);
                this.EstragAdu147 = Convert.ToDouble(row["EstragAdu147"]);
                this.EstragAdu168 = Convert.ToDouble(row["EstragAdu168"]);
                this.EstragBil21 = Convert.ToDouble(row["EstragBil21"]);
                this.EstragPeq42 = Convert.ToDouble(row["EstragPeq42"]);
                this.EstragMaduros = Convert.ToDouble(row["EstragMaduros"]);

                this.PerdaMed84 = Convert.ToDouble(row["PerdaMed84"]);
                this.PerdaMed63 = Convert.ToDouble(row["PerdaMed63"]);
                this.PerdaMed105 = Convert.ToDouble(row["PerdaMed105"]);
                this.PerdaAdu126 = Convert.ToDouble(row["PerdaAdu126"]);
                this.PerdaAdu147 = Convert.ToDouble(row["PerdaAdu147"]);
                this.PerdaAdu168 = Convert.ToDouble(row["PerdaAdu168"]);
                this.PerdaBil21 = Convert.ToDouble(row["PerdaBil21"]);
                this.PerdaPeq42 = Convert.ToDouble(row["PerdaPeq42"]);
                this.PerdaMaduros = Convert.ToDouble(row["PerdaMaduros"]);

                this.PecoBil21 = Convert.ToDouble(row["PecoBil21"]);
                this.PecoPeq42 = Convert.ToDouble(row["PecoPeq42"]);
                this.PecoMed63 = Convert.ToDouble(row["PecoMed63"]);
                try
                {
                    this.PecoMed84 = Convert.ToDouble(row["PecoMed84"]);
                }
                catch (Exception)
                {
                }

                this.RatMed84 = Convert.ToDouble(row["RatMed84"]);
                this.RatMed63 = Convert.ToDouble(row["RatMed63"]);
                this.RatMed105 = Convert.ToDouble(row["RatMed105"]);
                this.RatAdu126 = Convert.ToDouble(row["RatAdu126"]);
                this.RatAdu147 = Convert.ToDouble(row["RatAdu147"]);
                this.RatAdu168 = Convert.ToDouble(row["RatAdu168"]);
                this.RatMaduros = Convert.ToDouble(row["RatMaduros"]);

                this.PodMed84 = Convert.ToDouble(row["PodMed84"]);
                this.PodMed63 = Convert.ToDouble(row["PodMed63"]);
                this.PodMed105 = Convert.ToDouble(row["PodMed105"]);
                this.PodAdu126 = Convert.ToDouble(row["PodAdu126"]);
                this.PodAdu147 = Convert.ToDouble(row["PodAdu147"]);
                this.PodAdu168 = Convert.ToDouble(row["PodAdu168"]);
                this.PodMaduros = Convert.ToDouble(row["PodMaduros"]);


                this.VasMed84 = Convert.ToDouble(row["VasMed84"]);
                this.VasMed63 = Convert.ToDouble(row["VasMed63"]);
                this.VasMed105 = Convert.ToDouble(row["VasMed105"]);
                this.VasAdu126 = Convert.ToDouble(row["VasAdu126"]);
                this.VasAdu147 = Convert.ToDouble(row["VasAdu147"]);
                this.VasAdu168 = Convert.ToDouble(row["VasAdu168"]);
                this.VasBil21 = Convert.ToDouble(row["VasBil21"]);
                this.VasMaduros = Convert.ToDouble(row["VasMaduros"]);

                this.ColhidoMaduro = Convert.ToDouble(row["ColhidoMaduro"]);
                this.C147_168 = Convert.ToDouble(row["C147_168"]);
                this.C126_147 = Convert.ToDouble(row["C126_147"]);
                this.C105_126 = Convert.ToDouble(row["C105_126"]);
                this.C84_105 = Convert.ToDouble(row["C84_105"]);
                this.C84Menos = Convert.ToDouble(row["C84Menos"]);
            }
            catch (Exception E)
            {

                throw;
            }
        }
    }
    public class ColetaDadosMatriz
    {
        public Int32 Id { get; set; }
        
        
        public string Setor { get; set; }
        public Int32 Grupo { get; set; }
        public Int32 Estagio { get; set; }
        public Int32 Periodo { get; set; }
        public DateTime DtaColeta { get; set; }
        public double Frutos { get; set; }
        public double Vas { get; set; }
        public double Peco { get; set; }
        public double Perda { get; set; }
        public double Rato { get; set; }
        public double Podre { get; set; }
        public double Colhido { get; set; }
        public double C210 { get; set; }
        public double C189_210 { get; set; }
        public double C168_189 { get; set; }
        public double C147_168 { get; set; }
        public double C126_147 { get; set; }
        public double C105_126 { get; set; }
        public double C84_105 { get; set; }
        public double C84Menos { get; set; }

        public ColetaDadosMatriz(SqlDataReader row)
        {

            try
            {
                this.Id = 0;
                this.Setor = row["SETOR"].ToString();
                this.DtaColeta = Convert.ToDateTime(row["DtaColeta"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);
                this.Estagio = Convert.ToInt32(row["Estagio"]);
                this.Periodo = Convert.ToInt32(row["Periodo"]);

                this.Setor = this.Setor.Trim() == "1" ? " 2" : this.Setor;
                this.Frutos = Convert.ToDouble(row["Frutos"]);
                this.Vas = Convert.ToDouble(row["Vas"]);
                this.Peco = Convert.ToDouble(row["Peco"]);
                this.Perda = Convert.ToDouble(row["Perda"]);
                this.Rato = Convert.ToDouble(row["Rato"]);
                this.Podre = Convert.ToDouble(row["Podre"]);
                this.Colhido = Convert.ToDouble(row["Colhido"]);
                this.C210 = Convert.ToDouble(row["C210"]);
                this.C189_210 = Convert.ToDouble(row["C189_210"]);
                this.C168_189 = Convert.ToDouble(row["C168_189"]);
                this.C147_168 = Convert.ToDouble(row["C147_168"]);
                this.C126_147 = Convert.ToDouble(row["C126_147"]);
                this.C105_126 = Convert.ToDouble(row["C105_126"]);
                this.C84_105 = Convert.ToDouble(row["C84_105"]);
                this.C84Menos = Convert.ToDouble(row["C84Menos"]);
            }
            catch (Exception E)
            {

                throw;
            }
        }
    }
    public class ColetaDadosDireto
    {
        // coletados dentro do periodo
        public Int32 Id { get; set; }
        public DateTime DtaColeta { get; set; }
        public string Setor { get; set; }
        public Int32 Grupo { get; set; }
        public double Colhido { get; set; }
        public double C210 { get; set; }
        public double C189_210 { get; set; }
        public double C168_189 { get; set; }
        public double C147_168 { get; set; }
        public double C126_147 { get; set; }
        public double C105_126 { get; set; }
        public double C84_105 { get; set; }
        public double C84Menos { get; set; }

        public ColetaDadosDireto(SqlDataReader row)
        {
            try
            {
                this.Id = 0;
                this.Setor = row["SETOR"].ToString();
                this.DtaColeta = Convert.ToDateTime(row["DtaColeta"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);

                this.Setor = this.Setor.Trim() == "1" ? " 2" : this.Setor;
                this.Colhido = Convert.ToDouble(row["Colhido"]);
                this.C210 = Convert.ToDouble(row["C210"]);
                this.C189_210 = Convert.ToDouble(row["C189_210"]);
                this.C168_189 = Convert.ToDouble(row["C168_189"]);
                this.C147_168 = Convert.ToDouble(row["C147_168"]);
                this.C126_147 = Convert.ToDouble(row["C126_147"]);
                this.C105_126 = Convert.ToDouble(row["C105_126"]);
                this.C84_105 = Convert.ToDouble(row["C84_105"]);
                this.C84Menos = Convert.ToDouble(row["C84Menos"]);
            }
            catch (Exception E)
            {

                throw;
            }
        }
    }

    public class ColetaDadosMatrizFora
    {
        // dados da frutificação anterior colhidos (dentro do intervalo de tempo estudado)
        //  e 
        // (bilros que apareceram posteiormente ao inicio do periodo estudado e foram colhidos ainda antes do fim do periodo estudado) 

        public Int32 Id { get; set; }
        public string Setor { get; set; }
        public Int32 Grupo { get; set; }
        public Int32 Estagio { get; set; }
        public Int32 Periodo { get; set; }
        public DateTime DtaColeta { get; set; }
        public double C210 { get; set; }
        public double C189_210 { get; set; }
        public double C168_189 { get; set; }
        public double C147_168 { get; set; }
        public double C126_147 { get; set; }
        public double C105_126 { get; set; }
        public double C84_105 { get; set; }
        public double C84Menos { get; set; }

        public ColetaDadosMatrizFora(SqlDataReader row)
        {
            try
            {
                this.Id = 0;
                this.Setor = row["SETOR"].ToString();
                this.DtaColeta = Convert.ToDateTime(row["DtaColeta"]);
                this.Grupo = Convert.ToInt32(row["Grupo"]);
                this.Estagio = Convert.ToInt32(row["Estagio"]);
                this.Periodo = Convert.ToInt32(row["Periodo"]);

                this.Setor = this.Setor.Trim() == "1" ? " 2" : this.Setor;
                
                this.C210 = Convert.ToDouble(row["C210"]);
                this.C189_210 = Convert.ToDouble(row["C189_210"]);
                this.C168_189 = Convert.ToDouble(row["C168_189"]);
                this.C147_168 = Convert.ToDouble(row["C147_168"]);
                this.C126_147 = Convert.ToDouble(row["C126_147"]);
                this.C105_126 = Convert.ToDouble(row["C105_126"]);
                this.C84_105 = Convert.ToDouble(row["C84_105"]);
                this.C84Menos = Convert.ToDouble(row["C84Menos"]);
            }
            catch (Exception E)
            {

                throw;
            }
        }
    }




}
