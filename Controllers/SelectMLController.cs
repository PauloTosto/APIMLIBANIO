using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.Repository;
using Newtonsoft.Json;
using System.Net;
using ApiMLSA10.Models;
using Microsoft.AspNetCore.Cors;
using System.Data;

namespace ApiMLSA10.Controllers
{
    [Route("api/[controller]")]

    // [DisableCors]
    public class SelectMLController : Controller
    {
        private readonly IDBOperationMLSA DBRecords;

        public SelectMLController(IDBOperationMLSA dbOps)
        {
            DBRecords = dbOps;
        }

        [HttpGet("{id}")]
        public IActionResult Selecione(int id, string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);

            //string lines = linha + "\r\n";

            //System.IO.StreamWriter file = new System.IO.StreamWriter("c:\\raiz\\pttest.txt", true);
            //file.WriteLine(lines);

            //if (DBRecords != null)
            //    lines = DBRecords.ToString() + "\r\n";
            //else
            //    lines = "Nullo" + "\r\n";

            //file.WriteLine(lines);
            //file.Close();

            linha = DecodeString.ToDecodeString(linha);
            try
            {

                var resultado = DBRecords.SelectDBML(linha);


                if (resultado == null)
                {
                    return NotFound(resultado);
                }

                return Ok(resultado);

            }
            catch (Exception)
            {
                //file = new System.IO.StreamWriter("c:\\raiz\\pttest.txt", true);
                //lines = e.Message + "\r\n";

                //file.WriteLine(lines);

                //file.Close();
                return NotFound(null);
                //throw;
            }


        }

