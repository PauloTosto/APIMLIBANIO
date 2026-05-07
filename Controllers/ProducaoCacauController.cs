using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.RepositoryApiProducaoCacau;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
using  ApiMLSA10.Models;
using ApiMLSA10.Core;
using Microsoft.AspNetCore.Cors;

namespace ApiMLSA10.Controllers
{
    //[Route("api/[controller]")]
    // [Route("api/ProducaoCacau")]

    [Produces("application/json")]
    [Route("api/ProducaoCacau")]
    // [DisableCors]
    public class ProducaoCacauController : Controller
    {
        private readonly IApiProducaoCacau DBRecords;

        public ProducaoCacauController(IApiProducaoCacau dbOps)
        {
            DBRecords = dbOps;
        }
        [HttpGet]
        public Api_Cacau_Setores Get(string q)
        {
            if (q is null) { q = ""; }
            Api_Cacau_Setores retorno = DBRecords.ProducaoCacauApi(q);
            retorno.totalitems = retorno.Setores.Count();
            retorno.kind = "Cacau";
            return retorno; 
            /* Padrao_Google padrao_Google = new Padrao_Google();
            padrao_Google.totalitems = retorno.Count();
            padrao_Google.items = retorno;
            padrao_Google.kind = "trabalhadores";
            return padrao_Google;*/
        }
       // [DisableCors]
        [HttpGet("{id}")]
        public IActionResult Get( int id, string q)
        {
            if (q is null) { q = ""; }
            // o id da store procedure deve estar contido na query
            
            if (id==1)
            {
                Api_Cacau_Quadras_Extendida ret_ext = DBRecords.ProducaoQuadrasCacauApi(q);
                Api_Cacau_Quadras retorno = ret_ext.Api_Cacau_Quadras;
                if (retorno == null)
                {
                    return NotFound(retorno);
                }


                return Ok(retorno);
            }
            else
            {
                Api_Cacau_Quadras_Extendida retorno = DBRecords.ProducaoQuadrasCacauApi(q);
                if (retorno == null)
                {
                    return NotFound(retorno);
                }


                return Ok(retorno);

            }

            
            
            // o id da store procedure deve estar contido na query

           
            /* Padrao_Google padrao_Google = new Padrao_Google();
            padrao_Google.totalitems = retorno.Count();
            padrao_Google.items = retorno;
            padrao_Google.kind = "trabalhadores";
            return padrao_Google;*/
        }


        // GET: api/<controller>

        /*public IEnumerable<string> Get(string q)
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<controller>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }
        */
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
        }
    }
}
