using ApiMLSA10.Configuration;
using ApiMLSA2021.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Core;
using ApiMLSA10.Models;
using System.Globalization;
using System.Data;
using Microsoft.Data.SqlClient;


namespace ApiMLSA2021.RepositoryPrevisaoSafra
{
    public class PrevisaoSafra:IPrevisaoSafra
    {
        private readonly ConnectionStrings connectionStrings;
        public PrevisaoSafra(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public PesquisaSafra GetPrevisaoSafra(int id, string param)
        {
            PesquisaSafra results = new PesquisaSafra();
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
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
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
                        int nsele = 0;
                        // 11 selects 
                        // 
                        while ((dr.HasRows))
                        {
                            while (dr.Read())
                            {
                                if (nsele == 0)
                                {
                                    ItemColetaAmbiente objeto = new ItemColetaAmbiente(dr);
                                    results.itemsColetaAmbiente.Add(objeto);
                                }
                                else if (nsele == 1)
                                {
                                    ItemColetaFrutos objeto = new ItemColetaFrutos(dr);
                                    results.itemsColetaFrutos.Add(objeto);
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
                throw ex;
            }
            return results;
        }

        public ColetaDadosPrevSafra GetColetaDadosPrevSafra(int id, string param)
        {
            ColetaDadosPrevSafra results = new ColetaDadosPrevSafra();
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
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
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
                        int nsele = 0;
                        // 11 selects 
                        // 
                        while ((dr.HasRows))
                        {
                            while (dr.Read())
                            {
                                 if (nsele == 0)
                                 {
                                ColetaDados objeto = new ColetaDados(dr);
                                results.coletaDados.Add(objeto);
                                }
                                else if (nsele == 1)
                                {
                                    DadosProducaoSetorGrupo objeto = new DadosProducaoSetorGrupo(dr);
                                    results.coletaCamparadaAnterior.dadosProducaoSetorGrupo.Add(objeto);
                                }
                                else if (nsele == 2)
                                {
                                    ColetaDadosMatriz objeto = new ColetaDadosMatriz(dr);
                                    results.coletaCamparadaAnterior.coletaDadosMatriz.Add(objeto);
                                }
                                else if (nsele == 3)
                                {
                                    ColetaDadosDireto objeto = new ColetaDadosDireto(dr);
                                    results.coletaCamparadaAnterior.coletaDadosDireto.Add(objeto);
                                }
                                else if (nsele == 4)
                                {
                                    ColetaDadosMatrizFora objeto = new ColetaDadosMatrizFora(dr);
                                    results.coletaCamparadaAnterior.coletaDadosMatrizFora.Add(objeto);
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
                // throw ex;
            }
            return results;
        }



    }
}
