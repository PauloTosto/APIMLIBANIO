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

namespace ApiMLSA10.RepositoryGerencialSintetico
{
    public class ApiGerencialSintetico:IApiGerencialSintetico
    {

        private readonly ConnectionStrings connectionStrings;
        public ApiGerencialSintetico(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }


        public GerencialSintetico GerencialSinteticoApi(string query)
        {
            try
            {
                var results = new GerencialSintetico();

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
                            results.PrecosCacau = new DadosPreco();
                            results.ReceitasSetor = new Receitas();
                            results.CacauSetor = new Consolidado();
                            results.Folhas = new DadosFolha();
                            results.Insumos = new DadosInsumos();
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
                                        PrecoCacau oprecos = new PrecoCacau();
                                        oprecos.prod_tp = Convert.ToInt32(dr["prod_tp"]);
                                        oprecos.certif = Convert.ToInt32(dr["certif"]);
                                        oprecos.quant = Convert.ToDouble(dr["quant"]);
                                        oprecos.valor = Convert.ToDouble(dr["valor"]);
                                        oprecos.pmedio = Convert.ToDouble(dr["pmedio"]);
                                        oprecos.descricao = dr["descricao"].ToString();
                                        oprecos.certificacao = dr["certificacao"].ToString();
                                        results.PrecosCacau.precos.Add(oprecos);
                                    }
                                    else
                                   if (nsele == 1)
                                    {
                                        ReceitaSetor oreceita = new ReceitaSetor();
                                        oreceita.setor = dr["Setor"].ToString(); 
                                        oreceita.descricao = dr["Descricao"].ToString();
                                        oreceita.tipodesc = dr["tipodesc"].ToString();
                                        oreceita.tipo = Convert.ToInt32(dr["tipo"]);
                                        oreceita.prod = dr["prod"].ToString();
                                        oreceita.quant = Convert.ToDouble(dr["quant"]);
                                        oreceita.valor = Convert.ToDouble(dr["valor"]);
                                        results.ReceitasSetor.receitas.Add(oreceita);
                                    }
                                    else
                                   if (nsele == 2)
                                    {
                                        CacauProducaoSetor ocacau = new CacauProducaoSetor();
                                        ocacau.setor = dr["Setor"].ToString();
                                        ocacau.producao = Convert.ToDouble(dr["producao"]);
                                        ocacau.area = Convert.ToDouble(dr["area"]);
                                        ocacau.bulk_kg = Convert.ToDouble(dr["bulk_kg"]);
                                        ocacau.fino_kg = Convert.ToDouble(dr["fino_kg"]);
                                        ocacau.po = Convert.ToDouble(dr["po"]);
                                        results.CacauSetor.cacausetores.Add(ocacau);
                                    }
                                    else
                                   if (nsele == 3)
                                    {
                                        FolhaClassificada ofolha = new FolhaClassificada();
                                        ofolha.setor = dr["Setor"].ToString();
                                        ofolha.adm = Convert.ToDouble(dr["adm"]);
                                        ofolha.beneficiamento = Convert.ToDouble(dr["beneficiamento"]);
                                        ofolha.manejo = Convert.ToDouble(dr["manejo"]);
                                        ofolha.soma = Convert.ToDouble(dr["soma"]);
                                        ofolha.transporte = Convert.ToDouble(dr["transporte"]);
                                        ofolha.invest = Convert.ToDouble(dr["invest"]);
                                        results.Folhas.folhasetor.Add(ofolha);
                                    }
                                    else
                                   if (nsele == 4)
                                    {
                                        InsumosClassificado oinsumoC = new InsumosClassificado();
                                        oinsumoC.setor = dr["Setor"].ToString();
                                        oinsumoC.defensivos = Convert.ToDouble(dr["defensivos"]);
                                        oinsumoC.energia = Convert.ToDouble(dr["energia"]);
                                        oinsumoC.epi = Convert.ToDouble(dr["epi"]);
                                        oinsumoC.fertilizantes = Convert.ToDouble(dr["fertilizantes"]);
                                        oinsumoC.medicos = Convert.ToDouble(dr["medicos"]);
                                        oinsumoC.outros = Convert.ToDouble(dr["outros"]);
                                        oinsumoC.soma = Convert.ToDouble(dr["soma"]);
                                        oinsumoC.vigia = Convert.ToDouble(dr["vigia"]);
                                        results.Insumos.insumoscusteio.Add(oinsumoC);
                                    }
                                    else
                                   if (nsele == 5)
                                    {
                                        InsumosClassificado oinsumoC = new InsumosClassificado();
                                        oinsumoC.setor = dr["Setor"].ToString();
                                        oinsumoC.defensivos = Convert.ToDouble(dr["defensivos"]);
                                        oinsumoC.energia = Convert.ToDouble(dr["energia"]);
                                        oinsumoC.epi = Convert.ToDouble(dr["epi"]);
                                        oinsumoC.fertilizantes = Convert.ToDouble(dr["fertilizantes"]);
                                        oinsumoC.medicos = Convert.ToDouble(dr["medicos"]);
                                        oinsumoC.outros = Convert.ToDouble(dr["outros"]);
                                        oinsumoC.soma = Convert.ToDouble(dr["soma"]);
                                        oinsumoC.vigia = Convert.ToDouble(dr["vigia"]);
                                        results.Insumos.insumosinvest.Add(oinsumoC);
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



    }
}