        // [DisableCors]
        [HttpGet("Gabriel")]
        public IActionResult Gabriel(string query, string name, string rotulo)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);


            linha = DecodeString.ToDecodeString(linha);
            try
            {
                var resultado = DBRecords.SelectDB(linha);
                if (resultado == null)
                {
                    return NotFound(resultado);
                }
                if (name == null)
                {
                    return Ok(resultado);
                }
                Dictionary<string, IEnumerable<Dictionary<string, object>>> resultadoEncapsulado = new Dictionary<string, IEnumerable<Dictionary<string, object>>>();
                resultadoEncapsulado.Add(name, resultado);
                if (rotulo == null) { return Ok(resultadoEncapsulado); }
                Dictionary<string, object> final = new Dictionary<string, object>();
                final.Add(rotulo, resultadoEncapsulado);
                return Ok(final);

            }
            catch (Exception)
            {
                return NotFound(null);

            }


        }

        [HttpGet("ExcelPesquisa")]

        public IActionResult ExcelPesquisa(string query)
        {
            var linha = System.Net.WebUtility.HtmlDecode(query);


            BuscaExcel busca = new BuscaExcel();
            busca = JsonConvert.DeserializeObject<BuscaExcel>(linha);

            // Atenção sempre use no Json => {nomecampo:"valor do campo",..}

            //string path =  "C:\\eSocial\\nossastabelas\\tabela_Rubricas.xlsx"
            // string sheet = "Table_3";
            /*p/ acessar o oficce NECESSÁRIO:
               007 Office System Driver: Data Connectivity Components
             */
            try
            {
                var resultado = DBRecords.SelectExcel(busca.path, busca.sheet);
                if (resultado == null)
                {
                    return NotFound(resultado);
                }

                return Ok(resultado);

            }
            catch (Exception)
            {
                //file = new System.IO.StreamWriter("c:\\raiz\\pttest.txt", true);
                //lines = e.Message + "\r\n";

                //file.WriteLine(lines);

                //file.Close();
                return NotFound(null);
                //throw;
            }


        }



        [HttpGet]
        public IActionResult SelecioneMulti(string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);
            linha = DecodeString.ToDecodeString(linha);
            try
            {
                var result = DBRecords.SelectDBMLMulti(linha);

                if (result == null)
                {


                }
                if (result == null)
                {
                    return NotFound(result);
                }

                return Ok(result);

            }
            catch (Exception)
            {
                return NotFound(null);

            }


        }


        [HttpGet("Json")]
        public IActionResult SelecioneMultiJson(string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);
            linha = DecodeString.ToDecodeString(linha);
            try
            {
                var result = DBRecords.SelectDBMLMultiJson(linha);

                if (result == null)
                {


                }
                if (result == null)
                {
                    return NotFound(result);
                }

                return Ok(result);

            }
            catch (Exception)
            {
                return NotFound(null);

            }


        }

        [HttpGet("CSharp")]
        public IActionResult SelectDBMLMultiCSharp(string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);
            linha = DecodeString.ToDecodeString(linha);
            try
            {
                var result = DBRecords.SelectDBMLMultiCSharp(linha);
                //JsonConvert.SerializeObject<List<DataSet>>(fileJsonString);
                if (result == null)
                {
                    return NotFound(result);
                }
               // string serial = JsonConvert.SerializeObject(result);

                return Ok(result);

            }
            catch (Exception)
            {
                return NotFound(null);

            }
        }

        [HttpGet("SP")] // 
        public IActionResult SelectCSharp(string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);
            // linha = DecodeString.ToDecodeString(linha);
            try
            {
                var result = DBRecords.SelectStoreProcedureCSharp(linha);

                if (result == null)
                {


                }
                if (result == null)
                {
                    return NotFound(result);
                }

                return Ok(result);

            }
            catch (Exception)
            {
                return NotFound(null);

            }
        }

        [HttpGet("SP_SIMPLES")] // 
        public IActionResult SelectCSharpSimples(string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);
            // linha = DecodeString.ToDecodeString(linha);
            try
            {
                var result = DBRecords.SelectStoreProcedureCSharp(linha);

                if (result == null)
                {


                }
                if (result == null)
                {
                    return NotFound(result);
                }

                return Ok(result);

            }
            catch (Exception)
            {
                return NotFound(null);

            }
        }


        [HttpGet("SP_NOQUERY")] // 
        public IActionResult SelectCSharpNoQuery(string query)
        {

            var linha = System.Net.WebUtility.HtmlDecode(query);
            // linha = DecodeString.ToDecodeString(linha);
            try
            {
                var result = DBRecords.SelectStoreProcedureExecuteNoQuery(linha);

                
                if (result == -1)
                {
                    return NotFound(result);
                }

                return Ok(result);

            }
            catch (Exception)
            {
                return NotFound(null);

            }
        }

        // POST api/values
        // [HttpPost]
        // public void Post([FromBody]string value)
        // {
        // }
        // [Route("Post")]
        [HttpPost("insere")]
        public ActionResult insere([FromBody] string query)
        {
            string resultado = Request.QueryString.Value;

            var linha = System.Net.WebUtility.UrlDecode(resultado);
            //var linha2 =   System.Net.WebUtility.HtmlDecode(resultado);
            //  linha.Replace(":*:", "#");
            int retornado = -1;
            if (linha.Substring(0, 7).ToUpper() == "?QUERY=")
            {
                var queryalt = linha.Substring(7);
                queryalt = DecodeString.ToDecodeString(queryalt);

                retornado = DBRecords.Insere(queryalt);
            }
            var retorno = Created(Request.QueryString.Value, retornado.ToString());

            return retorno;
            //if (retornado > 0)
            //   return Created(Request.QueryString.Value, retornado.ToString());
            //else
            //   return Created(Request.QueryString.Value, "falha");
        }




        //[Route("PostEdite")]
        // [HttpPost]
        [HttpPost("edite")]
        public ActionResult edite([FromBody] string query)
        {
            string resultado = Request.QueryString.Value;
            var linha = System.Net.WebUtility.UrlDecode(resultado);
            //linha = linha.Replace(":*:", "#");
            //  linha = DecodeString.ToDecodeString(linha);
            int retornado = -1;
            if (linha.Substring(0, 7).ToUpper() == "?QUERY=")
            {
                var queryalt = linha.Substring(7);
                queryalt = DecodeString.ToDecodeString(queryalt);

                retornado = DBRecords.GraveAltere(queryalt);
            }
            var retorno = Created(Request.QueryString.Value, retornado.ToString());

            return retorno;
            //if (retornado > 0)
            //   return Created(Request.QueryString.Value, retornado.ToString());
            //else
            //   return Created(Request.QueryString.Value, "falha");
        }


        [HttpPost("editeCSharp")]
        public ActionResult editeCSharp(string modo, Insere_Edita modelo)
        {
            // var mod = ModelState.IsValid;
            /*var chave = ModelState.Keys.Count();
               foreach (var valores in ModelState.Values)
               {
                   var v = valores.RawValue;
               }
               */
            string operacao = Request.QueryString.Value;
            if (operacao.Substring(0, 6).ToUpper() == "?MODO=")
            {
                operacao = operacao.Substring(6);
            }
            int retornado = -1;
            if ( ((operacao.ToUpper() == "INCLUE") || (operacao.ToUpper() == "ALTERA")) && (ModelState.IsValid))
            {
                var queryalt = modelo.query;//       System.Net.WebUtility.UrlDecode(resultado);
                queryalt = DecodeString.ToDecodeString(queryalt);
                if ((operacao.ToUpper() == "INCLUE")) { retornado = DBRecords.Insere(queryalt); }
                else { retornado = DBRecords.GraveAltere(queryalt); }


            }
            var retorno = Created(Request.QueryString.Value, retornado.ToString());

            return retorno;
        }
    }
}
public static class DecodeString
{
    public static string ToDecodeString(string x)
    {
         if (x.Contains("%2B"))
        {
            x = x.Replace("%2B", "+");
        }
        //if (x.Contains("%2F"))
        //{
        //    x = x.Replace("%2F", "/");
        //}
        //if (x.Contains("%3D"))
        //{
        //    x = x.Replace("%3D", "=");
        //}
        if (x.Contains("%23"))
        {
            x = x.Replace("%23", "#");
        }
        if (x.Contains("%3B"))
        {
            x = x.Replace("%3B", ";");
        }

        //if (x.Contains("%25"))
        //{
        //    x = x.Replace("%25", "%");
        //}
        //if (x.Contains("%2A"))
        //{
        //    x = x.Replace("%2A", "*");
        //}
        //if (x.Contains("%3C"))
        //{
        //    x = x.Replace("%3C", "<");
        //}
        //if (x.Contains("%3E"))
        //{
        //    x = x.Replace("%3E", ">");
        //}
        //if (x.Contains("%5B"))
        //{
        //    x = x.Replace("%5B", "[");
        //}
        //if (x.Contains("%5D"))
        //{
        //    x = x.Replace("%5D", "]");
        //}


        return x;

    }
}