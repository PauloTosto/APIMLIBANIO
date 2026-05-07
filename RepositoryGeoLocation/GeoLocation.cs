using ApiMLSA10.Configuration;
using ApiMLSA10.Core;
using ApiMLSA10.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.RepositoryGeoLocation
{
    public class GeoLocation: IGeoLocation
    {
        private readonly ConnectionStrings connectionStrings;
        public GeoLocation(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public GeoLocationDados GetGeoLocationDados(int id, string param)
        {
            GeoLocationDados results = new GeoLocationDados();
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

                        /*
                         * 
                        0 public List<GeoSetor> geoSetores { get; set; }
                        1 public List<QuadraArea> quadraAreas { get; set; }
                        2 public List<QuadraGeoLocation> quadraGeoLocations { get; set; }
       
                        
                        */

                        int nsele = 0;
                        // 12 selects 
                        // 
                        while ((dr.HasRows))
                        {
                            while (dr.Read())
                            {
                                if (nsele == 0)
                                {
                                    GeoSetor objeto = new GeoSetor(dr);
                                    results.geoSetores.Add(objeto);
                                }
                                else
                                if (nsele == 1) 
                                {
                                    QuadraArea objeto = new QuadraArea(dr);
                                    results.quadraAreas.Add(objeto);
                                }
                                else
                                if (nsele == 2) 
                                {
                                    QuadraGeoLocation objeto = new QuadraGeoLocation(dr);
                                    results.quadraGeoLocations.Add(objeto);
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

    }
}
