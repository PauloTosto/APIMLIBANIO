using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ApiMLSA10.Models.TimacRelatorios;
using System.Data.OleDb;
using ApiMLSA10.Core;
using ApiMLSA10.Models;
using System.Globalization;
using ApiMLSA10.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ApiMLSA10.RepositoryLinhasTempo
{
    public class LinhaTempo: ILinhaTempo
    {
        private readonly ConnectionStrings connectionStrings;
        public LinhaTempo(IOptions<ConnectionStrings> options)
        {
            connectionStrings = options.Value;
        }

        public DadosLinhaTempo GetLinhaTempo(int id, string param)
        {
            DadosLinhaTempo results = new DadosLinhaTempo();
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
                        
                        0 public List<Servicos> ServicosCadastro { get; set; }
                        1 public List<Modelos> ModelosCadastro { get; set; }
                        2 public List<ServPadrao> ServPadCadastro { get; set; }
                        3 public List<SetoresCadastro> SetoresCadastro { get; set; }
                        4 public List<QuadrasAreas> QuadrasAreas { get; set; }
                        5 public List<DadosDetalhes> FolhaDetalheTrabCodSer { get; set; }
                        6 public List<DadosAgrupados> FolhaGeral { get; set; }
                        7 public List<InsumosUsados>   InsumosUsados { get; set; }
                        8 public List<CadastroInsumos> InsumosCadastro { get; set; }
                        9 public List<DadosProducao> ColheitaProduto { get; set; }
                       10 public List<TarefaProduto> TarefaProdutos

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
                                    Servicos servicos = new Servicos(dr);
                                    results.ServicosCadastro.Add(servicos);
                                }
                                else
                                if (nsele == 1)
                                {
                                    Modelos modelos = new Modelos(dr);
                                    results.ModelosCadastro.Add(modelos);
                                }
                                else
                                if (nsele == 2) //List<ServPadrao> ServPadCadastro
                                {
                                    ServPadrao objeto = new ServPadrao(dr);
                                    results.ServPadCadastro.Add(objeto);
                                }
                                else
                                if (nsele == 3) //<SetoresCadastro> SetoresCadastro
                                {
                                    SetoresCadastro objeto = new SetoresCadastro(dr);
                                    results.SetoresCadastro.Add(objeto);
                                }
                                else
                                if (nsele == 4) //<QuadrasAreas> QuadrasAreas
                                {
                                    QuadrasAreas objeto = new QuadrasAreas(dr);
                                    results.QuadrasAreas.Add(objeto);
                                }

                                else
                                if (nsele == 5) //<DadosDetalhes> FolhaDetalheTrabCodSer 
                                {
                                    DadosDetalhes objeto = new DadosDetalhes(dr);
                                    results.FolhaDetalheTrabCodSer.Add(objeto);
                                }
                                else
                                if (nsele == 6) //<DadosAgrupados> FolhaGeral 
                                {
                                    DadosAgrupados objeto = new DadosAgrupados(dr);
                                    results.FolhaGeral.Add(objeto);
                                }
                                else
                                if (nsele == 7) //c List<InsumosUsados>   InsumosUsados
                                {
                                    InsumosUsados objeto = new InsumosUsados(dr);
                                    results.InsumosUsados.Add(objeto);
                                }
                                else
                                if (nsele == 8) // <CadastroInsumos> InsumosCadastro
                                {
                                    CadastroInsumos objeto = new CadastroInsumos(dr);
                                    results.InsumosCadastro.Add(objeto);
                                }
                                else
                                if (nsele == 9) // <DadosProducao> ColheitaProduto
                                {
                                    DadosProducao objeto = new DadosProducao(dr);
                                    results.ColheitaProduto.Add(objeto);
                                }
                                else if (nsele == 10) // link tarefa produto
                                {
                                    TarefaProduto objeto = new TarefaProduto(dr);
                                    results.TarefaProdutos.Add(objeto);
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

        public Conformidade GetConformidades(int id, string param)
        {
            Conformidade results = new Conformidade();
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
                      0   List<GrpSolteiros> grpColheitaSolteiros { get; set; }
                      1   List<DetailGrpSolteiros> detailGrpColheitas { get; set; }
                      2  List<CaixasDescasadas> caixasDescasadas { get; set; }
                      3 List<GrpSolteiros> grpInsumosSolteiros { get; set; }
                      4  List<DetailGrpSolteiros> detailGrpInsumos { get; set; }
                      5  List<InsumosDescasados> insumosDescasados { get; set; }
                      6 List<InsumosDescasados> insumosNaoDefinidos { get; set; }

       
                        */

                        int nsele = 0;
                        // 11 selects 
                        // 
                        while ((dr.HasRows))
                        {
                            while (dr.Read())
                            {
                                if (nsele == 0)
                                {
                                    GrpSolteiros objeto = new GrpSolteiros(dr);
                                    results.grpColheitaSolteiros.Add(objeto);
                                }
                                else
                                if (nsele == 1)
                                {
                                    DetailGrpSolteiros objeto = new DetailGrpSolteiros(dr);
                                    results.detailGrpColheitas.Add(objeto);
                                }
                                else
                                if (nsele == 2) 
                                {
                                    CaixasDescasadas objeto = new CaixasDescasadas(dr);
                                    results.caixasDescasadas.Add(objeto);
                                }
                                else
                                if (nsele == 3) 
                                {
                                    GrpSolteiros objeto = new GrpSolteiros(dr);
                                    results.grpInsumosSolteiros.Add(objeto);
                                }
                                else
                                if (nsele == 4)  
                                {
                                    DetailGrpSolteiros objeto = new DetailGrpSolteiros(dr);
                                    results.detailGrpInsumos.Add(objeto);
                                }
                                else
                                if (nsele == 5) //
                                {
                                    InsumosDescasados objeto = new InsumosDescasados(dr);
                                    results.insumosDescasados.Add(objeto);
                                }
                                else
                               
                                if (nsele == 6) //c List<InsumosUsados>   InsumosUsados
                                {
                                    InsumosDescasados objeto = new InsumosDescasados(dr);
                                    results.insumosNaoDefinidos.Add(objeto);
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
