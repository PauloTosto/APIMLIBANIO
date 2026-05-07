using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft;
using ApiMLSA10.Folha;
using System.Data.OleDb;
using ApiMLSA10.Core;
using ApiMLSA10.Models;
using System.Globalization;

namespace ApiMLSA10.RepositoryPlantas
{
    public class DBPlantas : IDBPlantas
    {
        private readonly ConnectionStrings connectionStrings;
        public DBPlantas(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public CadastroClones ClonesCadastro(string query)
        {
            var results = new CadastroClones();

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
                string ConnectionPath = connectionStrings.PLANTASDADOS;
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
                        results.Clones = new List<DadosClone>();


                        // results.Add(api_Cacau_Setores);
                        int nsele = 0;
                        // 4 selects 
                        // 
                        // while ((dr.HasRows))
                        // {
                        while (dr.Read())
                        {
                            if (nsele == 0)
                            {
                                DadosClone clone = new DadosClone();
                                clone.id = Convert.ToInt32(dr["ID"]);
                                clone.COD = dr["COD"].ToString();
                                clone.NOME = dr["NOME"].ToString();
                                clone.VARIEDADE = Convert.ToInt32(dr["VARIEDADE"]);
                                clone.COR = Convert.ToInt32(dr["COR"]);
                                clone.CORFRENTE = Convert.ToInt32(dr["CORFRENTE"]);
                                clone.CORFUNDO = Convert.ToInt32(dr["CORFUNDO"]);
                                clone.ESTILO = Convert.ToInt32(dr["ESTILO"]);
                                results.Clones.Add(clone);
                            }
                            /* else
                            if (nsele == 1)
                             {
                                 //results.SetorAreaPlantio.
                                 DadosSetores setores = new DadosSetores();
                                 //setores.cadastrais
                                 setores.id = dr["Setor"].ToString();
                                 setores.cadastrais.Descricao = dr["Descricao"].ToString();
                                 setores.cadastrais.Setor = dr["Setor"].ToString();
                                 setores.cadastrais.Area = Convert.ToDouble(dr["Area"]);
                                 setores.cadastrais.Densidade = Convert.ToDouble(dr["Densidade"]);
                                 setores.cadastrais.Novas = Convert.ToDouble(dr["Novas"]);
                                 setores.cadastrais.Adultas = Convert.ToDouble(dr["Adultas"]);
                                 setores.cadastrais.Totplantio = Convert.ToDouble(dr["totplantio"]);

                                 results.Setores.Add(setores);
                             }
                             else
                            if (nsele == 2)
                             {
                                 foreach (DadosSetores setores in results.Setores)
                                 {
                                     if (setores.cadastrais.Setor == dr["Setor"].ToString())
                                     {
                                         setorProducao osetorProducao = new setorProducao();
                                         // osetorProducao.Setor = dr["Setor"].ToString();
                                         osetorProducao.NPeriodo = Convert.ToInt16(dr["NPeriodo"]);
                                         osetorProducao.TotNQuant = Convert.ToDouble(dr["TotNQuant"]);
                                         osetorProducao.AcumProd = Convert.ToDouble(dr["AcumProd"]);
                                         // osetorProducao.AcumPrev = Convert.ToDouble(dr["AcumPrevisto"]);
                                         setores.cadastrais.geraisCacau.SetoresProducao.Add(osetorProducao);
                                     }
                                 }

                             }
                             else
                            if (nsele == 3)
                             {
                                 foreach (DadosSetores setores in results.Setores)
                                 {
                                     if (setores.cadastrais.Setor == dr["Setor"].ToString())
                                     {

                                         setorEmCurso osetorEmCurso = new setorEmCurso();
                                         // osetorEmCurso.Setor = dr["Setor"].ToString();
                                         osetorEmCurso.NPeriodo = Convert.ToInt16(dr["NPeriodo"]);
                                         osetorEmCurso.Previsto = Convert.ToDouble(dr["Previsto"]);
                                         osetorEmCurso.GrupoProd = Convert.ToInt16(dr["GrupoProd"]);
                                         osetorEmCurso.GrupoDesc = dr["GrupoDesc"].ToString();
                                         setores.cadastrais.geraisCacau.SetoresEmCurso.Add(osetorEmCurso);
                                     }
                                 }
                             }
                             */
                        }
                        //nsele += 1;
                        // dr.NextResult();

                        //    }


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
        public DadosPlantas GetDadosPlantas(int id, string param)
        {
            DadosPlantas results = new DadosPlantas();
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
                string ConnectionPath = connectionStrings.PLANTASDADOS;
                //   var sele = query;
                string osetor = "-1";
                string oquadra = "-1";
                int ofila = -1;
                Int32 numplanta = -1;
                Setor setor = null;
                Quadra quadra = null;
                Fila fila = null;
                //PlantaPt planta = null;
               // Clone clone = null;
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
                        results.setores = new List<Setor>();
                        
                        bool NaoFim = dr.Read();
                        while (NaoFim)
                        {
                            osetor = dr["SETOR"].ToString();
                            if (setor != null)
                            {
                                setor.quadrasCount = setor.quadras.Count();
                            }
                            setor = new Setor();
                            setor.setor = dr["SETOR"].ToString();
                            setor.descr = dr["DESCR"].ToString();
                            results.setores.Add(setor);
                            while ((NaoFim) && (osetor == dr["SETOR"].ToString()) )
                            {
                                oquadra = dr["QUADRA"].ToString();
                                if (quadra != null)
                                {
                                    quadra.filasCount = quadra.filas.Count();
                                }
                                quadra = new Quadra();
                                quadra.quadra = dr["QUADRA"].ToString();
                                setor.quadras.Add(quadra);
                                while ((NaoFim) && (osetor == dr["SETOR"].ToString()) &&
                                    (oquadra == dr["QUADRA"].ToString()))
                                {
                                    ofila = Convert.ToInt32(dr["IDFILA"]);
                                    if (fila != null)
                                    {
                                        fila.plantasCount = fila.plantas.Count();
                                    }


                                    fila = new Fila();
                                    fila.idFila = Convert.ToInt32(dr["IDFILA"]);
                                    quadra.filas.Add(fila);
                                    ofila = Convert.ToInt32(dr["IDFILA"]);
                                    while ((NaoFim) && (osetor == dr["SETOR"].ToString()) && (oquadra == dr["QUADRA"].ToString())
                                        && (ofila == Convert.ToInt32(dr["IDFILA"])))
                                    {
                                        numplanta = Convert.ToInt32(dr["numplanta"]);
                                        PlantaPt planta2 = new PlantaPt();
                                        planta2.numPlanta = Convert.ToInt32(dr["NUMPLANTA"]);
                                        planta2.cultura = dr["CULTURA"].ToString();
                                        planta2.idPlanta = Convert.ToInt32(dr["IDPLANTA"]);
                                        planta2.copa = Convert.ToInt32(dr["Copa"]);
                                        if (!(Convert.IsDBNull(dr["DCADASTRO"])))
                                        {
                                            planta2.dCadastro = Convert.ToDateTime(dr["DCADASTRO"]);
                                        }
                                        
                                        fila.plantas.Add(planta2);

                                        while ((NaoFim) && 
                                            (osetor == dr["SETOR"].ToString()) && 
                                            (oquadra == dr["QUADRA"].ToString())
                                            && (ofila == Convert.ToInt32(dr["IDFILA"])) &&
                                        (numplanta == Convert.ToInt32(dr["NUMPLANTA"])))
                                        {

                                            if ((planta2.cavalo == null) && (!Convert.IsDBNull(dr["CAVALOIDVARIED"])))
                                            {
                                                planta2.cavalo = new Cavalo();
                                                if (!(Convert.IsDBNull(dr["dDesmame"])))
                                                {
                                                    planta2.cavalo.dDesmame = Convert.ToDateTime(dr["dDesmame"]);
                                                }
                                                if (!(Convert.IsDBNull(dr["CAVALODMORTE"])))
                                                {
                                                    planta2.cavalo.dMorte = Convert.ToDateTime(dr["CAVALODMORTE"]);
                                                }
                                                if (!(Convert.IsDBNull(dr["DPLANTIO"])))
                                                {
                                                    planta2.cavalo.dPlantio = Convert.ToDateTime(dr["DPLANTIO"]);
                                                }
                                                planta2.cavalo.idVaried = Convert.ToInt32(dr["CAVALOIDVARIED"]);
                                            }
                                            if (!Convert.IsDBNull(dr["CLONEIDVARIED"]))
                                            {
                                                Clone clone = new Clone();
                                                clone.basal = dr["BASAL"].ToString();
                                                clone.idVaried = Convert.ToInt32(dr["CLONEIDVARIED"]);
                                                clone.idClone = Convert.ToInt32(dr["CLONEIDCLONE"]);
                                                if (!(Convert.IsDBNull(dr["DENXERTO"])))
                                                {
                                                    clone.dEnxerto = Convert.ToDateTime(dr["DENXERTO"]);
                                                }
                                                if (!(Convert.IsDBNull(dr["CLONEDMORTE"]) ))
                                                {
                                                    clone.dMorte = Convert.ToDateTime(dr["CLONEDMORTE"]);
                                                }
                                                planta2.clones.Add(clone);
                                            }
                                            NaoFim = dr.Read();
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            results.totalitems = results.setores.Count();
            for (int i = 0; i < results.totalitems; i++)
            {
                results.setores[i].quadrasCount = results.setores[i].quadras.Count();
            }
            return results;
        }



    }
}
/*
          * dados
          * pl.setor,pl.quadra,pl.idfila,
            pl.numplanta, DCADASTRO,CULTURA,
           cv.IdVaried as CavaloIdVaried,dplantio, ddesmame ,
           Cl.IdVaried as CloneIdVaried, denxerto,  basal,   
           dbo.IdadeAnos(@dataatual,dplantio) as cavAnos,  dbo.IdadeAnos(@dataatual,DEnxerto) as EnxAnos,  dbo.IdadeAnos(@dataatual,DDesmame) as DesmameAnos,
           pl.IdPlanta, pl.Copa,cv.DMorte cavaloDMorte,
            cl.IdClone as CloneIdClone, cl.DMorte as cloneDMorte
          */
