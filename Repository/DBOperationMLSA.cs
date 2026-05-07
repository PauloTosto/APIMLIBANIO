using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft;
using ApiMLSA10.Models;
using ApiMLSA10.Core;
using Microsoft.AspNetCore.Mvc;

namespace ApiMLSA10.Repository
{
    public class DBOperationMLSA : IDBOperationMLSA
    {

        private readonly ConnectionStrings connectionStrings;
        public DBOperationMLSA(IOptions<ConnectionStrings> options)
        {
            connectionStrings =
                options.Value;
            //connectionStrings.MLIBANIODADOS2 =
            //               options.Value.MLIBANIODADOS2;
            //connectionStrings.MLIBANIODADOS3 =
            //               options.Value.MLIBANIODADOS3;


            // MonitoraServico(options.Value.MLIBANIODADOS);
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

        private Registro SerializeLinhas(IEnumerable<string> cols,
                                                       SqlDataReader reader)
        {
            var result = new Registro();
            foreach (var col in cols)
            {
                Linha olinha = new Linha();
                olinha.ColumnName = col;
                olinha.Dado = reader[col];
                result.registros.Add(olinha);
            }
            return result;
        }


        /*
         * //    ftstring:
        //      result := 1;
        //    ftSmallInt:
        //      result := 2;
        //    ftInteger:
        //      result := 3;
        //    ftWord:
        //      result := 4; // 0..4
        //    ftBoolean:
        //      result := 5;
        //    ftFloat:
        //      result := 6;
        //    ftCurrency:
        //      result := 7;
        //    ftBCD:
        //      result := 8;
        //    ftDate:
        //      result := 9;
        //    ftTime:
        //      result := 10;
        //    ftDateTime:
        //      result := 11; // 5..11
               
         */


        private void MonitoraServico(string mensagem)
        {
            //string lines = mensagem + "\r\n";

            //// Write the string to a file.
            //System.IO.StreamWriter file = new System.IO.StreamWriter("c:\\raiz\\pttest.txt", true);
            //file.WriteLine(lines);

            //file.Close();


        }

        private int TipoCompativelAdo(string tiponome)
        {
            var resultado = 0;

            if ((tiponome.ToUpper() == "VARCHAR") ||
                (tiponome.ToUpper() == "NVARCHAR") ||
                (tiponome.ToUpper() == "NCHAR") ||
                (tiponome.ToUpper() == "CHAR")
                )
                resultado = 1;
            else
                    if ((tiponome.ToUpper() == "NUMERIC") || (tiponome.ToUpper() == "DECIMAL"))


                resultado = 8;
            else
                    if (tiponome.ToUpper() == "INT")

                resultado = 3;
            else
                    if (tiponome.ToUpper() == "DATE")

                resultado = 9;
            else
                    if (tiponome.ToUpper() == "BIT")

                resultado = 5;
            return resultado;
        }



        public IEnumerable<List<object>> SelectDBML(string query)
        {
            var results = new List<List<object>>();
            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        // MonitoraServico("Antes " + ConnectionPath);
                        sqlCon.Open();
                        // MonitoraServico("Depois " + ConnectionPath);

                        using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                        {
                            var Fields = new List<object>();

                            // se tiver rodando netcore1.1
                            //if (dr.CanGetColumnSchema())
                            //{
                            //    var columns = dr.GetSchemaTable().Columns;//dr.GetColumnSchema();
                            //    foreach (var column in columns)
                            //    {
                            //        var field = new List<object>();

                            //        field.Add(column.ColumnName);
                            //        field.Add(TipoCompativelAdo(column.DataTypeName));

                            //        if ((column.DataTypeName.ToString().ToUpper() == "VARCHAR") ||
                            //            (column.DataTypeName.ToString().ToUpper() == "NVARCHAR") ||
                            //           (column.DataTypeName.ToString().ToUpper() == "NCHAR") ||
                            //            (column.DataTypeName.ToString().ToUpper() == "CHAR"))
                            //            field.Add(column.ColumnSize);
                            //        else
                            //            field.Add(0);
                            //        field.Add(column.NumericPrecision);
                            //        Fields.Add(field);
                            //    }

                            //}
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
                                        resultado = 0x19;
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



                            results.Add(Fields);

                            var cols = new List<string>();
                            for (var i = 0; i < dr.FieldCount; i++)
                                cols.Add(dr.GetName(i));
                            var registros = new List<object>();
                            while (dr.Read())
                                registros.Add(SerializeFields(cols, dr));

                            results.Add(registros);
                        }
                    }
                }
            }
            catch (Exception)
            {
                //MonitoraServico(ex.Message);
                //MonitoraServico(ex.ToString());
                var obj = new List<object>();
                obj.Add("Erro Sql");
                results.Add(obj);
                //throw ex;
            }


