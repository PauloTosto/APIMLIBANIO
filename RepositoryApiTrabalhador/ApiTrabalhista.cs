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
using ApiMLSA10.Models;
using System.Data.OleDb;




namespace ApiMLSA10.RepositoryApiTrabalhador
{
    public class ApiTrabalhista : IApiTrabalhista
    {
        private readonly ConnectionStrings connectionStrings;
        public ApiTrabalhista(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public IEnumerable<Trab_Api> TrabalhadoresApi(string query)
        {
            try
            {
                
                List<Trab_Api> lsttrabalhador = new List<Trab_Api>();

                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                using (SqlConnection con = new SqlConnection(ConnectionPath))
                {
                    string filtro = "";
                    if (query != "")
                    { filtro = " and (NOMECAD LIKE  '%" + query.ToUpper() + "%') "; }

                    string sqlstring =
                      "SELECT CLTCAD.ID as Id, CLTCAD.CODCAD as Codigo, NOMECAD as Nome," +
                      "SEXO as genero, CPF, ADMI, DEMI, CLTCAD.NASC, GLECAD, " +
                      "faz.COD setorCod, faz.DESCRI as setorDescri, " +
                             " fil.NOME as fil_nome, fil.NASC as fil_nasc," +
                             "mensalista,cod_admi," +
                             " fil.DATA_CAD as fil_data_cad, fil.id as fil_Id " +
                     " FROM CLTCAD inner join SETORES as faz on(faz.cod = setor) " +
                     " left join CLTFILHO as fil on(fil.codcad = cltcad.CODCAD) WHERE " +
                     " (PRAZO is null) and(DEMI is null) " + filtro +

                     " ORDER BY cltcad.CODCAD ";


                    SqlCommand cmd = new SqlCommand(sqlstring, con);
                    //    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    bool controla_read = rdr.Read();
                    while (controla_read)
                    {
                        Trab_Api trabalhador = new Trab_Api();
                        // trabalhador.Id = Convert.ToInt32(rdr["Id"]);
                        trabalhador.Id = rdr["Id"].ToString();

                        trabalhador.dadosgerais = new DadosGerais();
                        trabalhador.dadosgerais.dadosPessoais = new DadosPessoais();
                        trabalhador.dadosgerais.lotado = new Locado();
                        trabalhador.dadosgerais.admissao = new Admissao();
                        // trabalhador.dadosgerais.demissao = new Demissao();

                        trabalhador.dadosgerais.dadosPessoais.Nome = rdr["Nome"].ToString();
                        trabalhador.dadosgerais.dadosPessoais.Codigo = rdr["Codigo"].ToString();
                        trabalhador.dadosgerais.dadosPessoais.Genero = rdr["genero"].ToString();
                        trabalhador.dadosgerais.lotado.Setor = rdr["setorCod"].ToString();
                        trabalhador.dadosgerais.lotado.Centro = rdr["Glecad"].ToString();
                        trabalhador.dadosgerais.lotado.NomeSetor = rdr["setorDescri"].ToString();


                        // trabalhador.Cpf = rdr["Cpf"].ToString();
                        if (!(rdr["Nasc"] is DBNull))
                            trabalhador.dadosgerais.dadosPessoais.Nasc = Convert.ToDateTime(rdr["Nasc"]);
                        if (!(rdr["Admi"] is DBNull))
                            trabalhador.dadosgerais.admissao.Admi = Convert.ToDateTime(rdr["Admi"]);

                        trabalhador.dadosgerais.admissao.Mensalista = rdr["mensalista"].ToString();
                        trabalhador.dadosgerais.admissao.Cod_Admi = rdr["cod_admi"].ToString();
                        // if (!(rdr["Demi"] is DBNull))
                        // trabalhador.dadosgerais.demissao.Demi = Convert.ToDateTime(rdr["Demi"]);

                        bool controla2 = (!Convert.IsDBNull(rdr["fil_nome"]));
                        if (controla2)
                            trabalhador.dadosgerais.filhos = new List<Filho>();
                        while ((controla_read) && (!Convert.IsDBNull(rdr["fil_nome"])) && (trabalhador.Id == rdr["Id"].ToString()))
                        {
                            Filho filho = new Filho();
                            filho.Nome = rdr["fil_nome"].ToString();
                            if (!(rdr["fil_nasc"] is DBNull))
                                filho.Nasc = Convert.ToDateTime(rdr["fil_nasc"]);
                            if (!(rdr["fil_data_cad"] is DBNull))
                                filho.Data_Cad = Convert.ToDateTime(rdr["fil_data_cad"]);

                            filho.Id = Convert.ToInt32(rdr["fil_id"]);

                            trabalhador.dadosgerais.filhos.Add(filho);
                            controla_read = rdr.Read();
                        }
                        lsttrabalhador.Add(trabalhador);

                        if (!controla2)
                        {
                            controla_read = rdr.Read();
                        }

                    }
                    con.Close();
                }
                return lsttrabalhador;
            }
            catch
            {
                throw;
            }
        }

        
        //To Add new trabalhador record 
        public int AddTrabalhador(Trab trabalhador)
        {
            int result = -1;
            try

            {
                string strinclui = ConstruaInclusao(trabalhador, "CLTCAD");

                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                using (SqlConnection con = new SqlConnection(ConnectionPath))
                {
                    SqlCommand cmd = new SqlCommand(strinclui, con);
                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@Name", trabalhador.Name);
                    //cmd.Parameters.AddWithValue("@Gender", trabalhador.Gender);
                    //cmd.Parameters.AddWithValue("@Department", trabalhador.Department);
                    //cmd.Parameters.AddWithValue("@City", trabalhador.City);
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                    con.Close();
                }
                return result;  // retorna o ID novo se for bem sucedido
            }
            catch
            {
                throw;
            }
        }
        //To Update the records of a particluar trabalhador
        private string ponhaData(string campo, DateTime data)
        {
            string result = " " + campo + " = NULL ";
            if ((data == null) || (data.Year < 2))
                return result;
            result = " " + campo + " = '" + data.ToString("yyyy-MM-dd") + "' ";
            return result;
        }
        private string ponhaData(DateTime data)
        {
            string result = "NULL";
            if ((data == null) || (data.Year < 2))
                return result;
            result = "'" + data.ToString("yyyy-MM-dd") + "'";
            return result;
        }


        public int UpdateTrabalhador(Trab trabalhador)
        {
            try
            {
                /* trabalhador.Nome = rdr["Nome"].ToString();
                    trabalhador.Genero = rdr["genero"].ToString();
                    trabalhador.Setor = rdr["setorDescri"].ToString();
                    trabalhador.Cpf = rdr["Cpf"].ToString();*/

                string strupdate = "Update CLTCAD " +
                   " set NOMECAD = '" + trabalhador.Nome + "' ," +
                    " Sexo = '" + trabalhador.Genero + "' ," +
                    " Setor = '" + trabalhador.Setor + "' ," +
                    " Cpf = '" + trabalhador.Cpf + "', " +
                    ponhaData("Nasc", trabalhador.Nasc) + ", " +
                    ponhaData("Admi", trabalhador.Admi) + ", " +
                    ponhaData("Demi", trabalhador.Demi) + " " +
                    " WHERE ID = " + trabalhador.Id.ToString();
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                using (SqlConnection con = new SqlConnection(ConnectionPath))
                {
                    SqlCommand cmd = new SqlCommand(strupdate, con);
                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@EmpId", trabalhador.ID);
                    //cmd.Parameters.AddWithValue("@Name", trabalhador.Name);
                    //cmd.Parameters.AddWithValue("@Gender", trabalhador.Gender);
                    //cmd.Parameters.AddWithValue("@Department", trabalhador.Department);
                    //cmd.Parameters.AddWithValue("@City", trabalhador.City);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                return 1;
            }
            catch
            {
                throw;
            }
        }
        //Get the details of a particular trabalhador
        public Trab GetTrabalhadorData(int id)
        {
            try
            {
                Trab trabalhador = new Trab();
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                using (SqlConnection con = new SqlConnection(ConnectionPath))
                {
                    string sqlQuery = "SELECT  CLTCAD.ID as Id, CODCAD as Codigo, NOMECAD as Nome, " +
                      "SEXO as genero, CPF,  ADMI, DEMI, NASC, " +
                      "faz.COD setorCod, faz.DESCRI as setorDescri  " +
                      "FROM CLTCAD inner join SETORES as faz on(faz.cod = setor) WHERE CLTCAD.ID= " + id;
                    SqlCommand cmd = new SqlCommand(sqlQuery, con);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        trabalhador.Id = Convert.ToInt32(rdr["Id"]);
                        trabalhador.Nome = rdr["Nome"].ToString();
                        trabalhador.Genero = rdr["genero"].ToString();
                        trabalhador.Setor = rdr["setorCod"].ToString();
                        trabalhador.Cpf = rdr["Cpf"].ToString();
                        if (!(rdr["Nasc"] is DBNull))
                            trabalhador.Nasc = Convert.ToDateTime(rdr["Nasc"]);
                        if (!(rdr["Admi"] is DBNull))
                            trabalhador.Admi = Convert.ToDateTime(rdr["Admi"]);
                        if (!(rdr["Demi"] is DBNull))
                            trabalhador.Demi = Convert.ToDateTime(rdr["Demi"]);

                    }
                }
                return trabalhador;
            }
            catch
            {
                throw;
            }
        }
        //To Delete the record on a particular trabalhador
        public int DeleteTrabalhador(int id)
        {
            try
            {
                string strdelete = "DELETE FROM CLTCAD Where Id = " + id.ToString();
                string ConnectionPath = connectionStrings.MLIBANIODADOS;
                using (SqlConnection con = new SqlConnection(ConnectionPath))
                {
                    SqlCommand cmd = new SqlCommand(strdelete, con);
                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@EmpId", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                return 1;
            }
            catch
            {
                throw;
            }
        }

        private string ConstruaInclusao(Trab otrab, string tablename)
        {
            string result = "INSERT INTO " + tablename + " ( ";
            result = result + "NOMECAD, SEXO, Setor, Cpf,Nasc, Admi, Demi ) ";
            //OUTPUT INSERTED.ID
            result = result + " OUTPUT INSERTED.ID VALUES ( ";

            result = result + "'" + otrab.Nome + "', " +
              "'" + otrab.Genero + "', " +
              "'" + otrab.Setor + "', " +
              "'" + otrab.Cpf + "', " +
              ponhaData(otrab.Nasc) + ", " +
              ponhaData(otrab.Admi) + ", " +
              ponhaData(otrab.Demi) + " ) ";
            return result;
        }

    }




}

