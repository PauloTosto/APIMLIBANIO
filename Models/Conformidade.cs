using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    public class Conformidade
    {
        public List<GrpSolteiros> grpColheitaSolteiros { get; set; }
        public List<DetailGrpSolteiros> detailGrpColheitas { get; set; }
        public List<CaixasDescasadas> caixasDescasadas { get; set; }

        public List<GrpSolteiros> grpInsumosSolteiros { get; set; }
        public List<DetailGrpSolteiros> detailGrpInsumos { get; set; }
        public List<InsumosDescasados> insumosDescasados { get; set; }

        public List<InsumosDescasados> insumosNaoDefinidos { get; set; }

        public Conformidade(){
            this.grpColheitaSolteiros = new List<GrpSolteiros>();
            this.detailGrpColheitas = new List<DetailGrpSolteiros>();
            this.caixasDescasadas = new List<CaixasDescasadas>();
            this.grpInsumosSolteiros = new List<GrpSolteiros>();
            this.detailGrpInsumos = new List<DetailGrpSolteiros>();
            this.insumosDescasados = new List<InsumosDescasados>();
            this.insumosNaoDefinidos = new List<InsumosDescasados>();
        }
    }
    public class GrpSolteiros
    {
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public DateTime Inicio_Grp { get; set; }
        public DateTime Fim_Grp { get; set; }
        public string TipoDesc { get; set; }
        public GrpSolteiros()
        { }
        public GrpSolteiros(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["Inicio_Grp"])))
                {
                    this.Inicio_Grp = Convert.ToDateTime(dr["Inicio_Grp"]);
                }
                if (!(Convert.IsDBNull(dr["fim_Grp"])))
                {
                    this.Fim_Grp = Convert.ToDateTime(dr["fim_Grp"]);
                }
                this.TipoDesc = dr["TipoDesc"].ToString();
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }

    public class DetailGrpSolteiros
    {
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public DateTime InicioPonto { get; set; }
        public DateTime FimPonto { get; set; }
        public string Trab { get; set; }
        public string Ok { get; set; }
        public string CodSer { get; set; }
        public string Servico { get; set; }
        public double HEfetivas { get; set; }
        public double HPagas { get; set; }
        public string Modelo { get; set; }
        public DetailGrpSolteiros()
        { }
        public DetailGrpSolteiros(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["InicioPonto"])))
                {
                    this.InicioPonto = Convert.ToDateTime(dr["InicioPonto"]);
                }
                if (!(Convert.IsDBNull(dr["FimPonto"])))
                {
                    this.FimPonto = Convert.ToDateTime(dr["FimPonto"]);
                }
                this.Trab = dr["Trab"].ToString();
                this.Ok = dr["Ok"].ToString();
                this.CodSer = dr["CodSer"].ToString();
                this.Servico = dr["Servico"].ToString();
                this.HEfetivas = Convert.ToDouble(dr["HEfetivas"]);
                this.HPagas = Convert.ToDouble(dr["HPagas"]);
                this.Modelo = dr["Modelo"].ToString();
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
    public class CaixasDescasadas
    {
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public string Lote { get; set; }
        public string Safra { get; set; }
        public string Setor { get; set; }
        public DateTime DataCampo { get; set; }
        public double Caixas { get; set; }
        public int TipoProd { get; set; }
        public CaixasDescasadas()
        { }
        public CaixasDescasadas(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["Setor"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                this.Lote = dr["Lote"].ToString();
                this.Safra = dr["safra"].ToString();

                if (!(Convert.IsDBNull(dr["DataCampo"])))
                {
                    this.DataCampo = Convert.ToDateTime(dr["DataCampo"]);
                }
                this.Caixas = Convert.ToDouble(dr["Caixas"]);
                this.TipoProd = Convert.ToInt32(dr["TipoProd"]);
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
    // INSUMOS DESCASADOS (SOLTEIROS)
    public class InsumosDescasados
    {
        public string Setor { get; set; }
        public string Gleba { get; set; }
        public string Quadra { get; set; }
        public string Deposito { get; set; }
        public string  Cod { get; set; }
        public string NomeProduto { get; set; }
        public string CodSer { get; set; }
        public string ServDescri { get; set; }
        public string Unid { get; set; }

        public string TipoDesc { get; set; }
        public int Tipo { get; set; }



        public DateTime Data { get; set; }
        public double Quant { get; set; }
        public double PUnit { get; set; }
        public double Valor { get; set; }
        public InsumosDescasados()    { }
        public InsumosDescasados(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["Setor"].ToString();
                this.Gleba = dr["Gleba"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                this.Deposito = dr["Deposito"].ToString();
                this.Cod = dr["Cod"].ToString();

                this.NomeProduto = dr["NomeProduto"].ToString();
                this.CodSer = dr["CodSer"].ToString();
                this.ServDescri = dr["ServDescri"].ToString();
                this.Unid = dr["Unid"].ToString();
                this.TipoDesc = dr["TipoDesc"].ToString();
                this.Tipo = Convert.ToInt32(dr["Tipo"]);


                if (!(Convert.IsDBNull(dr["Data"])))
                {
                    this.Data = Convert.ToDateTime(dr["Data"]);
                }
                this.Quant = Convert.ToDouble(dr["Quant"]);
                this.PUnit = Convert.ToDouble(dr["PUnit"]);
                this.Valor = Convert.ToDouble(dr["Valor"]);
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }


}
