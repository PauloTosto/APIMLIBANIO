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
using ApiMLSA10.Models;


namespace ApiMLSA10.RepositoryApiFolhaClt
{
    public class ApiFolhaClt : IApiFolhaClt
    {
        private readonly ConnectionStrings connectionStrings;
        public ApiFolhaClt(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public Api_FolhaClt FolhaCltApi(string query)
        { try
            {
                var results = new Api_FolhaClt();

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
                            int nsele = 0;
                            // primeiro vem o comparativo (diferenças)
                            // 
                            while ((dr.HasRows) )
                            {

                                nsele += 1;
                                if (((nsele == 1) || (nsele > 2)) && (nome_SP != "[dbo].[FolhaClt_SoLeitura]"))
                                {
                                    dr.NextResult();
                                    continue;
                                }
                                results.folhaMensal = new List<FolhaMensal>();
                                while (dr.Read())
                                {
                                    FolhaMensal folha = new FolhaMensal();
                                    folha.folha.adiant = Convert.ToDouble(dr["adiant"]);
                                    folha.folha.admi = Convert.ToDateTime(dr["Admi"]);
                                    folha.folha.agencia1 = dr["agencia1"].ToString();
                                    folha.folha.banco1 = dr["banco1"].ToString();
                                    folha.folha.baseIRF = Convert.ToDouble(dr["baseIRF"]);
                                    folha.folha.categoria = dr["categoria"].ToString();
                                    folha.folha.cbo = dr["cbo"].ToString();
                                    folha.folha.centro = dr["centro"].ToString();
                                    folha.folha.cod = dr["cod"].ToString();
                                    folha.folha.conta1 = dr["conta1"].ToString();
                                    folha.folha.cpf = dr["cpf"].ToString();
                                    folha.folha.data = Convert.ToDateTime(dr["data"]);
                                    folha.folha.decimo = Convert.ToDouble(dr["decimo"]);
                                    if (!Convert.IsDBNull(dr["demi"]))
                                    {
                                        folha.folha.demi = Convert.ToDateTime(dr["demi"]);
                                    }
                                    
                                    folha.folha.educ = Convert.ToDouble(dr["educ"]);
                                    folha.folha.educ_Dec = Convert.ToDouble(dr["educ_dec"]);
                                    folha.folha.educ_Fe = Convert.ToDouble(dr["educ_fe"]);
                                    folha.folha.end_cep = dr["end_cep"].ToString();
                                    folha.folha.end_cid = dr["end_cid"].ToString();
                                    folha.folha.end_rua = dr["end_rua"].ToString();
                                    folha.folha.end_uf = dr["end_uf"].ToString();
                                    folha.folha.faltas = Convert.ToInt16(dr["faltas"]);
                                    folha.folha.dias = Convert.ToInt16(dr["dias"]);
                                    folha.folha.ferias = Convert.ToDouble(dr["ferias"]);
                                    folha.folha.fgts = Convert.ToDouble(dr["fgts"]);
                                    folha.folha.fgts_Dec = Convert.ToDouble(dr["fgts_dec"]);
                                    folha.folha.fgts_Fe = Convert.ToDouble(dr["fgts_fe"]);
                                    folha.folha.gratif = Convert.ToDouble(dr["gratif"]);
                                    folha.folha.hefetiva = Convert.ToDouble(dr["hefetiva"]);
                                    folha.folha.horas_Dom = Convert.ToDouble(dr["horas_dom"]);
                                    folha.folha.horas_Fer = Convert.ToDouble(dr["horas_fer"]);
                                    folha.folha.hXA = Convert.ToDouble(dr["hxA"]);
                                    folha.folha.hXN = Convert.ToDouble(dr["hXN"]);
                                    folha.folha.hxs = Convert.ToDouble(dr["hxs"]);
                                    folha.folha.id = Convert.ToInt32(dr["id"]);
                                    folha.folha.inss = Convert.ToDouble(dr["inss"]);
                                    folha.folha.iRFonte = Convert.ToDouble(dr["iRFonte"]);
                                    folha.folha.iSind = Convert.ToDouble(dr["isind"]);
                                    folha.folha.mensalista = dr["mensalista"].ToString();
                                    folha.folha.multa_fgts = Convert.ToDouble(dr["multa_fgts"]);
                                    folha.folha.nome = dr["nome"].ToString();
                                    folha.folha.percConf = Convert.ToDouble(dr["percConf"]);
                                    folha.folha.ponto = dr["ponto"].ToString();
                                    folha.folha.salario = Convert.ToDouble(dr["salario"]);
                                    folha.folha.salarioAtual = Convert.ToDouble(dr["salarioAtual"]);
                                    folha.folha.salbase = Convert.ToDouble(dr["salbase"]);
                                    folha.folha.salFam = Convert.ToDouble(dr["salfam"]);
                                    folha.folha.salLiq = Convert.ToDouble(dr["salliq"]);
                                    folha.folha.setor = dr["setor"].ToString();
                                    folha.folha.setorDescr = dr["descri"].ToString();
                                    folha.folha.terc = Convert.ToDouble(dr["terc"]);
                                    folha.folha.txinss = Convert.ToDouble(dr["txinss"]);
                                    folha.folha.vlr_Dom = Convert.ToDouble(dr["vlr_dom"]);
                                    folha.folha.vlr_Fer = Convert.ToDouble(dr["vlr_fer"]);
                                    folha.folha.vlr_HXA = Convert.ToDouble(dr["vlr_HXA"]);
                                    folha.folha.vlr_HXN = Convert.ToDouble(dr["vlr_HXN"]);
                                    folha.folha.vlr_HXS = Convert.ToDouble(dr["vlr_HXS"]);
                                    folha.id = dr["id"].ToString();
                                    results.folhaMensal.Add(folha);
                                }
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
            catch
            {
                throw;
            }
        }
    }
}
