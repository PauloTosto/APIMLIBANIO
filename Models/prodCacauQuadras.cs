using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Core;
using Microsoft.Data.SqlClient;

namespace ApiMLSA10.Models
{

    public class Api_Cacau_Quadras_Extendida
    {
        public Api_Cacau_Quadras Api_Cacau_Quadras { get; set; }
        public IList<ReceitaQuadraCacau> receitaQuadraCacau { get; set; }
        public Api_Cacau_Quadras_Extendida()
        {
            receitaQuadraCacau =  new List<ReceitaQuadraCacau>();
        }
    }



    public class Api_Cacau_Quadras
    {
        public string kind { get; set; }
        public int totalitems { get; set; }
        public PeriodoPesquisado periodo { get; set; }
        public string tipoPeriodo { get; set; }
        public Int16 numeroPeriodo { get; set; }
        public IList<DadosAreaPlantio> areas { get; set; }
        public IList<DadosQuadras> quadras { get; set; }
        public IList<AreaProduzindoPeriodo> areasProd { get; set; }

    }

    public class DadosQuadras
    {
        public int id { get; set; }
        public int ano { get; set; }
        public int anoFrac { get; set; }
        // public DateTime DataE { get; set; }
        // public DateTime DataP { get; set; }
        // public string Safra { get; set; }
        // public string Lote { get; set; }
        public string Setor { get; set; }
        public string Gleba { get; set; }
        public string Quadra { get; set; }
        public Int16 TipoProd { get; set; }
        public Int16 GrupoProd { get; set; }
        public Int16 Filtro { get; set; }
        public double Cxs { get; set; }
        public double TotProd { get; set; }
        public double Previsto { get; set; }
        public double Bulk_kg { get; set; }
        public double Bulk_fino { get; set; }
        public double Bulk_mofo { get; set; }
        public double Fino { get; set; }
        public double Fino_catar { get; set; }
        public double Po { get; set; }
        public double Dalton { get; set; }
        public double Dalton_catar { get; set; }
        public double Po_bulk { get; set; }

        
        // Atenção: A quant em po_bulk quando existir precisará ser subtraida do
        // bulk_kg (porque o sistema não previu a situação de pó como sub-produto de bulk)
    }
    public class PeriodoPesquisado
    {
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
    }
    public class DadosAreaPlantio
    {
        public string Setor { get; set; }
        public string Gleba { get; set; }
        public string Quadra { get; set; }
        public double TotArea { get; set; }
        public Int32 TotPlantio { get; set; }
        public Int32 Novas { get; set; }
        public Int32 Adultas { get; set; }
        public Int16 Filtro { get; set; }
        public Int16 Cluster { get; set; }
        public DadosAreaPlantio()
        {
        }
        public DadosAreaPlantio(SqlDataReader dr)
        {
            try
            {

                this.Setor = dr["Setor"].ToString();
                this.Gleba = dr["gleba"].ToString();
                this.Quadra = dr["Quadra"].ToString();
                this.Adultas = Convert.ToInt32(dr["adultas"]);
                this.TotPlantio = Convert.ToInt32(dr["totplantio"]);
                this.Novas = Convert.ToInt32(dr["novas"]);
                this.TotArea = Convert.ToDouble(dr["totarea"]);
                if (!(Convert.IsDBNull(dr["filtro"])))
                {
                    this.Filtro = Convert.ToInt16(dr["filtro"]);
                }
                if (!(Convert.IsDBNull(dr["cluster"])))
                {
                    this.Cluster = Convert.ToInt16(dr["cluster"]);
                }   

            }
            catch (Exception)
            {
                throw;
            }
        }


    }

    public class AreaProduzindoPeriodo
    {
        public int id { get; set; }
        public int ano { get; set; }
        public int anoFrac { get; set; }
        public string Setor { get; set; }
        public string Quadra { get; set; }
        public Int16 Filtro { get; set; }
    }

    public class ReceitaQuadraCacau
    {
        public string Setor { get; set; }

        public string Quadra { get; set; }
        public string Gleba { get; set; }

        public double Area { get; set; }
        public Int16 Filtro { get; set; }
        public double Cxs { get; set; }
        public double Quant { get; set; }
        public double Valor { get; set; }

        public double Quant_Bulk { get; set; }
        public double Valor_Bulk { get; set; }

        public double Quant_Fino { get; set; }
        public double Valor_Fino { get; set; }

        public double Quant_Dalton { get; set; }
        public double Valor_Dalton { get; set; }

        public double Quant_Po { get; set; }
        public double Valor_Po { get; set; }

        // Atenção: A quant em po_bulk quando existir precisará ser subtraida do
        // bulk_kg (porque o sistema não previu a situação de pó como sub-produto de bulk)
    }




}