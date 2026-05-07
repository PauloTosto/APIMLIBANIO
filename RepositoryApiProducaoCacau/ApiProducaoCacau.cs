using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Configuration;
using Microsoft.Extensions.Options;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using Newtonsoft;

using System.Data.OleDb;
using ApiMLSA10.Core;
using  ApiMLSA10.Models;


namespace ApiMLSA10.RepositoryApiProducaoCacau
{
    public class ApiProducaoCacau : IApiProducaoCacau
    {
        private readonly ConnectionStrings connectionStrings;
        public ApiProducaoCacau(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }


        public Api_Cacau_Setores ProducaoCacauApi(string query)
        {
            try
            {
                var results = new Api_Cacau_Setores();

                Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
                Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
                Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
                // o id da store procedure deve estar contido na query
                if (!Values.ContainsKey("SP_NUMERO")) return results;
                string SP_id = Values["SP_NUMERO"].ToString();

                if (!storeProcedures.ContainsKey(SP_id)) return results;
                var parametros_SP = storeProcedures[SP_id];

                if (!nomes_SP.ContainsKey(SP_id)) return results;
                string nome_SP = nomes_SP[SP_id];
                try
                {
                    string ConnectionPath = connectionStrings.MLIBANIODADOS;
                    //   var sele = query;
                    using (var sqlCon = new SqlConnection(ConnectionPath))
                    {
                        SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                        command.CommandType = CommandType.StoredProcedure;
                        foreach (var parametro in parametros_SP)
                        {  // verifica se existe um valor para cada parametro
                            if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                            command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];

                        }

                        sqlCon.Open();

                        using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {
                            results.Periodos = new List<Periodo>();

                            results.Setores = new List<DadosSetores>();

                            // results.Add(api_Cacau_Setores);
                            int nsele = 0;
                            // 4 selects 
                            // 
                            while ((dr.HasRows))
                            {
                                while (dr.Read())
                                {
                                    if (nsele == 0)
                                    {
                                        Periodo operiodo = new Periodo();
                                        operiodo.id = dr["NPeriodo"].ToString();
                                        operiodo.DadoPeriodo.DataDe = Convert.ToDateTime(dr["DataDe"]);
                                        operiodo.DadoPeriodo.DataAte = Convert.ToDateTime(dr["DataAte"]);
                                        operiodo.DadoPeriodo.NPeriodo = Convert.ToInt16(dr["NPeriodo"]);
                                        results.Periodos.Add(operiodo);
                                    }
                                    else
                                   if (nsele == 1)
                                    {
                                        //results.SetorAreaPlantio.
                                        DadosSetores setores = new DadosSetores();
                                        //setores.cadastrais
                                        setores.id = dr["Setor"].ToString();
                                        setores.cadastrais.Descricao = dr["Descricao"].ToString();
                                        setores.cadastrais.Setor = dr["Setor"].ToString();
                                        setores.cadastrais.Area = Convert.ToDouble(dr["Area"]);
                                        setores.cadastrais.Densidade = Convert.ToDouble(dr["Densidade"]);
                                        setores.cadastrais.Novas = Convert.ToDouble(dr["Novas"]);
                                        setores.cadastrais.Adultas = Convert.ToDouble(dr["Adultas"]);
                                        setores.cadastrais.Totplantio = Convert.ToDouble(dr["totplantio"]);

                                        results.Setores.Add(setores);
                                    }
                                    else
                                   if (nsele == 2)
                                    {
                                        foreach (DadosSetores setores in results.Setores)
                                        {
                                            if (setores.cadastrais.Setor == dr["Setor"].ToString())
                                            {
                                                setorProducao osetorProducao = new setorProducao();
                                                // osetorProducao.Setor = dr["Setor"].ToString();
                                                osetorProducao.NPeriodo = Convert.ToInt16(dr["NPeriodo"]);
                                                osetorProducao.TotNQuant = Convert.ToDouble(dr["TotNQuant"]);
                                                osetorProducao.AcumProd = Convert.ToDouble(dr["AcumProd"]);
                                                // osetorProducao.AcumPrev = Convert.ToDouble(dr["AcumPrevisto"]);
                                                setores.cadastrais.geraisCacau.SetoresProducao.Add(osetorProducao);
                                            }
                                        }

                                    }
                                    else
                                   if (nsele == 3)
                                    {
                                        foreach (DadosSetores setores in results.Setores)
                                        {
                                            if (setores.cadastrais.Setor == dr["Setor"].ToString())
                                            {

                                                setorEmCurso osetorEmCurso = new setorEmCurso();
                                                // osetorEmCurso.Setor = dr["Setor"].ToString();
                                                osetorEmCurso.NPeriodo = Convert.ToInt16(dr["NPeriodo"]);
                                                osetorEmCurso.Previsto = Convert.ToDouble(dr["Previsto"]);
                                                osetorEmCurso.GrupoProd = Convert.ToInt16(dr["GrupoProd"]);
                                                osetorEmCurso.GrupoDesc = dr["GrupoDesc"].ToString();
                                                setores.cadastrais.geraisCacau.SetoresEmCurso.Add(osetorEmCurso);
                                            }
                                        }
                                    }

                                }
                                nsele += 1;
                                dr.NextResult();

                            }
                        }

                    }
                }

                catch (Exception ex)
                {
                    //MonitoraServico(ex.Message);
                    //MonitoraServico(ex.ToString());
                    throw ex;
                }
                return results;


            }
            catch
            {
                throw;
            }
        }
        public Api_Cacau_Quadras_Extendida ProducaoQuadrasCacauApi(string query)
        {
            try
            {
                Api_Cacau_Quadras_Extendida resultado_ext = new Api_Cacau_Quadras_Extendida();

               
                 var results = new Api_Cacau_Quadras();
                resultado_ext.Api_Cacau_Quadras = results;
                results.quadras = new List<DadosQuadras>();
                results.areas = new List<DadosAreaPlantio>();
                results.areasProd = new List<AreaProduzindoPeriodo>();

                Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
                Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
                Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
                // o id da store procedure deve estar contido na query
                if (!Values.ContainsKey("SP_NUMERO")) return resultado_ext;
                string SP_id = Values["SP_NUMERO"].ToString();

                if (!storeProcedures.ContainsKey(SP_id)) return resultado_ext;
                var parametros_SP = storeProcedures[SP_id];

                if (!nomes_SP.ContainsKey(SP_id)) return resultado_ext;
                string nome_SP = nomes_SP[SP_id];
                try
                {
                    string ConnectionPath = connectionStrings.MLIBANIODADOS;
                    //   var sele = query;
                    using (var sqlCon = new SqlConnection(ConnectionPath))
                    {
                        SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 0;
                        foreach (var parametro in parametros_SP)
                        {  // verifica se existe um valor para cada parametro
                            if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                            command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];

                        }

                        sqlCon.Open();

                        using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {
                            
                            // results.Add(api_Cacau_Setores);
                            int nsele = 0;
                            // 4 selects 
                            // 
                            while ((dr.HasRows))
                            {
                                while (dr.Read())
                                {
                                    if (nsele == 1)
                                    {
                                        DadosQuadras quadras = new DadosQuadras();
                                        quadras.id = Convert.ToInt32(dr["ID"]);
                                        quadras.ano = Convert.ToInt32(dr["ano"]);
                                        quadras.anoFrac = Convert.ToInt32(dr["anoFrac"]);
                                        quadras.Setor = dr["Setor"].ToString();
                                        /* if (!Convert.IsDBNull(dr["DataE"]))
                                         {
                                             quadras.DataE = Convert.ToDateTime(dr["Datae"]);
                                         }
                                         if (!Convert.IsDBNull(dr["DataP"]))
                                         {
                                             quadras.DataP = Convert.ToDateTime(dr["Datap"]);
                                         }*/
                                        quadras.Gleba = dr["gleba"].ToString();
                                        quadras.GrupoProd = Convert.ToInt16(dr["grupoprod"]);
                                        // quadras.Lote = dr["lote"].ToString();
                                        quadras.Cxs = Convert.ToDouble(dr["cxs"]);
                                        quadras.Previsto = Convert.ToDouble(dr["previsto"]);
                                        quadras.Quadra = dr["Quadra"].ToString();
                                        // quadras.Safra = dr["safra"].ToString();
                                        quadras.TipoProd = Convert.ToInt16(dr["tipoprod"]);
                                        quadras.Filtro = Convert.ToInt16(dr["filtro"]);
                                        quadras.TotProd = Convert.ToDouble(dr["totprod"]);
                                        quadras.Bulk_fino = Convert.ToDouble(dr["bulk_fino"]);
                                        quadras.Bulk_mofo = Convert.ToDouble(dr["bulk_mofo"]);
                                        quadras.Bulk_kg = Convert.ToDouble(dr["bulk_kg"]);
                                        quadras.Fino = Convert.ToDouble(dr["fino"]);
                                        quadras.Fino_catar = Convert.ToDouble(dr["fino_catar"]);
                                        quadras.Po = Convert.ToDouble(dr["Po"]);
                                        quadras.Dalton = Convert.ToDouble(dr["Dalton"]);
                                        quadras.Dalton_catar = Convert.ToDouble(dr["Dalton_catar"]);
                                        quadras.Po_bulk = Convert.ToDouble(dr["Po_bulk"]);
                                        
                                        /*
                                        
                                         */

                                        results.quadras.Add(quadras);
                                    }
                                    else
                                     if (nsele == 0)
                                    {
                                        DadosAreaPlantio areas = new DadosAreaPlantio();
                                        areas.Setor = dr["Setor"].ToString();
                                        areas.Gleba = dr["gleba"].ToString();
                                        areas.Quadra = dr["Quadra"].ToString();
                                        areas.Adultas = Convert.ToInt32(dr["adultas"]);
                                        areas.TotPlantio = Convert.ToInt32(dr["totplantio"]);
                                        areas.Novas = Convert.ToInt32(dr["novas"]);
                                        areas.TotArea = Convert.ToDouble(dr["totarea"]);
                                        areas.Filtro = Convert.ToInt16(dr["filtro"]);
                                        areas.Cluster = Convert.ToInt16(dr["cluster"]);
                                        results.areas.Add(areas);
                                    }
                                    else
                                     if (nsele == 2)
                                    {
                                        AreaProduzindoPeriodo areas = new AreaProduzindoPeriodo();
                                        areas.id = Convert.ToInt32(dr["ID"]);
                                        areas.Setor = dr["Setor"].ToString();
                                        areas.Quadra = dr["Quadra"].ToString();
                                        areas.ano = Convert.ToInt32(dr["ano"]);
                                        areas.anoFrac = Convert.ToInt32(dr["anoFrac"]);
                                        areas.Filtro = Convert.ToInt16(dr["filtro"]);
                                        results.areasProd.Add(areas);
                                    }
                                    else
                                     if (nsele == 4)
                                    {
                                        ReceitaQuadraCacau receitas = new ReceitaQuadraCacau();
                                        
                                        receitas.Setor = dr["Setor"].ToString();
                                        receitas.Quadra = dr["Quadra"].ToString();
                                        receitas.Gleba = dr["Gleba"].ToString();
                                        receitas.Filtro = Convert.ToInt16(dr["filtro"]);
                                        receitas.Quant = Convert.ToDouble(dr["Quant"]);
                                        receitas.Quant_Bulk = Convert.ToDouble(dr["Quant_Bulk"]);
                                        receitas.Quant_Fino = Convert.ToDouble(dr["Quant_Fino"]);
                                        receitas.Quant_Dalton = Convert.ToDouble(dr["Quant_Dalton"]);
                                        receitas.Quant_Po = Convert.ToDouble(dr["Quant_Po"]);
                                        receitas.Valor = Convert.ToDouble(dr["Valor"]);
                                        receitas.Valor_Bulk = Convert.ToDouble(dr["Valor_Bulk"]);
                                        receitas.Valor_Fino = Convert.ToDouble(dr["Valor_Fino"]);
                                        receitas.Valor_Dalton = Convert.ToDouble(dr["Valor_Dalton"]);
                                        receitas.Valor_Po = Convert.ToDouble(dr["Valor_Po"]);
                                        resultado_ext.receitaQuadraCacau.Add(receitas);
                                       
                                    }

                                }
                                nsele += 1;
                               dr.NextResult();

                            }
                        }

                    }
                }

                catch (Exception ex)
                {
                    //MonitoraServico(ex.Message);
                    //MonitoraServico(ex.ToString());
                    throw ex;
                }
                results.periodo = new PeriodoPesquisado();
                try
                {
                    results.periodo.Inicio = Convert.ToDateTime(Values["DATADE"]);
                    Int16 nperiodo = Convert.ToInt16(Values["NPERIODO"]);
                    results.periodo.Inicio = results.periodo.Inicio.AddYears(nperiodo * -1);
                }
                catch { }
                try
                {
                    results.periodo.Fim = Convert.ToDateTime(Values["DATAATE"]);
                }
                catch { }
                
                Int16 parteano = Convert.ToInt16(Values["PARTEANO"]);
                if (StoreProcedures.TipoPeriodo.ContainsKey(parteano))
                    results.tipoPeriodo = StoreProcedures.TipoPeriodo[parteano];
                results.numeroPeriodo = parteano;
                results.totalitems = results.quadras.Count();
                results.kind = "Cacau Quadras";

                return resultado_ext;


            }
            catch
            {
                throw;
            }
        }
    }
}