            return results;
        }


        public IEnumerable<List<List<object>>> SelectDBMLMulti(string query)
        {
            var resultmulti = new List<List<List<object>>>();

            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        sqlCon.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                        {
                            DataTable otable = dr.GetSchemaTable();
                            while ((dr.HasRows) || ((otable != null) && (otable.Rows.Count > 0)))
                            {
                                var results = new List<List<object>>();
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
                                results.Add(Fields);

                                var cols = new List<string>();
                                for (var i = 0; i < dr.FieldCount; i++)
                                    cols.Add(dr.GetName(i));
                                var registros = new List<object>();
                                while (dr.Read())
                                    registros.Add(SerializeFields(cols, dr));

                                results.Add(registros);

                                resultmulti.Add(results);
                                dr.NextResult();
                                otable = dr.GetSchemaTable();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // var obj = new List<object>();
                // obj.Add("Erro Sql");
                //resultmulti.Add(obj);
                throw ex;
            }
            return resultmulti;
        }

        public List<Tabela> SelectDBMLMultiJson(string query)
        {
            var resultmulti = new List<Tabela>();

            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        sqlCon.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            DataTable otable = null;
                            otable = dr.GetSchemaTable();
                            Int16 ntabela = 0;
                            while ((dr.HasRows) || ((otable != null) && (otable.Rows.Count > 0)) )
                            {

                                Tabela tabela = new Tabela();
                                //var results = new List<List<List<Coluna>>>();
                                // var Fields = new List<Colua>();


                                foreach (DataRow row in otable.Rows)
                                {
                                    // var field = new List<Campo>();
                                    Coluna campo = new Coluna();
                                    campo.ColumnName = row["ColumnName"].ToString().ToUpper();
                                    // field.Add(row["ColumnName"].ToString().ToUpper());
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
                                    campo.DataType = resultado;
                                    // field.Add(resultado);
                                    if (resultado == 1)
                                        campo.ColumnSize = Convert.ToInt16(row["ColumnSize"]);
                                    else
                                        campo.ColumnSize = 0;

                                    campo.NumericPrecision = Convert.ToInt16(row["NumericPrecision"]);

                                    tabela.colunas.Add(campo);
                                }
                                // results.Add(Fields);

                                var cols = new List<string>();
                                for (var i = 0; i < dr.FieldCount; i++)
                                    cols.Add(dr.GetName(i));

                                while (dr.Read())
                                {
                                    var reg = SerializeLinhas(cols, dr);
                                    //dados.registros.Add(lin);
                                    tabela.dados.Add(reg);
                                }
                                ntabela++;
                                tabela.nomeTable = "tabela_" + ntabela.ToString();
                                resultmulti.Add(tabela);
                                dr.NextResult();
                                otable = dr.GetSchemaTable();

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // var obj = new List<object>();
                // obj.Add("Erro Sql");
                //resultmulti.Add(obj);
                throw ex;
            }
            return resultmulti;
        }


        public List<DataSet> SelectDBMLMultiCSharp(string query)
        {
            // var resultmulti = new PasseTabelas_CSharp();

            DataSet dataSet = new DataSet();
            DataSet dataSetSchema = new DataSet();
            List<DataSet> result = new List<DataSet>();

          


            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        sqlCon.Open();
                        int tabelanumero = 0;
                        using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                        {
                            while ((dr.HasRows) || ( (dr.GetSchemaTable() != null) && (dr.GetSchemaTable().Rows.Count > 0)))
                            {
                                DataTable otableDados = new DataTable();

                                DataTable dataschema = dr.GetSchemaTable();
                                DataTable otableCampos = new DataTable();
                                otableCampos.Columns.Add("ColumnName", Type.GetType("System.String"));
                                otableCampos.Columns.Add("DataType", Type.GetType("System.String"));
                                DataColumn ocol = new DataColumn();
                                ocol.ColumnName = dataschema.Columns["ColumnSize"].ColumnName;
                                ocol.DataType = dataschema.Columns["ColumnSize"].DataType;
                                otableCampos.Columns.Add(ocol);

                                tabelanumero += 1;
                                dataSetSchema.Tables.Add(otableCampos);
                                dataSetSchema.Tables[dataSetSchema.Tables.Count - 1].TableName = "Schema" + tabelanumero.ToString();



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
                                    // mydatacolumn.
                                    otableDados.Columns.Add(mydatacolumn);
                                    DataRow orow = otableCampos.NewRow();
                                    orow["ColumnName"] = row["ColumnName"];
                                    orow["DataType"] = System.Type.GetType(row["DataType"].ToString());
                                    orow["ColumnSize"] = row["ColumnSize"];
                                    otableCampos.Rows.Add(orow);
                                }

                                // results.Add(Fields);

                                /*var cols = new List<string>();
                                for (var i = 0; i < dr.FieldCount; i++)
                                    cols.Add(dr.GetName(i));*/

                                if (dr.Read()) // primeiro registro
                                {
                                    DataRow orowInc = otableDados.NewRow();
                                    foreach (DataRow row in dataschema.Rows)
                                    {
                                        if ((dr[row["ColumnName"].ToString()] == DBNull.Value) && (row["DataType"].ToString() == "System.DateTime"))
                                        {
                                            orowInc[row["ColumnName"].ToString()] = DateTime.MinValue;
                                        }
                                        else orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                    }
                                    otableDados.Rows.Add(orowInc);
                                }
                                while (dr.Read())
                                {
                                    DataRow orowInc = otableDados.NewRow();
                                    foreach (DataRow row in dataschema.Rows)
                                    {
                                        orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                    }
                                    otableDados.Rows.Add(orowInc);
                                }
                                dataSet.Tables.Add(otableDados);
                                result.Add(dataSetSchema);
                                result.Add(dataSet);

                                dr.NextResult();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // var obj = new List<object>();
                // obj.Add("Erro Sql");
                //resultmulti.Add(obj);
                throw ex;
            }
            return result;
        }


        public int SelectStoreProcedureExecuteNoQuery(string query)
        {
            int retorno = -1;
            try
            {
                Dictionary<string, string> nomes_SP = StoreProcedures.Nomes_SP();
                Dictionary<string, Dictionary<string, SqlDbType>> storeProcedures = StoreProcedures.ListaStoreProcedure();
                Dictionary<string, object> Values = StoreProcedures.decodifiqueParam(query);
                // o id da store procedure deve estar contido na query
                if (!Values.ContainsKey("SP_NUMERO")) return retorno;
                string SP_id = Values["SP_NUMERO"].ToString();

                if (!storeProcedures.ContainsKey(SP_id)) return retorno;
                var parametros_SP = storeProcedures[SP_id];

                if (!nomes_SP.ContainsKey(SP_id)) return retorno;
                string nome_SP = nomes_SP[SP_id];


                // Int16 pesquisaCount = 0;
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
                        retorno = Convert.ToInt32(command.ExecuteScalar());

                    }
                    catch { }
                    return retorno;

                }

            }
            catch { return retorno; }
        }




        // Store Procedure retorna DataSet
        public List<DataSet> SelectStoreProcedureCSharp(string query)
        {
            
            DataSet dataSet = new DataSet();
            DataSet dataSetSchema = new DataSet();
            List<DataSet> result = new List<DataSet>();
            
           
            try
            {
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


                // Int16 pesquisaCount = 0;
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
                        int tabelanumero = 0;
                        using (SqlDataReader dr = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {


                            while ((dr.HasRows) || ((dr.GetSchemaTable() != null) && (dr.GetSchemaTable().Rows.Count > 0)))
                            {
                                DataTable otableDados = new DataTable();
                              

                                DataTable dataschema = dr.GetSchemaTable();

                                DataTable otableCampos = new DataTable();
                                otableCampos.Columns.Add("ColumnName", Type.GetType("System.String"));
                                otableCampos.Columns.Add("DataType", Type.GetType("System.String"));
                                DataColumn ocol = new DataColumn();
                                ocol.ColumnName = dataschema.Columns["ColumnSize"].ColumnName;
                                ocol.DataType = dataschema.Columns["ColumnSize"].DataType;
                                otableCampos.Columns.Add(ocol);

                                tabelanumero += 1;
                                dataSetSchema.Tables.Add(otableCampos);
                                dataSetSchema.Tables[dataSetSchema.Tables.Count - 1].TableName = "Schema" + tabelanumero.ToString();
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
                                    DataRow orow = otableCampos.NewRow();
                                    orow["ColumnName"] = row["ColumnName"];
                                    orow["DataType"] = System.Type.GetType(row["DataType"].ToString());
                                    orow["ColumnSize"] = row["ColumnSize"];
                                    // mydatacolumn.
                                    otableDados.Columns.Add(mydatacolumn);
                                    otableCampos.Rows.Add(orow);
                                }

                                if (dr.Read()) // primeiro registro Lido (isto para consertar o problema do desearialize DATASET) quando 1 registro tem um campo datetime null
                                {
                                    DataRow orowInc = otableDados.NewRow();
                                    foreach (DataRow row in dataschema.Rows)
                                    {
                                        if ((dr[row["ColumnName"].ToString()] == DBNull.Value) && (row["DataType"].ToString() == "System.DateTime"))
                                        {
                                            orowInc[row["ColumnName"].ToString()] = DateTime.MinValue;
                                        }
                                        else orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                    }
                                    otableDados.Rows.Add(orowInc);
                                }

                                while (dr.Read())
                                {
                                    DataRow orowInc = otableDados.NewRow();
                                    foreach (DataRow row in dataschema.Rows)
                                    {
                                        orowInc[row["ColumnName"].ToString()] = dr[row["ColumnName"].ToString()];
                                    }
                                    otableDados.Rows.Add(orowInc);
                                }

                                dataSet.Tables.Add(otableDados);

                                result.Add(dataSetSchema);
                                result.Add(dataSet);

                                dr.NextResult();
                            }
                        }

                    }
                    catch (Exception e)
                    {

                    }

                }
            }
            catch (Exception ex)
            {
                // var obj = new List<object>();
                // obj.Add("Erro Sql");
                //resultmulti.Add(obj);
                throw ex;
            }
            return result;
        }




        public int Insere(string query)
        {
            int result = 0;

            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        sqlCon.Open();
                        result = (int) cmd.ExecuteScalar();

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



            return result;
        }

        public int GraveAltere(string query)
        {
            int result = 0;

            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        sqlCon.Open();
                        result = cmd.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



            return result;
        }


        /// retornando no formato geral
        private Dictionary<string, object> SerializeRow(IEnumerable<string> cols,
                                                        SqlDataReader reader)
        {
            var result = new Dictionary<string, object>();
            foreach (var col in cols)
                result.Add(col, reader[col]);
            return result;
        }

        private Dictionary<string, object> SerializeRowExcel(IEnumerable<string> cols,
                                                        OleDbDataReader reader)
        {
            var result = new Dictionary<string, object>();
            foreach (var col in cols)
                result.Add(col, reader[col]);
            return result;
        }




        public IEnumerable<Dictionary<string, object>> SelectDB(string query)
        {
            var results = new List<Dictionary<string, object>>();
            try
            {
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                var sele = query;
                using (var sqlCon = new SqlConnection(ConnectionPath))
                {
                    using (SqlCommand cmd = new SqlCommand(sele, sqlCon))
                    {
                        sqlCon.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            var cols = new List<string>();
                            for (var i = 0; i < dr.FieldCount; i++)
                                cols.Add(dr.GetName(i));

                            while (dr.Read())
                                results.Add(SerializeRow(cols, dr));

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
        public IEnumerable<Dictionary<string, object>> SelectExcel(string pathToExcel, string sheetName)
        {

            //pathToExcel = @"C:\temp\file.xlsx";
            //sheetName = "sheetOne";

            //This connection string works if you have Office 2007+ installed and your 
            //data is saved in a .xlsx file
           // ; IMEX = 1; HDR ={ 0}
            var connectionString = String.Format(@"
            Provider=Microsoft.ACE.OLEDB.12.0;
            Data Source={0};
            Extended Properties='Excel 12.0 Xml;HDR=YES;'
                  ", pathToExcel);

            // HDR=YES primeira coluna são nomes do campo
            // "HDR=Yes;" indicates that the first row contains columnnames, not data. "HDR=No;" indicates the opposite.


            //connectionString ="Provider = Microsoft.ACE.OLEDB.12.0; " +
            //    "Data Source = C:\\eSocial\\nossastabelas\\tabela_Rubricas.xlsx; " +
            //    "Extended Properties = 'Excel 12.0 Xml;HDR=YES' ";
            ////Provider = Microsoft.ACE.OLEDB.12.0; Data Source = { 0 }; Extended Properties = 'Excel 8.0;HDR=YES'"/

            var results = new List<Dictionary<string, object>>();
            try
            {
                string ConnectionPath = connectionString;
                //var sele = query;
                //var cmd = conn.CreateCommand();
                var sele = String.Format(
                    @"SELECT [{0}$].* FROM [{0}$]",
                    sheetName
                    );
               // sele = @"SELECT * FROM [Table_3$]";
               // sele = "SELECT['Contatos Software$'].* FROM['Contatos Software$']";
                //  sele = @"SELECT * FROM [Planilha1$]";

                // sele = "SELECT * FROM `Planilha1$`";
                using (var sqlCon = new OleDbConnection(ConnectionPath))
                {
                    using (OleDbCommand cmd = new OleDbCommand(sele, sqlCon))
                    {
                        sqlCon.Open();
                        

                        using (OleDbDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            var cols = new List<string>();
                            for (var i = 0; i < dr.FieldCount; i++)
                                cols.Add(dr.GetName(i));

                            while (dr.Read())
                                results.Add(SerializeRowExcel(cols, dr));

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





//function FieldTypeToInt(tipo: TFieldType): integer;
//begin
//  case tipo of
//    ftUnknown:
//      result := 0;
//    ftstring:
//      result := 1;
//    ftSmallInt:
//      result := 2;
//    ftInteger:
//      result := 3;
//    ftWord:
//      result := 4; // 0..4
//    ftBoolean:
//      result := 5;
//    ftFloat:
//      result := 6;
//    ftCurrency:
//      result := 7;
//    ftBCD:
//      result := 8;
//    ftDate:
//      result := 9;
//    ftTime:
//      result := 10;
//    ftDateTime:
//      result := 11; // 5..11
//    ftBytes:
//      result := 12;
//    ftVarBytes:
//      result := 13;
//    ftAutoInc:
//      result := 14;
//    ftBlob:
//      result := 15;
//    ftMemo:
//      result := 16;
//    ftGraphic:
//      result := 17;
//    ftFmtMemo:
//      result := 18; // 12..18
//    ftParadoxOle:
//      result := 19;
//    ftDBaseOle:
//      result := 20;
//    ftTypedBinary:
//      result := 21;
//    ftCursor:
//      result := 22;
//    ftFixedChar:
//      result := 23;
//    ftWideString:
//      result := 24; // 19..24
//    ftLargeint:
//      result := 25;
//    ftADT:
//      result := 26;
//    ftArray:
//      result := 27;
//    ftReference:
//      result := 28;
//    ftDataSet:
//      result := 29;
//    ftOraBlob:
//      result := 30;
//    ftOraClob:
//      result := 31; // 25..31
//    ftVariant:
//      result := 32;
//    ftInterface:
//      result := 33;
//    ftIDispatch:
//      result := 34;
//    ftGuid:
//      result := 35;
//    ftTimeStamp:
//      result := 36;
//    ftFMTBCD:
//      result := 37; // 32..37
//    ftFixedWideChar:
//      result := 38;
//    ftWideMemo:
//      result := 39;
//    ftOraTimeStamp:
//      result := 40;
//    ftOraInterval:
//      result := 41; // 38..41
//    ftLongWord:
//      result := 42;
//    ftShortint:
//      result := 43;
//    ftByte:
//      result := 44;
//    ftExtended:
//      result := 45;
//    ftConnection:
//      result := 46;
//    ftParams:
//      result := 47;
//    ftStream:
//      result := 48; // 42..48
//    ftTimeStampOffset:
//      result := 49;
//    ftObject:
//      result := 50;
//    ftSingle:
//      result := 51;
//  end;
