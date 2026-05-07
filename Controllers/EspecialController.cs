using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.RepositoryEspecial;
using ApiMLSA10.Folha;
using System.Data;
using System.Collections;
using ApiMLSA2021.Models;

namespace ApiMLSA10.Controllers
{
    [Route("api/[controller]")]

    public class EspecialController:Controller
    {
        private readonly IDBEspecialTrabalhista DBRecords;

        public EspecialController(IDBEspecialTrabalhista dbOps)
        {
            DBRecords = dbOps;
        }

        [HttpGet("{id}")]
        public IActionResult StoreProcedureMulti(int id, string param)
        {

         
            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                IEnumerable<List<List<object>>> result = DBRecords.FolhaDBML(param);



                if (result == null)
                {
                    return NotFound(result);
                }

                //if (result.Count() > 1)
                //  List<List<object>> novoresult = result[0];


                return Ok(result);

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
        public IActionResult StoreProcedureSimples( string param)
        {
            
            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                
                param = DecodeString.ToDecodeString(param);
                //IEnumerable<List<object>>
                var result = DBRecords.SelectStoreSimples(param);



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
        [HttpGet("JSON")]
        public IActionResult StoreProcedureSimples_Json(string param)
        {

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);

                param = DecodeString.ToDecodeString(param);
                //IEnumerable<List<object>>
                var result = DBRecords.SelectStoreSimples_Json(param);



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

       

        [HttpGet("Delphi")]
        public IActionResult StoreProcedureSimplesDelphi(string param)
        {

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);

                param = DecodeString.ToDecodeString(param);
                //IEnumerable<List<object>>
               // PadraoDelphi padraodelphi = new PadraoDelphi();
                var result = DBRecords.SelectStoreSimplesDelphi(param);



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
        [HttpGet("DelphiMulti")]
        public IActionResult StoreProcedureMultiDelphi(string param)
        {

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);

                param = DecodeString.ToDecodeString(param);
                //IEnumerable<List<object>>
                //PadraoDelphi padraodelphi = new PadraoDelphi();
                var result = DBRecords.SelectStoreMultiDelphi(param);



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
        




        /*
         * if (sqlstring.ToUpper().Contains('#')) then
          begin
            funcao := '#';
            nova := '%23';
            sqlstring := sqlstring.TOUpper().Replace(funcao, nova);
          end;

          if (sqlstring.ToUpper().Contains('+')) then
          begin
            funcao := '+';
            nova := '%2B';
            sqlstring := sqlstring.TOUpper().Replace(funcao, nova);
          end;

         */

        //[HttpGet]
        //public IActionResult teste(string param)
        //{

        //    var linha = System.Net.WebUtility.HtmlDecode(param);


        //    try
        //    {
        //        DataTable tabela = DBRecords.tabela_selecao(linha);
        //        //System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        //        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //        Dictionary<string, object> row;
        //        foreach (DataRow dr in tabela.Rows)
        //        {
        //            row = new Dictionary<string, object>();
        //            foreach (DataColumn col in tabela.Columns)
        //            {
        //                row.Add(col.ColumnName, dr[col]);
        //            }
        //            rows.Add(row);
        //        }
        //        //return serializer.Serialize(rows);

        //        var result = rows;

        //        if (result == null)
        //        {
        //            return NotFound(result);
        //        }

        //        return Ok(result);

        //    }
        //    catch (Exception)
        //    {
        //        return NotFound(null);
        //    }

        //}

    }
}
