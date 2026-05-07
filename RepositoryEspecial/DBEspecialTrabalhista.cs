using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft;
using ApiMLSA10.Folha;
using System.Data.OleDb;
using ApiMLSA10.Core;
using ApiMLSA2021.Models;
using System.Reflection.PortableExecutable;
using ApiMLSA2021.Core;

namespace ApiMLSA10.RepositoryEspecial
{
    public class DBEspecialTrabalhista : IDBEspecialTrabalhista
    {
        private readonly ConnectionStrings connectionStrings;
        public DBEspecialTrabalhista(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }



        public IEnumerable<List<List<object>>> FolhaDBML(string query)
        {
            var results = new List<List<List<object>>>();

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
                    if (SP_id == "651")
                      { command.CommandTimeout = 0; }
                    foreach (var parametro in parametros_SP)
                    {  // verifica se existe um valor para cada parametro
                        if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                        command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];

                    }

                    sqlCon.Open();

                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        DataTable otable = dr.GetSchemaTable();
                        while ((dr.HasRows) || ((otable != null) && (otable.Rows.Count > 0)) )
                        {
                            var result = new List<List<object>>();
                            var Fields = new List<object>();

                            foreach (DataRow row in otable.Rows)
                            {
                                var field = new List<object>();
                                field.Add(row["ColumnName"].ToString().ToUpper());
                                int resultado = 0;
                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                                {
                                    resultado = 1;
                                }
                                else
                                if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DECIMAL")
                                    || (row["DataType"].ToString().ToUpper() == "SYSTEM.DOUBLE")
                                    || (row["DataType"].ToString().ToUpper() == "SYSTEM.SINGLE")
                                    )
                                {
                                    if (row["NumericScale"].ToString() == "0")
                                    {
                                        if (Convert.ToInt16(row["NumericPrecision"]) >= 10)
                                        {
                                            resultado = 0x19;
                                        }
                                        else
                                            resultado = 3;
                                    }

                                    else
                                        resultado = 8;
                                }
                                else
                                if ((row["DataType"].ToString().ToUpper() == "SYSTEM.INT16")
                                  || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT32")
                                  || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                                  )
                                {
                                    if (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                                    {
                                        resultado = 0x19;
                                    }
                                    else
                                        resultado = 3;

                                }
                                else
                                if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DATE")
                                  || (row["DataType"].ToString().ToUpper() == "SYSTEM.DATETIME")

                                  )
                                {
                                    resultado = 9;
                                }
                                else
                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.BOOLEAN")
                                {
                                    resultado = 5;
                                };
                                field.Add(resultado);
                                if (resultado == 1)
                                    field.Add(Convert.ToInt16(row["ColumnSize"]));
                                else
                                    field.Add(0);

                                field.Add(Convert.ToInt16(row["NumericPrecision"]));

                                Fields.Add(field);

                            }

                            result.Add(Fields);

                            var cols = new List<string>();
                            for (var i = 0; i < dr.FieldCount; i++)
                                cols.Add(dr.GetName(i));
                            var registros = new List<object>();
                            while (dr.Read())
                                registros.Add(SerializeFields(cols, dr));
                            result.Add(registros);

                            results.Add(result);
                            dr.NextResult();
                            otable = dr.GetSchemaTable();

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


