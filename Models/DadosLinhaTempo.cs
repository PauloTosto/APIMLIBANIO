using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace ApiMLSA10.Models
{
    public class DadosLinhaTempo
    {
        public List<Servicos> ServicosCadastro { get; set; }
        public List<Modelos> ModelosCadastro { get; set; }
        public List<ServPadrao> ServPadCadastro { get; set; }
        public List<SetoresCadastro> SetoresCadastro { get; set; }
        public List<QuadrasAreas> QuadrasAreas { get; set; }
        public List<DadosDetalhes> FolhaDetalheTrabCodSer { get; set; }
        public List<DadosAgrupados> FolhaGeral { get; set; }
        public List<InsumosUsados>   InsumosUsados { get; set; }
        public List<CadastroInsumos> InsumosCadastro { get; set; }
        public List<DadosProducao> ColheitaProduto { get; set; }
        public List<TarefaProduto> TarefaProdutos { get; set; }
        public DadosLinhaTempo()
        {
            ServicosCadastro = new List<Servicos>();
            ModelosCadastro = new List<Modelos>();
            ServPadCadastro = new List<ServPadrao>();
            SetoresCadastro = new List<SetoresCadastro>();
            QuadrasAreas = new List<QuadrasAreas>();
            FolhaDetalheTrabCodSer = new List<DadosDetalhes>();
            FolhaGeral = new List<DadosAgrupados>();
        ///    InsumosFolha = new List<DadosAgrupados>();
            InsumosUsados = new List<InsumosUsados>();
            InsumosCadastro = new List<CadastroInsumos>();
          //  ColheitaFolha = new List<DadosAgrupados>();
            ColheitaProduto = new List<DadosProducao>();
            TarefaProdutos = new List<TarefaProduto>();
        }


    }

    public class DadosProducao
    {  // grupo por trabalhador e codser (se quisermos detalhe
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public string Safra { get; set; }
        public string Lote { get; set; }

        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public int Filtro { get; set; }
        public double Totcx { get; set; }
        public double cxsBulk { get; set; }
        public double cxsFino { get; set; }
        public double cxsDalton { get; set; }
        public double kg_Cacau { get; set; }
        public double KgEmProcesso { get; set; }
        public DadosProducao()
        { }
        public DadosProducao(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
               
                if (!(Convert.IsDBNull(dr["INICIO"])))
                {
                    this.Inicio = Convert.ToDateTime(dr["INICIO"]);
                }
                if (!(Convert.IsDBNull(dr["FIM"])))
                {
                    this.Fim = Convert.ToDateTime(dr["FIM"]);
                }
                if (!(Convert.IsDBNull(dr["FILTRO"])))
                {
                    this.Filtro = Convert.ToInt32(dr["Filtro"]);
                }
                if (!(Convert.IsDBNull(dr["cxsBulk"])))
                    this.cxsBulk = Convert.ToDouble(dr["cxsBulk"]);
                if (!(Convert.IsDBNull(dr["cxsFino"])))
                    this.cxsFino = Convert.ToDouble(dr["cxsFino"]);
                if (!(Convert.IsDBNull(dr["kg_Cacau"])))
                    this.kg_Cacau = Convert.ToDouble(dr["kg_Cacau"]);
                if (!(Convert.IsDBNull(dr["KgEmProcesso"])))
                    this.KgEmProcesso = Convert.ToDouble(dr["KgEmProcesso"]);
            }
            catch (Exception) {throw;
            }
        }

    }

    // Link Tarefa x SETOR.SAFRA.LOTE    1 para 2
    public class TarefaProduto
    {  
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public string Safra { get; set; }
        public string Lote { get; set; }

        public TarefaProduto()
        { }
        public TarefaProduto(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                this.Safra = dr["SAFRA"].ToString();
                this.Lote = dr["LOTE"].ToString();

            }
            catch (Exception)
            {
                throw;
            }
        }

    }


    public class CadastroInsumos
    {
        public string Cod { get; set; }
        public string Descri { get; set; }
        public string Unid { get; set; }
        public CadastroInsumos() { }
        public CadastroInsumos(SqlDataReader dr)
        {
            try
            {
                this.Cod = dr["Cod"].ToString();
                this.Descri = dr["Descri"].ToString();
                this.Unid = dr["Unid"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
        public class InsumosUsados
    {  // grupo por trabalhador e codser (se quisermos detalhe
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public int Tipo { get; set; }
        public string Cod { get; set; } // codigo do material
        public double Quant { get; set; }
        public double Valor { get; set; }
        public double ValorDolar { get; set; }
        public double I_Quant { get; set; }
        public double I_Valor { get; set; }
        public double I_ValorDolar { get; set; }

        public int Filtro { get; set; }

        public DateTime DataMovEst { get; set; }

        public InsumosUsados() { }
        public InsumosUsados(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["INICIO"])))
                {
                    this.Inicio = Convert.ToDateTime(dr["INICIO"]);
                }
                if (!(Convert.IsDBNull(dr["FIM"])))
                {
                    this.Fim = Convert.ToDateTime(dr["FIM"]);
                }

                if (!(Convert.IsDBNull(dr["DATAMOVEST"])))
                {
                    this.DataMovEst = Convert.ToDateTime(dr["DATAMOVEST"]);
                }


                this.Tipo = Convert.ToInt32(dr["Tipo"]);
                if (!(Convert.IsDBNull(dr["COD"])))
                {
                    this.Cod = dr["COD"].ToString();
                }

                if (!(Convert.IsDBNull(dr["QUANT"])))
                {
                    this.Quant = Convert.ToDouble(dr["Quant"]);
                }
                if (!(Convert.IsDBNull(dr["VALOR"])))
                {
                    this.Valor = Convert.ToDouble(dr["Valor"]);
                }
                if (!(Convert.IsDBNull(dr["FILTRO"])))
                {
                    this.Filtro = Convert.ToInt32(dr["Filtro"]);
                }

            }
            catch (Exception)
            {
                throw;
            }
            try
            {
                if (!(Convert.IsDBNull(dr["I_QUANT"])))
                {
                    this.I_Quant = Convert.ToDouble(dr["I_Quant"]);
                }
                if (!(Convert.IsDBNull(dr["I_VALOR"])))
                {
                    this.I_Valor = Convert.ToDouble(dr["I_Valor"]);
                }
                
            }
            catch (Exception)
            {

            }
            try
            {
                if (!(Convert.IsDBNull(dr["VALORDOLAR"])))
                {
                    this.ValorDolar = Convert.ToDouble(dr["ValorDOLAR"]);
                }
                if (!(Convert.IsDBNull(dr["I_VALORDOLAR"])))
                {
                    this.I_ValorDolar = Convert.ToDouble(dr["I_ValorDolar"]);
                }
            }
            catch (Exception)
            {

                
            }



        }

    }


    public class DadosDetalhes
    {  // grupo por trabalhador e codser (se quisermos detalhe
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public string NumMod { get; set; }
        public string CodSer { get; set; }
        public string Trab { get; set; }
        public int Tipo { get; set; }
        public double HEfetiva { get; set; }
        public double HPagas { get; set; }
        public double Salarios { get; set; }
        public double SalariosDolar { get; set; }
        public int Filtro { get; set; }
        public DadosDetalhes() { }
        public DadosDetalhes(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["INICIO"])))
                {
                    this.Inicio = Convert.ToDateTime(dr["INICIO"]);
                }
                if (!(Convert.IsDBNull(dr["FIM"])))
                {
                    this.Fim = Convert.ToDateTime(dr["FIM"]);
                }
                if (!(Convert.IsDBNull(dr["Tipo"])))
                    this.Tipo = Convert.ToInt32(dr["Tipo"]);
                this.CodSer = dr["CODSER"].ToString();
                this.NumMod = dr["NUMMOD"].ToString();
                this.Trab = dr["Trab"].ToString();
                if (!(Convert.IsDBNull(dr["Hefetiva"])))
                {
                    this.HEfetiva = Convert.ToDouble(dr["Hefetiva"]);
                }
                if (!(Convert.IsDBNull(dr["HPagas"])))
                    this.HPagas = Convert.ToDouble(dr["HPagas"]);
                if (!(Convert.IsDBNull(dr["Salarios"])))
                    this.Salarios = Convert.ToDouble(dr["Salarios"]);
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt32(dr["Filtro"]);
                
            }
            catch (Exception e)
            {
                throw;
            }
            try
            {
                if (!(Convert.IsDBNull(dr["SalariosDolar"])))
                    this.SalariosDolar = Convert.ToDouble(dr["SalariosDolar"]);

            }
            catch (Exception)
            {

                
            }


        }

    }

    public class DadosAgrupados
    {  
        public int GrupoTar { get; set; }
        public string Setor { get; set; }
        public string Centro { get; set; }
        public string Quadra { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public int Tipo { get; set; }
        public double HEfetiva { get; set; }
        public double HPagas { get; set; }
        public double Salarios { get; set; }
        public double SalariosDolar { get; set; }
        public double I_HEfetiva { get; set; }
        public double I_HPagas { get; set; }
        public double I_Salarios { get; set; }
        public double I_SalariosDolar { get; set; }

        public int Filtro { get; set; }
        public DadosAgrupados() { }
        public DadosAgrupados(SqlDataReader dr)
        {
            try
            {
                this.GrupoTar = Convert.ToInt32(dr["GrupoTar"]);
                this.Setor = dr["SETOR"].ToString();
                this.Centro = dr["CENTRO"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["INICIO"])))
                {
                    this.Inicio = Convert.ToDateTime(dr["INICIO"]);
                }
                if (!(Convert.IsDBNull(dr["FIM"])))
                {
                    this.Fim = Convert.ToDateTime(dr["FIM"]);
                }
                if (!(Convert.IsDBNull(dr["TIPO"])))
                {

                    this.Tipo = Convert.ToInt32(dr["Tipo"]);
                }
                if (!(Convert.IsDBNull(dr["Hefetiva"])))
                {
                    this.HEfetiva = Convert.ToDouble(dr["Hefetiva"]);
                }
                if (!(Convert.IsDBNull(dr["HPagas"])))
                    this.HPagas = Convert.ToDouble(dr["HPagas"]);
                if (!(Convert.IsDBNull(dr["Salarios"])))
                    this.Salarios = Convert.ToDouble(dr["Salarios"]);
               
                if (!(Convert.IsDBNull(dr["FILTRO"])))
                {
                    this.Filtro = Convert.ToInt32(dr["Filtro"]);
                }
                

            }
            catch (Exception)
            {
                throw;
            }
            try
            {
                if (!(Convert.IsDBNull(dr["I_Hefetiva"])))
                    this.I_HEfetiva = Convert.ToDouble(dr["I_Hefetiva"]);
                if (!(Convert.IsDBNull(dr["I_HPagas"])))
                    this.I_HPagas = Convert.ToDouble(dr["I_HPagas"]);
                if (!(Convert.IsDBNull(dr["I_Salarios"])))
                    this.I_Salarios = Convert.ToDouble(dr["I_Salarios"]);

            }
            catch (Exception)
            {

            }

            try
            {
                if (!(Convert.IsDBNull(dr["SalariosDolar"])))
                    this.SalariosDolar = Convert.ToDouble(dr["I_SalariosDolar"]);
                
                if (!(Convert.IsDBNull(dr["I_SalariosDolar"])))
                    this.I_SalariosDolar = Convert.ToDouble(dr["I_SalariosDolar"]);

            }
            catch (Exception)
            {

            }

        }
    }

    public class Servicos
    {
        public string CodSer { get; set; }
        public string Descri { get; set; }
        public string Unid { get; set; }
        public Servicos() { }
        public Servicos(SqlDataReader dr)
        {   try
            {
                this.CodSer = dr["CodSer"].ToString();
                this.Descri = dr["Descri"].ToString();
                this.Unid = dr["Unid"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class Modelos
    {
        public string NumMod { get; set; }
        public string Descri { get; set; }
        public string TIPO { get; set; }
        public Modelos() { }
        public Modelos(SqlDataReader dr)
        {
            try
            {
                this.NumMod = dr["Nummod"].ToString();
                this.Descri = dr["Descri"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
            try
            {
                this.TIPO = dr["TIPO"].ToString();
            }
            catch (Exception)
            {

            }
        }
    }

    public class ServPadrao
    {
        public int Tipo { get; set; }
        public string TipoDesc { get; set; }
        public ServPadrao() { }
        public ServPadrao(SqlDataReader dr)
        {
            try
            {
                this.Tipo = Convert.ToInt32(dr["Tipo"]);
                this.TipoDesc = dr["TipoDesc"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
    public class SetoresCadastro
    {
        public string Setor { get; set; }
        public string Descri { get; set; }
        public SetoresCadastro() { }
        public SetoresCadastro(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["Setor"].ToString();
                this.Descri = dr["Descri"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    public class QuadrasAreas
    {
        public string Quadra { get; set; }
        public double TotArea { get; set; }
        public QuadrasAreas() { }
        public QuadrasAreas(SqlDataReader dr)
        {
            try
            {
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["totarea"])))
                {
                    this.TotArea = Convert.ToDouble(dr["totarea"]);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }


}
