using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;


namespace ApiMLSA10.Models
{
    public class SetoresDataAccessLayer
    {
    // TODO: substituir conexao hardcoded por leitura via IConfiguration / appsettings.Development.json
    string connectionString = "Server=__HOST__;Database=MLIBANIODADOS;User ID=apimlsa;password=__SET_PASSWORD_HERE__;MultipleActiveResultSets=true";
    //To View all employees details
    public IEnumerable<Setores> GetAllSetoresCentro()
    {
      try
      {
        List<Setores> lstSetores = new List<Setores>();
        using (SqlConnection con = new SqlConnection(connectionString))
        {

          string sqlstring =
            "Select _set.cod _setCOD, _set.descri _setDESCRI, _set.Id _setID, _set.FIM _setFIM, _set.INICIO _setINICIO,"+
            " _gle.id _gleID, _gle.cod _gleCOD, _gle.DESCRI _gleDESCRI, _gle.INICIO _gleINICIO FROM Setores " +
            " as _set left join GLEBAS as _gle on(_set.cod = _gle.SETOR) and(_gle.fim is null) " +
             " where _set.fim is null order by _set.cod,_gle.COD  ";
          SqlCommand cmd = new SqlCommand(sqlstring, con);
          //    cmd.CommandType = CommandType.StoredProcedure;
          con.Open();
          SqlDataReader rdr = cmd.ExecuteReader();
          bool fim;
          fim = rdr.Read();
          while (fim)
          {
            Setores setor = new Setores();
            setor.ID = Convert.ToInt32(rdr["_setId"]);
            setor.Cod = rdr["_SetCod"].ToString();
            setor.SetorDescri = rdr["_SetDescri"].ToString();
            if (!(rdr["_setINICIO"] is DBNull))
                setor.Inicio = Convert.ToDateTime(rdr["_setINICIO"]);
            setor.centros = new List<Centros>();
            while ((fim) && (setor.ID == Convert.ToInt32(rdr["_setId"])) )
            {
              if (!(rdr["_gleID"] is DBNull))
              {
                Centros centro = new Centros();
                centro.ID = Convert.ToInt32(rdr["_gleId"]);
                centro.Cod = rdr["_gleCod"].ToString();
                centro.Descri = rdr["_gleDescri"].ToString();
                if (!(rdr["_gleINICIO"] is DBNull))
                  centro.Inicio = Convert.ToDateTime(rdr["_gleINICIO"]);
                setor.centros.Add(centro);
              }
              //if (fim)
              fim = rdr.Read();
            }

            lstSetores.Add(setor);
          }
          con.Close();
        }
        return lstSetores;
      }
      catch
      {
        throw;
      }
    }

  }
}