        public IEnumerable<List<object>> SelectStoreSimples(string query)
        {
            var result = new List<List<object>>();
            Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
            Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
            // o id da store procedure deve estar contido na query
            if (!Values.ContainsKey("SP_NUMERO")) return result;
            string SP_id = Values["SP_NUMERO"].ToString();

            if (!storeProcedures.ContainsKey(SP_id)) return result;
            var parametros_SP = storeProcedures[SP_id];

            if (!nomes_SP.ContainsKey(SP_id)) return result;
            string nome_SP = nomes_SP[SP_id];


            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {

                    SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                    command.CommandType = CommandType.StoredProcedure;
                    foreach (var parametro in parametros_SP)
                    {  // verifica se existe um valor para cada parametro
                        if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                        command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];

                    }

                    // command.Parameters.Add(new SqlParameter("@DataDe", SqlDbType.Date)).Value = query.Inicio;
                    // command.Parameters.Add(new SqlParameter("@DataAte", SqlDbType.Date)).Value = query.Fim;
                    // command.Parameters.Add(new SqlParameter("@nperiodo", SqlDbType.Int)).Value = query.nvezes;

                    //// command.Parameters.Add(new SqlParameter("@Prod", SqlDbType.NChar)).Value = query.Prod;
                    sqlCon.Open();
                    //   command.ExecuteNonQuery();
                    //       SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection);

                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        //while (dr.HasRows)
                        // {
                        //     var result = new List<List<object>>();
                        var Fields = new List<object>();

                        DataTable otable = dr.GetSchemaTable();
                        foreach (DataRow row in otable.Rows)
                        {
                            var field = new List<object>();
                            field.Add(row["ColumnName"].ToString().ToUpper());
                            int resultado = 0;
                            if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                            {
                                resultado = 1;
                            }
                            else
                            if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DECIMAL")
                                || (row["DataType"].ToString().ToUpper() == "SYSTEM.DOUBLE")
                                || (row["DataType"].ToString().ToUpper() == "SYSTEM.SINGLE")
                                )
                            {
                                if (row["NumericScale"].ToString() == "0")
                                {
                                    if (Convert.ToInt16(row["NumericPrecision"]) >= 10)
                                    {
                                        resultado = 0x19;
                                    }
                                    else
                                        resultado = 3;
                                }
                                else

                                    resultado = 8;
                            }
                            else
                            if ((row["DataType"].ToString().ToUpper() == "SYSTEM.INT16")
                              || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT32")
                              || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                              )
                            {
                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                                {
                                    resultado = 0x19;
                                }
                                else
                                    resultado = 3;
                            }
                            else
                            if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DATE")
                              || (row["DataType"].ToString().ToUpper() == "SYSTEM.DATETIME")

                              )
                            {
                                resultado = 9;
                            }
                            else
                            if (row["DataType"].ToString().ToUpper() == "SYSTEM.BOOLEAN")
                            {
                                resultado = 5;
                            };
                            field.Add(resultado);
                            if (resultado == 1)
                                field.Add(Convert.ToInt16(row["ColumnSize"]));
                            else
                                field.Add(0);

                            field.Add(Convert.ToInt16(row["NumericPrecision"]));

                            Fields.Add(field);

                        }

                        result.Add(Fields);

                        var cols = new List<string>();
                        for (var i = 0; i < dr.FieldCount; i++)
                            cols.Add(dr.GetName(i));
                        var registros = new List<object>();
                        while (dr.Read())
                            registros.Add(SerializeFields(cols, dr));

                        result.Add(registros);

