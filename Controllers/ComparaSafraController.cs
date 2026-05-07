using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;
using ApiMLSA10.RepositoryComparaSafra;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ApiMLSA10.Controllers
{
    
    [Produces("application/json")]
    [Route("api/ComparaSafra")]
    public class ComparaSafraController : Controller
    {



        private readonly IDBComparaSafra DBRecords;

        public ComparaSafraController(IDBComparaSafra dbOps)
        {
            DBRecords = dbOps;
        }

        [HttpGet("{id}")]
        public IActionResult GetDadosComparaSafra(int id, string param)
        {
            if (param is null) { param = ""; }

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                //if (id == 1)
               // {
                    ComparaSafra result = DBRecords.Pesquisa_ComparaSafra(param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }

                //return result;
                   return Ok(result);

               // }
               // else
               // {
                  //  Conformidade result = DBRecords.GetConformidades(id, param);
                 //   if (result == null)
                   // {
                   //     return NotFound(result);
                   // }


                   // return Ok(result);

                //}


            }
            catch (Exception)
            {
                return NotFound(null);
            }
        }




        /*// GET: api/<controller>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<controller>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<controller>
        [HttpPost]
        public void Post([FromBody]string value)
        {
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }*/
    }
}
