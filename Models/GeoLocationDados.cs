using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    public class GeoLocationDados
    {
        public List<GeoSetor> geoSetores { get; set; }
        public List<QuadraArea> quadraAreas { get; set; }
        public List<QuadraGeoLocation> quadraGeoLocations { get; set; }
        public GeoLocationDados()
        {
            geoSetores = new List<GeoSetor>();
            quadraAreas = new List<QuadraArea>();
            quadraGeoLocations = new List<QuadraGeoLocation>();
        }

    }
    public class GeoSetor
    {
        public string Setor { get; set; }
        public string Descri { get; set; }
        public GeoSetor()
        { }
        public GeoSetor(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["SETOR"].ToString();
                this.Descri = dr["DESCRI"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class QuadraArea
    {
        //[Key]
        // public int Id { get; set; }
        // public int Id_Server { get; set; }
        public string Setor { get; set; }
        public string Quadra { get; set; }
        public string Gleba { get; set; }
        public int Filtro { get; set; } // 1 - Select 2- Saf  4 -NSelect
        public double TotArea { get; set; }
        public QuadraArea()
        { }
        public QuadraArea(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["SETOR"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                this.Gleba = dr["GLEBA"].ToString();
               if (!(Convert.IsDBNull(dr["FILTRO"])))
                {
                    this.Filtro = Convert.ToInt32(dr["Filtro"]);
                }
                this.TotArea = Convert.ToDouble(dr["TotArea"]);
             
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class QuadraGeoLocation
    {
        public int Id { get; set; }
        // public int Id_Server { get; set; }
        public string Quadra { get; set; }
        public int Posicao { get; set; }
        public string Descri { get; set; }
        public DateTime Date_Geo { get; set; }
        public decimal Orienta { get; set; }
        public decimal Lat { get; set; }
        public decimal Lon { get; set; }
        public decimal Alt { get; set; }
        public string Setor { get; set; }
        public QuadraGeoLocation()
        { }
        public QuadraGeoLocation(SqlDataReader dr)
        {
            try
            {
                this.Id = Convert.ToInt32(dr["Id"]);
                this.Quadra = dr["QUADRA"].ToString();
                this.Posicao = Convert.ToInt32(dr["Posicao"]);
                this.Descri = dr["DESCRI"].ToString();

                if (!(Convert.IsDBNull(dr["Date_Geo"])))
                {
                    this.Date_Geo = Convert.ToDateTime(dr["Date_Geo"]);
                }
                /*if (!(Convert.IsDBNull(dr["FILTRO"])))
                {
                    this.Filtro = Convert.ToInt32(dr["Filtro"]);
                }*/
                this.Orienta = Convert.ToDecimal(dr["Orienta"]);
                this.Lat = Convert.ToDecimal(dr["Lat"]);
                this.Lon = Convert.ToDecimal(dr["Lon"]);
                this.Alt = Convert.ToDecimal(dr["Alt"]);
                this.Setor = dr["SETOR"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }




    }

}