                        //  results.Add(result);
                        //}

                    }
                }
            }

            catch (Exception ex)
            {
                var obj = new List<object>();
                obj.Add("Erro Sql");
                result.Add(obj);

                //MonitoraServico(ex.Message);
                //MonitoraServico(ex.ToString());
                throw ex;
            }

            return result;
        }
        // em maio de 2025
        public IDictionary<string, object> SelectStoreSimples_Json(string query)
        {
            var result = new Dictionary<string,object>();
            Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
            if (Values == null) return result;
            //if (!Values.ContainsKey("SP_NUMERO")) return result;
            string SP_id = Values["SP_NUMERO"].ToString();

            string ConnectionPath = connectionStrings.MLIBANIODADOS;
            SqlConnection sqlCon = null;
            try
            {
                sqlCon = new SqlConnection(ConnectionPath);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao conectar com o banco de dados: " + ex.Message);
            }
            Dictionary<string, SqlDbType> parametros_SP = null;
            string nome_SP = string.Empty;

            try
            {
                Dictionary<string, Dictionary<string, SqlDbType>> pesquisa = EsquemaBancoDados.ProcessarEsquemaBancoDados(sqlCon, SP_id);
                foreach (var item in pesquisa)
                    parametros_SP = item.Value;
                nome_SP = SP_id;
            }
            catch (Exception)
            {
                parametros_SP = null;
                
            }
            Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();

            // o id da store procedure deve estar contido na query
            //if (!Values.ContainsKey("SP_NUMERO")) return result;
            //string SP_id = Values["SP_NUMERO"].ToString();

            if (parametros_SP == null)
            {
                if (!storeProcedures.ContainsKey(SP_id)) return result;
                parametros_SP = storeProcedures[SP_id];

                if (!nomes_SP.ContainsKey(SP_id)) return result;
                nome_SP = nomes_SP[SP_id];
            }

            try
            {
               // string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (sqlCon = new SqlConnection(ConnectionPath))
                
                {

                    SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                    command.CommandType = CommandType.StoredProcedure;
                    foreach (var parametro in parametros_SP)
                    {  // verifica se existe um valor para cada parametro
                        if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                        command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];

                    }

                    // command.Parameters.Add(new SqlParameter("@DataDe", SqlDbType.Date)).Value = query.Inicio;
                    // command.Parameters.Add(new SqlParameter("@DataAte", SqlDbType.Date)).Value = query.Fim;
                    // command.Parameters.Add(new SqlParameter("@nperiodo", SqlDbType.Int)).Value = query.nvezes;

                    //// command.Parameters.Add(new SqlParameter("@Prod", SqlDbType.NChar)).Value = query.Prod;
                    sqlCon.Open();
                    //   command.ExecuteNonQuery();
                    //       SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection);
                    string df = "df";
                    int quant = 1;
                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        while (dr.HasRows)
                        {
                            List<Dictionary<string, object>>  tiporesult  = (List<Dictionary<string, object>>)Serialize(dr);
                            if (tiporesult.Count > 0)
                            {
                                result.Add(df + quant.ToString(), tiporesult);
                                quant += 1;
                            }
                            while (dr.Read())
                            { }
                            dr.NextResult();
                        }
                        
                        





                    }
                }
            }

            catch (Exception ex)
            {
                var obj = new List<object>();
                obj.Add("Erro Sql");
                result.Clear();

                //MonitoraServico(ex.Message);
                //MonitoraServico(ex.ToString());
                throw ex;
            }

            return result;
        }
        // da internethttps://stackoverflow.com/questions/5083709/convert-from-sqldatareader-to-json
        public IEnumerable<Dictionary<string, object>> Serialize(SqlDataReader reader)
        {
            var results = new List<Dictionary<string, object>>();
            var cols = new List<string>();
            for (var i = 0; i < reader.FieldCount; i++)
                cols.Add(reader.GetName(i));

            while (reader.Read())
                results.Add(SerializeRow(cols, reader));

            return results;
        }
        private Dictionary<string, object> SerializeRow(IEnumerable<string> cols,
                                                        SqlDataReader reader)
        {
            var result = new Dictionary<string, object>();
            foreach (var col in cols)
                result.Add(col, reader[col]);
            return result;
        }

        public PadraoDelphi SelectStoreSimplesDelphi(string query)
        {
            var result = new PadraoDelphi();

            Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
            Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
            // o id da store procedure deve estar contido na query
            if (!Values.ContainsKey("SP_NUMERO")) return result;
            string SP_id = Values["SP_NUMERO"].ToString();

            if (!storeProcedures.ContainsKey(SP_id)) return result;
            var parametros_SP = storeProcedures[SP_id];

            if (!nomes_SP.ContainsKey(SP_id)) return result;
            string nome_SP = nomes_SP[SP_id];


            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {

                    SqlCommand command = new SqlCommand(nome_SP, sqlCon);
                    command.CommandTimeout = 50;
                    command.CommandType = CommandType.StoredProcedure;
                    foreach (var parametro in parametros_SP)
                    {  // verifica se existe um valor para cada parametro
                        if (!Values.ContainsKey(parametro.Key.Substring(1).ToUpper())) continue;
                        command.Parameters.Add(new SqlParameter(parametro.Key, parametro.Value)).Value = Values[parametro.Key.Substring(1).ToUpper()];

                    }

                    // command.Parameters.Add(new SqlParameter("@DataDe", SqlDbType.Date)).Value = query.Inicio;
                    // command.Parameters.Add(new SqlParameter("@DataAte", SqlDbType.Date)).Value = query.Fim;
                    // command.Parameters.Add(new SqlParameter("@nperiodo", SqlDbType.Int)).Value = query.nvezes;

                    //// command.Parameters.Add(new SqlParameter("@Prod", SqlDbType.NChar)).Value = query.Prod;
                    sqlCon.Open();
                    //   command.ExecuteNonQuery();
                    //       SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection);

                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        //while (dr.HasRows)
                        // {
                        //     var result = new List<List<object>>();
                        var Fields = new List<object>();

                        DataTable otable = dr.GetSchemaTable();
                        foreach (DataRow row in otable.Rows)
                        {
                            var field = new List<object>();
                            field.Add(row["ColumnName"].ToString().ToUpper());
                            int resultado = 0;
                            if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                            {
                                resultado = 1;
                            }
                            else
                            if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DECIMAL")
                                || (row["DataType"].ToString().ToUpper() == "SYSTEM.DOUBLE")
                                || (row["DataType"].ToString().ToUpper() == "SYSTEM.SINGLE")
                                )
                            {
                                if (row["NumericScale"].ToString() == "0")
                                {
                                    if (Convert.ToInt16(row["NumericPrecision"]) >= 10)
                                    {
                                        resultado = 0x19;
                                    }
                                    else
                                        resultado = 3;
                                }
                                else

                                    resultado = 8;
                            }
                            else
                            if ((row["DataType"].ToString().ToUpper() == "SYSTEM.INT16")
                              || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT32")
                              || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                              )
                            {
                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                                {
                                    resultado = 0x19;
                                }
                                else
                                    resultado = 3;
                            }
                            else
                            if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DATE")
                              || (row["DataType"].ToString().ToUpper() == "SYSTEM.DATETIME")

                              )
                            {
                                resultado = 9;
                            }
                            else
                            if (row["DataType"].ToString().ToUpper() == "SYSTEM.BOOLEAN")
                            {
                                resultado = 5;
                            };
                            field.Add(resultado);
                            if (resultado == 1)
                                field.Add(Convert.ToInt16(row["ColumnSize"]));
                            else
                                field.Add(0);

                            field.Add(Convert.ToInt16(row["NumericPrecision"]));

                            Fields.Add(field);

                        }

                        result.Estrutura.Add(Fields);

                        var cols = new List<string>();
                        for (var i = 0; i < dr.FieldCount; i++)
                            cols.Add(dr.GetName(i));
                        var registros = new List<object>();
                        while (dr.Read())
                            registros.Add(SerializeFields(cols, dr));

                        result.Dados.Add(registros);

                        //  results.Add(result);
                        //}

                    }
                }
            }

            catch (Exception ex)
            {
                var obj = new List<object>();
                obj.Add("Erro Sql");
                result.Estrutura.Add(obj);
                result.Dados.Add(obj);
                //MonitoraServico(ex.Message);
                //MonitoraServico(ex.ToString());
                throw ex;
            }

            return result;
        }


        /*resultmulti.Add(results);
        dr.NextResult();
        otable = dr.GetSchemaTable();
        */



        public PadraoDelphiMulti SelectStoreMultiDelphi(string query)
        {
            var resultmulti = new PadraoDelphiMulti();

            Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
            Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
            Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
            // o id da store procedure deve estar contido na query
            if (!Values.ContainsKey("SP_NUMERO")) return resultmulti;
            string SP_id = Values["SP_NUMERO"].ToString();

            if (!storeProcedures.ContainsKey(SP_id)) return resultmulti;
            var parametros_SP = storeProcedures[SP_id];

            if (!nomes_SP.ContainsKey(SP_id)) return resultmulti;
            string nome_SP = nomes_SP[SP_id];


            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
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

                    //PadraoDelphi result = new PadraoDelphi();
                    using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        DataTable otable = dr.GetSchemaTable();
                        while ((dr.HasRows) || ((otable != null) && (otable.Rows.Count > 0)))
                        {
                            var Fields = new List<object>();

                            PadraoDelphi result = new PadraoDelphi();
                            foreach (DataRow row in otable.Rows)
                            {
                                var field = new List<object>();
                                field.Add(row["ColumnName"].ToString().ToUpper());
                                int resultado = 0;
                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.STRING")
                                {
                                    resultado = 1;
                                }
                                else
                                if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DECIMAL")
                                    || (row["DataType"].ToString().ToUpper() == "SYSTEM.DOUBLE")
                                    || (row["DataType"].ToString().ToUpper() == "SYSTEM.SINGLE")
                                    )
                                {
                                    if (row["NumericScale"].ToString() == "0")
                                    {
                                        if (Convert.ToInt16(row["NumericPrecision"]) >= 10)
                                        {
                                            resultado = 0x19;
                                        }
                                        else
                                            resultado = 3;
                                    }
                                    else

                                        resultado = 8;
                                }
                                else
                                if ((row["DataType"].ToString().ToUpper() == "SYSTEM.INT16")
                                  || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT32")
                                  || (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                                  )
                                {
                                    if (row["DataType"].ToString().ToUpper() == "SYSTEM.INT64")
                                    {
                                        resultado = 0x19;
                                    }
                                    else
                                        resultado = 3;
                                }
                                else
                                if ((row["DataType"].ToString().ToUpper() == "SYSTEM.DATE")
                                  || (row["DataType"].ToString().ToUpper() == "SYSTEM.DATETIME")

                                  )
                                {
                                    resultado = 9;
                                }
                                else
                                if (row["DataType"].ToString().ToUpper() == "SYSTEM.BOOLEAN")
                                {
                                    resultado = 5;
                                };
                                field.Add(resultado);
                                if (resultado == 1)
                                    field.Add(Convert.ToInt16(row["ColumnSize"]));
                                else
                                    field.Add(0);

                                field.Add(Convert.ToInt16(row["NumericPrecision"]));

                                Fields.Add(field);

                            }

                            result.Estrutura.Add(Fields);

                            var cols = new List<string>();
                            for (var i = 0; i < dr.FieldCount; i++)
                                cols.Add(dr.GetName(i));
                            var registros = new List<object>();
                            while (dr.Read())
                                registros.Add(SerializeFields(cols, dr));

                            result.Dados.Add(registros);
                            resultmulti.Multi.Add(result);
                            dr.NextResult();
                            otable = dr.GetSchemaTable();
                        }
                        

                    }
                }
            }

            catch (Exception ex)
            {
                var obj = new List<object>();
                obj.Add("Erro Sql");
               // result.Estrutura.Add(obj);
               // result.Dados.Add(obj);
                //MonitoraServico(ex.Message);
                //MonitoraServico(ex.ToString());
                throw ex;
            }

            return resultmulti;
        }


        /*resultmulti.Add(results);
        dr.NextResult();
        otable = dr.GetSchemaTable();
        */






        public IList<DataTable> TablesPool(string sele)
        {
            IList<DataTable> ds = new List<DataTable>();
            string ConnectionPath = connectionStrings.MLIBANIODADOS;
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionPath))
                {
                    SqlCommand cmd = new SqlCommand(sele, con);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        while (dr.HasRows)
                        {
                            DataTable result = new DataTable();
                            DataTable otable = dr.GetSchemaTable();
                            DataColumn ocoluna;
                            foreach (DataRow row in otable.Rows)
                            {
                                ocoluna = new DataColumn();
                                ocoluna.ColumnName = row["ColumnName"].ToString().ToUpper();
                                ocoluna.DataType = System.Type.GetType(row["DataType"].ToString());
                                if (ocoluna.DataType == System.Type.GetType("System.String"))
                                    ocoluna.MaxLength = Convert.ToInt16(row["ColumnSize"]);
                                result.Columns.Add(ocoluna);
                            }

                            while (dr.Read())
                            {
                                DataRow orow = result.NewRow();
                                foreach (DataColumn ocol in result.Columns)
                                {
                                    orow[ocol] = dr[ocol.ColumnName];


                                }
                                result.Rows.Add(orow);
                            }
                            ds.Add(result);
                            dr.NextResult();
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }
        public DataTable tabela_selecao(string sele)
        {
            DataTable result = new DataTable();
            string ConnectionPath = connectionStrings.MLIBANIODADOS;

            using (var sqlCon = new SqlConnection(ConnectionPath))
            {   // pega o valor do salario minimo e fgts atuais
                using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                {
                    sqlCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(result);


                    //using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    //{
                    //    DataTable otable = dr.GetSchemaTable();
                    //    DataColumn ocoluna;
                    //    foreach (DataRow row in otable.Rows)
                    //    {
                    //        ocoluna = new DataColumn();
                    //        ocoluna.ColumnName = row["ColumnName"].ToString().ToUpper();
                    //        ocoluna.DataType = System.Type.GetType(row["DataType"].ToString());
                    //        if (ocoluna.DataType == System.Type.GetType("System.String"))
                    //            ocoluna.MaxLength = Convert.ToInt16(row["ColumnSize"]);
                    //        result.Columns.Add(ocoluna);
                    //    }

                    //    while (dr.Read())
                    //    {
                    //     DataRow orow = result.NewRow();
                    //     foreach(DataColumn ocol in result.Columns)
                    //      {
                    //            orow[ocol] = dr[ocol.ColumnName]; 


                    //      }
                    //        result.Rows.Add(orow); 


                    //    }
                    //    dr.Close();
                    //}
                }
            }
            return result;
        }
        private List<object> SerializeFields(IEnumerable<string> cols,
                                                       SqlDataReader reader)
        {
            var result = new List<object>();
            foreach (var col in cols)
            {
                result.Add(reader[col]);
            }
            return result;
        }
        //public IEnumerable<List<object>> Excel(string pathToExcel)
        //{
        //    var result = new List<List<object>>();

        //    DataTable dt = new DataTable();
        //    var connectionString = String.Format(@"
        //    Provider=Microsoft.ACE.OLEDB.12.0;
        //    Data Source={0};
        //    Extended Properties=""Excel 12.0 Xml;HDR=YES""
        //       ", pathToExcel);
        //    OleDbCommand cmd = new OleDbCommand();
            
        //    //Creating and opening a data connection to the Excel sheet 
        //    using (var conn = new OleDbConnection(connectionString))
        //    {
        //        DataTable dtSheet = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

        //        // Loop through all Sheets to get data
        //        foreach (DataRow dr in dtSheet.Rows)
        //        {
        //            string sheetName = dr["TABLE_NAME"].ToString();

        //            if (!sheetName.EndsWith("$"))
        //                continue;

        //            // Get all rows from the Sheet
        //            cmd.Connection = conn;
        //            cmd.CommandText = "SELECT * FROM [" + sheetName + "]";

        //            dt.TableName = sheetName;

        //             OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        //             da.Fill(dt);

        //           // ds.Tables.Add(dt);
        //        }


        //    }
        //    return result;
        //}



    }
}
