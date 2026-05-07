using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System;
using ApiMLSA10.Configuration;
using System.Collections;
using System.Data;

//using System.Data.SqlClient;

namespace ApiMLSA2021.Core
{
    public static class EsquemaBancoDados
    {
        public static Dictionary<string, Dictionary<string, SqlDbType>> ProcessarEsquemaBancoDados(SqlConnection conexao, string name) // Renamed method to avoid conflict with class name  
        {


            Dictionary<string, Dictionary<string, SqlDbType>> resultado = new Dictionary<string, Dictionary<string, SqlDbType>>();
            string queryString = "SELECT   OBJECT_NAME(p.object_id) AS ProcedureName, " +
                     " pm.name AS ParameterName,   pm.system_type_id AS ParameterDataType," +
                     " pm.parameter_id AS ParameterOrder , ty.name as nometipo " +
                     " FROM  sys.procedures p JOIN  sys.parameters pm ON p.object_id = pm.object_id " +
                     " JOIN sys.types ty On pm.user_type_id = ty.user_type_id "+
                         " where p.name = '"+name+"' ORDER BY " + " ProcedureName, ParameterOrder;";
            IList<Dictionary<string, Object>> retorno = new List<Dictionary<string, Object>>();
            using (SqlConnection connection =   conexao)
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(queryString, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        retorno = SqlDataReaderExtensions.ToListDictionary(reader);
                        // Process the schemaTable to get information about tables, columns, etc.  
                    }
                }
            }
            if (retorno == null || retorno.Count == 0)
            {
                return resultado;
            }
            foreach (var item in retorno)
            {
                if (item.ContainsKey("ParameterDataType"))
                {
                    item["ParameterDataType"] = item["nometipo"].ToString().Substring(0, 1).ToUpper()
                        + item["nometipo"].ToString().Substring(1);
                }
            }
            string nomeProcedimento = retorno[0]["ProcedureName"].ToString();
            resultado.Add(nomeProcedimento ,new Dictionary<string, SqlDbType>()  );
            Dictionary<string, SqlDbType> parametro = new Dictionary<string, SqlDbType>();
            foreach (var item in retorno)
            {
                if (!item.ContainsKey("ParameterName") || !item.ContainsKey("ParameterDataType"))
                {
                    continue; // Skip if the keys are not present
                }
                SqlDbType parce = SqlDbType.Udt; // Default value in case of failure
                try
                
                {
                    var itemName = item["ParameterDataType"].ToString();
                    parce = (SqlDbType)Enum.Parse(typeof(SqlDbType), itemName, true);

                }
                catch (Exception e)
                {
                    var itemName = item["ParameterDataType"].ToString();
                    parce = (SqlDbType)Enum.Parse(typeof(SqlDbType), itemName, true);

                   
                }
               
                parametro.Add(item["ParameterName"].ToString(), parce);
            }
            resultado[nomeProcedimento] = parametro; 
            return resultado;

            // Fix the problematic line by converting ICollection to a List before accessing First()
            
        }
    }

    public static class SqlDataReaderExtensions
    {
        public static List<Dictionary<string, object>> ToListDictionary(SqlDataReader reader)
        {
            var result = new List<Dictionary<string, object>>();

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var columnName = reader.GetName(i);
                    var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    row[columnName] = value;
                }

                result.Add(row);
            }

            return result;
        }
    }

}
