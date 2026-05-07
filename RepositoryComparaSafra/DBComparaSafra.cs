using System;
using System.Collections.Generic;
using ApiMLSA10.Configuration;
using Microsoft.Extensions.Options;
using System.Data;
using Microsoft.Data.SqlClient;
using ApiMLSA10.Core;
using ApiMLSA10.Models;


namespace ApiMLSA10.RepositoryComparaSafra
{
    public class DBComparaSafra:IDBComparaSafra
    {
        private readonly ConnectionStrings connectionStrings;
        public DBComparaSafra(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }
        public ComparaSafra Pesquisa_ComparaSafra(string query)
        {
            try
            {
                var results = new ComparaSafra();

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
                    Int16 pesquisaCount = 0;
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
                        try
                        {
                            sqlCon.Open();
                            using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                            {

                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                results.Tabelas.Add(new DataTable());
                                while ((dr.HasRows))
                                {
                                    DataTable dataschema = dr.GetSchemaTable();
                                    if (pesquisaCount < 6)
                                        results.Tabelas[pesquisaCount] = dataschema;
                                    else
                                        foreach (DataRow row in dataschema.Rows)
                                        {
                                            DataColumn mydatacolumn = new DataColumn();
                                            mydatacolumn.ColumnName = row["ColumnName"].ToString().ToUpper();
                                            mydatacolumn.ReadOnly = false;

                                            if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                                            {
                                                mydatacolumn.DataType = System.Type.GetType("System.String");
                                                mydatacolumn.MaxLength = Convert.ToInt16(row["ColumnSize"]);

                                            }
                                            else
                                            {
                                                mydatacolumn.DataType = System.Type.GetType(row["DataType"].ToString());
                                            }
                                            results.Tabelas[pesquisaCount].Columns.Add(mydatacolumn);
                                        }

                                    while (dr.Read())
                                    {
                                        if (pesquisaCount > 5) // os dados retornam  como tabelas
                                        {
                                            DataRow orowInc = results.Tabelas[pesquisaCount].NewRow();
                                            foreach (DataRow row in dataschema.Rows)
                                            {
                                                orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                            }
                                            results.Tabelas[pesquisaCount].Rows.Add(orowInc);
                                        }   

                                            if (pesquisaCount == 0)
                                        {
                                            QuadrasDados obj = new QuadrasDados(dr);
                                            results.dadosQuadras.Add(obj);
                                        }
                                        else if (pesquisaCount == 1)
                                        {
                                            ProducaoEmCurso obj = new ProducaoEmCurso(dr);
                                            results.producaoEmCursos.Add(obj);
                                        }
                                        else if (pesquisaCount == 2)
                                        {
                                            SetorArea obj = new SetorArea(dr);
                                            results.setorAreas.Add(obj);
                                        }
                                        else if (pesquisaCount == 3)
                                        {
                                            TipoCultura obj = new TipoCultura(dr);
                                            results.tipoCulturas.Add(obj);
                                        }
                                        else if (pesquisaCount == 4)
                                        {
                                            Plantio obj = new Plantio(dr);
                                            results.plantios.Add(obj);
                                        }
                                        else if (pesquisaCount == 5)
                                        {
                                            NovoPlantio obj = new NovoPlantio(dr);
                                            results.plantiosNovo.Add(obj);
                                        }
                                    }
                                    pesquisaCount++;
                                    dr.NextResult();

                                }
                            }
                        }
                        catch (Exception Ex)
                        {
                            throw;
                            // System.Windows.Forms.MessageBox("Tempo de Espera Excedido");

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
