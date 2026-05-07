using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ApiMLSA10.Models.TimacRelatorios;
using System.Data.OleDb;
using ApiMLSA10.Core;
using ApiMLSA10.Models;
using System.Globalization;
using ApiMLSA10.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;


namespace ApiMLSA10.RepositoryTimac
{
    public class DBTimac: IDBTimac
    {

        private readonly ConnectionStrings connectionStrings;
        public DBTimac(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public ApiTimacDados GetDadosTimac(int id, string param)
        {
            ApiTimacDados results = new ApiTimacDados();
            CultureInfo culture = new CultureInfo("en-US");


            Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
            Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(param);
            // o id da store procedure deve estar contido na query
            if (!Values.ContainsKey("SP_NUMERO")) return results;
            string SP_id = Values["SP_NUMERO"].ToString();

            if (!storeProcedures.ContainsKey(SP_id)) return results;
            var parametros_SP = storeProcedures[SP_id];

            if (!nomes_SP.ContainsKey(SP_id)) return results;
            string nome_SP = nomes_SP[SP_id];


            try
            {
                string ConnectionPath = connectionStrings.RELATORIO_TIMAC;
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
                        results.apiResultados = new List<ApiResultado>();
                        results.apiProdutosCacaus = new List<ApiProdutosCacau>();
                        int nsele = 0;
                        // 2 selects 
                        // 
                        while ((dr.HasRows))
                        {
                            while (dr.Read())
                            {
                                if (nsele == 0)
                                {
                                    ApiResultado apiResultado = new ApiResultado();

                                    apiResultado.Nome = dr["NOME"].ToString();
                                    apiResultado.Setor = dr["SETOR"].ToString();
                                    apiResultado.Ordem = Convert.ToInt32(dr["ORDEM"]); 
                                    apiResultado.Geral = Convert.ToDouble(dr["GERAL"]);
                                    apiResultado.Q_Select = Convert.ToDouble(dr["Q_Select"]);
                                    apiResultado.Q_NSelect = Convert.ToDouble(dr["Q_NSelect"]);
                                    apiResultado.Saf = Convert.ToDouble(dr["Saf"]);
                                    apiResultado.ARatear = Convert.ToDouble(dr["ARatear"]);
                                    results.apiResultados.Add(apiResultado);
                                }
                                else
                                if (nsele == 1)
                                 {
                                    ApiProdutosCacau apiProdutoCacau = new ApiProdutosCacau();

                                    apiProdutoCacau.Nome = dr["NOME"].ToString();
                                    apiProdutoCacau.Setor = dr["SETOR"].ToString();
                                    apiProdutoCacau.Ordem = Convert.ToInt32(dr["ORDEM"]);
                                    apiProdutoCacau.Geral = Convert.ToDouble(dr["GERAL"]);
                                    apiProdutoCacau.Q_Select = Convert.ToDouble(dr["Q_Select"]);
                                    apiProdutoCacau.Q_NSelect = Convert.ToDouble(dr["Q_NSelect"]);
                                    apiProdutoCacau.Saf = Convert.ToDouble(dr["Saf"]);
                                    apiProdutoCacau.Area = Convert.ToDouble(dr["ARatear"]);
                                    results.apiProdutosCacaus.Add(apiProdutoCacau);
                                }
                                /* else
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
                                 */
                            }
                            nsele += 1;
                            dr.NextResult();

                        }



                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return results;
        }



    }

}
