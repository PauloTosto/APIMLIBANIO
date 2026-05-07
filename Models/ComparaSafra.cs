using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    public class ComparaSafra
    {
        public IList<DataTable> Tabelas { get; set; }
        public IList<QuadrasDados> dadosQuadras { get; set; }
        public IList<ProducaoEmCurso> producaoEmCursos { get; set; }
        public IList<SetorArea> setorAreas { get; set; }

        public IList<TipoCultura> tipoCulturas { get; set; }

        public IList<Plantio> plantios { get; set; }
        public IList<NovoPlantio> plantiosNovo { get; set; }

        public ComparaSafra()
        {
            dadosQuadras = new List<QuadrasDados>();
            producaoEmCursos = new List<ProducaoEmCurso>();
            setorAreas = new List<SetorArea>();
            tipoCulturas = new List<TipoCultura>();
            plantios = new List<Plantio>();
            plantiosNovo = new List<NovoPlantio>();
            Tabelas = new List<DataTable>();
        }

    }

    public class QuadrasDados
    {
        public string Setor { get; set; }
        public string Safra { get; set; }
        public string Lote { get; set; }
        public string Gleba { get; set; }
        public string Qua { get; set; }

        public DateTime DataP { get; set; }
        public Int16 TipoProd { get; set; }
        public double Quant_Fr { get; set; }
        public double Quant_Ri { get; set; }
        public double Quant_Pa { get; set; }
        public double NQuant { get; set; }
        public double Aprove { get; set; }
        public double Desaprove { get; set; }
        public double Bom { get; set; }
        public double Peq { get; set; }
        public double Po { get; set; }
        public double Mofo { get; set; }
        public Int16 PeriodoN { get; set; }
        public Int16 Filtro { get; set; }

        public QuadrasDados() { }

        public QuadrasDados(SqlDataReader dr)
        {
            try
            {

                this.Setor = dr["SETOR"].ToString();
                this.Gleba = dr["Gleba"].ToString();
                this.Qua = dr["QUA"].ToString();
                this.Safra = dr["Safra"].ToString();
                this.Lote = dr["Lote"].ToString();

                if (!(Convert.IsDBNull(dr["DAtaP"])))
                {
                    this.DataP = Convert.ToDateTime(dr["DataP"]);
                }

                this.TipoProd = Convert.ToInt16(dr["TipoProd"]);

                this.Quant_Fr = Convert.ToDouble(dr["Quant_Fr"]);
                this.Quant_Ri = Convert.ToDouble(dr["Quant_Ri"]);
                this.Quant_Pa = Convert.ToDouble(dr["Quant_Pa"]);
                this.NQuant = Convert.ToDouble(dr["NQuant"]);
                this.Aprove = Convert.ToDouble(dr["Aprove"]);
                this.Desaprove = Convert.ToDouble(dr["Desaprove"]);
                this.Bom = Convert.ToDouble(dr["Bom"]);
                this.Peq = Convert.ToDouble(dr["Peq"]);
                this.Po = Convert.ToDouble(dr["Po"]);
                this.Mofo = Convert.ToDouble(dr["Mofo"]);
                this.PeriodoN = Convert.ToInt16(dr["PeriodoN"]);
                this.Filtro = Convert.ToInt16(dr["Filtro"]);

            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }

    public class ProducaoEmCurso
    {
        public string Setor { get; set; }
        public string Qua { get; set; }
        public DateTime DataP { get; set; }
        public double TotProdVir { get; set; }
        public double TotProdVir_FINO { get; set; }
        public double TotProdVir_Dalton { get; set; }
        public Int16 Filtro { get; set; }

        public ProducaoEmCurso() { }

        public ProducaoEmCurso(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["SETOR"].ToString();
                this.Qua = dr["QUA"].ToString();
                if (!(Convert.IsDBNull(dr["DATAP"])))
                    this.DataP = Convert.ToDateTime(dr["DATAP"]);
                if (!(Convert.IsDBNull(dr["TotProdVir"])))
                    this.TotProdVir = Convert.ToDouble(dr["TotProdVir"]);
                if (!(Convert.IsDBNull(dr["TotProdVir_FINO"])))
                    this.TotProdVir_FINO = Convert.ToDouble(dr["TotProdVir_FINO"]);
                if (!(Convert.IsDBNull(dr["TotProdVir_Dalton"])))
                    this.TotProdVir_Dalton = Convert.ToDouble(dr["TotProdVir_Dalton"]);
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }

        }


    }
    public class SetorArea
    {
        public string Setor { get; set; }
        public string Quadra { get; set; }
        public double TotArea { get; set; }
        public Int16 Filtro { get; set; }

        public SetorArea() { }

        public SetorArea(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["SETOR"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["TotArea"])))
                { this.TotArea = Convert.ToDouble(dr["TotArea"]); }
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
    public class TipoCultura
    {
        public string Cultura { get; set; }
        public string Variedade { get; set; }
        public string Cult_Desc { get; set; }
        public string Var_Desc { get; set; }
        public Int16 Inicio_Pro { get; set; }
        public string Clonal { get; set; }
        public TipoCultura() { }
        public TipoCultura(SqlDataReader dr)
        {
            try
            {
                this.Cultura = dr["Cultura"].ToString();
                this.Variedade = dr["Variedade"].ToString();
                this.Cult_Desc = dr["Cult_Desc"].ToString();
                this.Var_Desc = dr["Var_Desc"].ToString();
                if (!(Convert.IsDBNull(dr["Inicio_Pro"])))
                    this.Inicio_Pro = Convert.ToInt16(dr["Inicio_Pro"]);
                this.Clonal = dr["Clonal"].ToString();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }


    public class Plantio
    {
        public string Qua { get; set; }
        public string Cultura { get; set; }
        public string Variedade { get; set; }

        public DateTime Data_plant { get; set; }

        public double TotPlantio { get; set; }

        public Int16 Filtro { get; set; }
        public Plantio() { }
        public Plantio(SqlDataReader dr)
        {
            try
            {

                this.Qua = dr["QUA"].ToString();
                this.Cultura = dr["Cultura"].ToString();
                this.Variedade = dr["Variedade"].ToString();
                if (!(Convert.IsDBNull(dr["Data_plant"])))
                {
                    this.Data_plant = Convert.ToDateTime(dr["Data_plant"]);
                }
                if (dr["TIPOMOV"].ToString() == "E")
                {
                    this.TotPlantio = Convert.ToDouble(dr["TotPlantio"]);
                }
                else
                {
                    this.TotPlantio = Convert.ToDouble(dr["TotPlantio"]) * -1;
                }
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }


    public class NovoPlantio
    {
        public string Quadra { get; set; }

        public double TotArea { get; set; }
        public double TotPlantio { get; set; }

        public double Novas { get; set; }
        public double Adultas { get; set; }

        public Int16 Filtro { get; set; }
        public NovoPlantio() { }
        public NovoPlantio(SqlDataReader dr)
        {
            try
            {

                this.Quadra = dr["QUADRA"].ToString();
                this.TotPlantio = Convert.ToDouble(dr["TotPlantio"]);
                this.TotArea = Convert.ToDouble(dr["TotArea"]);
                this.Novas = Convert.ToDouble(dr["Novas"]);
                this.Adultas = Convert.ToDouble(dr["Adultas"]);

                this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }




    // COMPARASAFRA BROWSE

    /// MODELO DAS EXIBIÇOES
    /// 

    public class CacauSafraBrowse
    {
        public string Setor { get; set; } //2
        public string Gleba { get; set; } //4
        public string Quadra { get; set; } //3

        public Int16 Tipo { get; set; }

        public string Descricao { get; set; } //3
        public double Area { get; set; }

        public double Plantas { get; set; }

        public double Novas { get; set; }

        public double ProdVir { get; set; }

        public double ProdVir_Fino { get; set; }

        public double ProdVir_Dalton { get; set; }

        public double Adultas { get; set; }

        public IList<QuantPeriodo> quantPeriodos { get; set; }

        public double QuantNovo { get; set; }
        public IList<ProdutividadePeriodo> produtividadePeriodos { get; set; }

        public Int16 Filtro { get; set; }

        public double ProdutivNovo { get; set; }

        public double ProdPlantNovo { get; set; }

        public CacauSafraBrowse()
        {
            quantPeriodos = new List<QuantPeriodo>();

            produtividadePeriodos = new List<ProdutividadePeriodo>();
        }
        public CacauSafraBrowse(int nperiodo)
        {
            quantPeriodos = new List<QuantPeriodo>();
            for (int i = 0; i < nperiodo; i++)
            {
                QuantPeriodo obj = new QuantPeriodo(i);
                quantPeriodos.Add(obj);

            }
            produtividadePeriodos = new List<ProdutividadePeriodo>();
            for (int i = 0; i < nperiodo; i++)
            {
                ProdutividadePeriodo obj = new ProdutividadePeriodo(i);
                produtividadePeriodos.Add(obj);

            }



        }

    }



    public class QuantPeriodo
    {
        // public IList<double> quantPeriodos { get; set; }
        public double Quant { get; set; }
        public int Periodo { get; set; }
        public QuantPeriodo(int nperiodo)
        {
            /* quantPeriodos = new List<double>();
             for (int i = 0; i < nperiodo; i++)
             {
                 quantPeriodos.Add(0);
             }*/
            Periodo = nperiodo;
        }
    }

    public class ProdutividadePeriodo
    {
        public double Produtiv { get; set; }
        public double ProdPlant { get; set; }
        public int PosSetor { get; set; }
        public int PosGeral { get; set; }
        public int Periodo { get; set; }
        public ProdutividadePeriodo(int nperiodo)
        {
            Periodo = nperiodo;
            Produtiv = 0;
            ProdPlant = 0;
            PosSetor = 0;
            PosGeral = 0;
            Periodo = nperiodo;

        }


    }


}
