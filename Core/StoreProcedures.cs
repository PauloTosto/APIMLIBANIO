using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace ApiMLSA10.Core
{
    public static class StoreProcedures
    {
        public static Dictionary<Int16, string> TipoPeriodo
        {
            get
            {
                var result = new Dictionary<Int16, string>();
                result.Add(1, "mensal");
                result.Add(2, "bimestral");
                result.Add(3, "trimestral");
                result.Add(4, "quadrimestral");
                result.Add(6, "semestral");
                result.Add(12, "anual");
                result.Add(0, "temporão/safra");
                return result;
            }
        }
        public static Dictionary<string, object> decodifiqueParam(string query)
        {
            var result = new Dictionary<string, object>();
            int len;
            while (query.Contains(";"))
            {
                len = query.IndexOf(";");
                string par = query.Substring(0, len);
                query = query.Substring(len + 1);
                len = par.IndexOf("=");
                string key = par.Substring(0, len);
                string value = par.Substring(len + 1);
                result.Add(key.ToUpper(), value);
            }
            len = query.IndexOf("=");
            if (len > 1)
            {
                string key = query.Substring(0, len);
                string value = "";
                if ((len + 1) < query.Length)
                    value = query.Substring(len + 1);
                result.Add(key.ToUpper(), value);
            }
            return result;
        }

        public static Dictionary<string, string> Nomes_SP()
        {
            var result = new Dictionary<string, string>();
            result.Add("222", "[dbo].[FolhaClt_SoLeitura]");
            result.Add("223", "[dbo].[FolhaClt_Atualiza]");
            

            result.Add("224", "[dbo].[Pontos_Mes]");
            result.Add("1", "[dbo].[ProducaoCacau]");

            result.Add("3", "[dbo].[sp_Autentica]");

            result.Add("4", "[dbo].[DOLAR_BCOCENTRAL]");


     

            result.Add("101", "[dbo].[RetornaColetaFruto1]");
            result.Add("102", "[dbo].[RetornaColetaDados]");
            result.Add("103", "[dbo].[RetornaPrevisaoSafraDadosColeta]");
            result.Add("104", "[dbo].[PrevisaoSafra_DadosColeta_Relatorio1]");
            result.Add("105", "[dbo].[PrevisaoSafra_DadosColeta_Relatorio2]");

            result.Add("221", "[dbo].[RetornaListaDados]");
            result.Add("220", "[dbo].[SalMinFgts]");
            result.Add("219", "[dbo].[TabelaInss]");
            result.Add("218", "[dbo].[PagRec]");
            result.Add("217", "[dbo].[Insumos_Atualize]");
            result.Add("271", "[dbo].[InsumosAtualize_novo]");
            result.Add("272", "[dbo].[InsumosRelatorioInventario]");
           
            result.Add("216", "[dbo].[cacau.sp_RecarregueDisponivel]");
            result.Add("215", "[dbo].[sp_RelDeposito]");
            result.Add("214", "[dbo].[sp_SaidasInsumoPonto]");

            result.Add("213", "[dbo].[relatorio.sp_Disponivel]");
            result.Add("212", "[dbo].[Relatorio.sp_Disponivel_InfoSetores]");
            result.Add("211", "[dbo].[relatorio.sp_Disponivel_Novo]");
            result.Add("210", "[dbo].[relatorio.sp_Disponivel_GERAL]");

            result.Add("301", "[dbo].[ApiProdCacau]");
            result.Add("302", "[dbo].[ApiProdCacauDetalhe]");
            result.Add("303", "[dbo].[ApiProdCacau_Meses]");
            result.Add("304", "[dbo].[ApiProdCacauDetalheMulti]");
            result.Add("305", "[dbo].[ApiProdCacauDetalheMulti_V1]");
            result.Add("306", "[dbo].[BI_ApiProdCacau_Meses_Fino_Bulk_AI]");


            result.Add("333", "[dbo].[SAFRACACAU_V1]");   // Alterar numero desta chamada para 333
            result.Add("334", "[dbo].[SAFRACACAU_V3]");


            result.Add("401", "[dbo].[Relatorio_Timac]"); // DEPRECIADO -> nova versão em
                                                          // [dbo].[Relatorio_Timac_MULTI] 

            result.Add("402", "[dbo].[DADOSLINHATEMPO_GERAL]");
            result.Add("403", "[dbo].[RELATORIO_CUSTO_SAF]"); //PEG OS DADOS DOS INVESTIMENTOS SAFs (É necessario que o banco de dados INVEST_MLSA esteja no SERVIDOR

            result.Add("404", "[dbo].[DADOSLINHATEMPO_GERAL_ANOS]");
            result.Add("410", "[dbo].[Relatorio_Gerencial]");

            result.Add("411", "[dbo].[Relatorio_Gerencial_Quadras]");



            // exporta e Importa
            result.Add("450", "[dbo].[ExportaDadosCadastro]");
            result.Add("451", "[dbo].[ExportaMovimento]");




            result.Add("501", "[dbo].[Fiscal.Recarregue_Disponivel]");

            // Rorinas do RAstreamento
            result.Add("551", "[dbo].[Rastrea_CalculeAlteracaoLote]");
            result.Add("552", "[dbo].[Rastrea_DesCalculeAlteracaoLote]");
            result.Add("561", "[dbo].[Rastrea_ComplementoVenda]");
            result.Add("562", "[dbo].[Rastrea_DesfazComplementoVenda]");



            result.Add("553", "[dbo].[Rastrea_RateieLote]");
            result.Add("554", "[dbo].[Rastrea_ReconstruaSegue]");




            // contabilidadde
            result.Add("601", "[dbo].[Finan_Movs]");
            result.Add("602", "[dbo].[COMPATIBILIDADE_CUSTOS_CONTABIL]");
           

            result.Add("651", "[dbo].[CUSTOFOLHA_CONFORMIDADE]");


            result.Add("701", "[dbo].[GeoLocationQuadraDados]");

            // DB novo_plantas
            result.Add("801", "[dbo].[CadastroClones]");
            result.Add("802", "[dbo].[DadosPLANTIO]");

            result.Add("901", "[dbo].[Relatorio_Timac_MULTI]");


            return result;
        }






        public static Dictionary<string, Dictionary<string, SqlDbType>> ListaStoreProcedure()
        {

            var result = new Dictionary<string, Dictionary<string, SqlDbType>>();
            string key;
            Dictionary<string, SqlDbType> parametros = new Dictionary<string, SqlDbType>();
            key = "222"; //FolhaCLT_SóLeitura
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@naograve", SqlDbType.Int);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "223"; //FolhaCLT_Atualiza
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@naograve", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "224"; //Ponto_mes
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            
            result.Add(key, parametros);





            parametros = new Dictionary<string, SqlDbType>();
            key = "1"; //ProducaoCacau
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "3"; //ProducaoCacau
            parametros.Add("@usuario", SqlDbType.NChar);
            parametros.Add("@senha", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "4"; //Dolar_BCOCENTRAL
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@refaz",  SqlDbType.Int);
            result.Add(key, parametros);





            parametros = new Dictionary<string, SqlDbType>();
            key = "101"; //ProducaoCacau
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@primeiraColeta", SqlDbType.Int);
            parametros.Add("@ultimaColeta", SqlDbType.Int);

            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "102"; //ColetaDadosPrevSafra
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@primeiraColeta", SqlDbType.Int);
            parametros.Add("@ultimaColeta", SqlDbType.Int);

            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "103"; //[dbo].[RetornaPrevisaoSafraDadosColeta]
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@quadra", SqlDbType.NChar);
            parametros.Add("@grupo", SqlDbType.Int);
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "104"; //[dbo].[PrevisaoSafra_DadosColeta_Relatorio1]
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@quadra", SqlDbType.NChar);
            parametros.Add("@grupo", SqlDbType.Int);
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@dias", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "105"; //[dbo].[PrevisaoSafra_DadosColeta_Relatorio2]
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@quadra", SqlDbType.NChar);
            parametros.Add("@grupo", SqlDbType.Int);
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@dias", SqlDbType.Int);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "221"; //RetornaListaDados
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@salmin", SqlDbType.Decimal);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "220"; //SalMinFgts 
            parametros.Add("@data", SqlDbType.Date);
            parametros.Add("@ntop", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "219"; //TabelaInss 
            parametros.Add("@data", SqlDbType.Date);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "218"; //PagRec
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@tipo", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "217"; //
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@cod", SqlDbType.NChar);
            parametros.Add("@indexescolha", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "271"; //
            parametros.Add("@DataAtual", SqlDbType.Date);
            parametros.Add("@cod", SqlDbType.NChar);
            parametros.Add("@AlteraMovest", SqlDbType.Int); 
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "272"; //
            parametros.Add("@DataAtual", SqlDbType.Date);
            parametros.Add("@cod", SqlDbType.NChar);
            result.Add(key, parametros);

            

            parametros = new Dictionary<string, SqlDbType>();
            key = "216";
            parametros.Add("@Incluanolote", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "215";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@deposito", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "214";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@setor", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "213";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "212";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "211";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "210";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "301"; //ApiProdCacau
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "302"; //ApiProdCacauDetalhe (quadras)
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            parametros.Add("@parteAno", SqlDbType.Int);
            parametros.Add("@somatorio", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "303"; //ApiProdCacau_Meses
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@parteAno", SqlDbType.Int);
            parametros.Add("@colhido_Produzido", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "304";             // [dbo].[ApiProdCacauDetalheMulti](quadras)
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            parametros.Add("@parteAno", SqlDbType.Int);
            parametros.Add("@somatorio", SqlDbType.NChar);
            
            result.Add(key, parametros);



            parametros = new Dictionary<string, SqlDbType>();
            key = "305";             // [dbo].[ApiProdCacauDetalheMulti](quadras)
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            parametros.Add("@parteAno", SqlDbType.Int);
            parametros.Add("@somatorio", SqlDbType.NChar);

            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "306";             //  [dbo].[BI_ApiProdCacau_Meses_Fino_Bulk_AI] 
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@parteAno", SqlDbType.Int);
            parametros.Add("@colhido_Produzido", SqlDbType.Int);

           

            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "333"; //[dbo].[SAFRACACAU_V1]
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "334"; //[dbo].[SAFRACACAU_V3] //vem acrescido da nova tabela plantio
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);





            parametros = new Dictionary<string, SqlDbType>();
            key = "401"; //ApiGerencialSintetico
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@nopivot", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "402"; //DadosLinhadoTempo_geral
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@atualTarefa", SqlDbType.Int);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "404"; //DadosLinhadoTempo_geral
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@atualTarefa", SqlDbType.Int);
            parametros.Add("@anos", SqlDbType.Int);
            parametros.Add("@filtro", SqlDbType.Int);
            result.Add(key, parametros);



            parametros = new Dictionary<string, SqlDbType>();
            key = "403"; //DadosLinhadoTempo_geral -- PEG OS DADOS DOS INVESTIMENTOS SAFs
            parametros.Add("@INICIO", SqlDbType.Date);
            parametros.Add("@FIM", SqlDbType.Date);
            parametros.Add("@ATUALIZA", SqlDbType.Int);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "410"; //[dbo].[Relatorio_Gerencial] -- PEG OS DADOS DOS INVESTIMENTOS SAFs
            parametros.Add("@INICIO", SqlDbType.Date);
            parametros.Add("@FIM", SqlDbType.Date);
            parametros.Add("@TIPORELATORIO", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "411"; //[dbo].[Relatorio_Gerencial_QUADRAS] -- PEG OS DADOS DOS INVESTIMENTOS SAFs
            parametros.Add("@INICIO", SqlDbType.Date);
            parametros.Add("@FIM", SqlDbType.Date);
            parametros.Add("@TIPORELATORIO", SqlDbType.Int);
            parametros.Add("@AGRUPADO", SqlDbType.Int);

            result.Add(key, parametros);

         

            parametros = new Dictionary<string, SqlDbType>();
            key = "450"; //[dbo].[ExportaDadosCadastro] 
            parametros.Add("@bancoDados", SqlDbType.NVarChar);
            parametros.Add("@tabelasJson", SqlDbType.NVarChar);
            parametros.Add("@setoresJson", SqlDbType.NVarChar);
            parametros.Add("@diretorio", SqlDbType.NVarChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "451"; //[dbo].[ExportaMovimento] 
            parametros.Add("@bancoDados", SqlDbType.NVarChar);
            parametros.Add("@tabelasJson", SqlDbType.NVarChar);
            // parametros.Add("@setoresJson", SqlDbType.NVarChar);
            parametros.Add("@diretorio", SqlDbType.NVarChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "501"; //Fiscal.Recarregue_Disponivel
            result.Add(key, parametros);



            parametros = new Dictionary<string, SqlDbType>();
            key = "551"; //[dbo].[Rastrea_CalculeAlteracaoLote]
            parametros.Add("@ID_ORG", SqlDbType.Int);
            parametros.Add("@ID_CMP", SqlDbType.Int);
          //  parametros.Add("@OPERACAO", SqlDbType.NChar); // INdica V = complemento de comtrato de venda, ou S = Sobras de EMbarque 
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "552"; //[dbo].[Rastrea_DesCalculeAlteracaoLote]
            parametros.Add("@ID_ORG", SqlDbType.Int);
            parametros.Add("@ID_CMP", SqlDbType.Int);
           // parametros.Add("@OPERACAO", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "553"; //[dbo].[Rastrea_RateieLote]
            parametros.Add("@SETOR", SqlDbType.NChar);
            parametros.Add("@SAFRA", SqlDbType.NChar);
            parametros.Add("@LOTE", SqlDbType.NChar);
            parametros.Add("@PROD", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "554"; //[dbo].[Rastrea_RateieLote]
            parametros.Add("@SETOR", SqlDbType.NChar);
            parametros.Add("@SAFRA", SqlDbType.NChar);
            parametros.Add("@LOTE", SqlDbType.NChar);
            parametros.Add("@PROD", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "561"; //[dbo].[Rastrea_ComplementoVenda] 
            parametros.Add("@ID_ORG", SqlDbType.Int);
            parametros.Add("@ID_CMP", SqlDbType.Int);
            //  parametros.Add("@OPERACAO", SqlDbType.NChar); // INdica V = complemento de comtrato de venda, ou S = Sobras de EMbarque 
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "562"; //[dbo].[Rastrea_DesfazComplementoVenda] 
            parametros.Add("@ID_ORG", SqlDbType.Int);
            parametros.Add("@ID_CMP", SqlDbType.Int);
            // parametros.Add("@OPERACAO", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "601"; //
            parametros.Add("@dataDe", SqlDbType.Date);
            parametros.Add("@dataAte", SqlDbType.Date);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "602"; //[dbo].[COMPATIBILIDADE_CUSTOS_CONTABIL]
            parametros.Add("@inicio_orig", SqlDbType.Date);
            parametros.Add("@fim_orig", SqlDbType.Date);
            parametros.Add("@meses", SqlDbType.Int);

            result.Add(key, parametros);



            parametros = new Dictionary<string, SqlDbType>();
            key = "651"; // [dbo].[CUSTOFOLHA_CONFORMIDADE]
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@atualTarefa", SqlDbType.Int);
            parametros.Add("@executeInsumos", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "701"; //
            result.Add(key, parametros);




            parametros = new Dictionary<string, SqlDbType>();
            key = "801"; //
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "802"; //
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@quadra", SqlDbType.NChar);
            parametros.Add("@fila", SqlDbType.Int);
           // parametros.Add("@DataAtual", SqlDbType.Date);
           // parametros.Add("@maturidade", SqlDbType.Date);
            result.Add(key, parametros);

            // acrescentado o ultimo parametro  eem OUTUBRO 2022
            parametros = new Dictionary<string, SqlDbType>(); //// [dbo].[Relatorio_Timac_MULTI]
            key = "901"; //
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@autoriza", SqlDbType.Int);
            result.Add(key, parametros);
            


            return result;
        }

    }
   
}
