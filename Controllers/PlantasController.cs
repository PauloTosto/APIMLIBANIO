using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.RepositoryPlantas;
using ApiMLSA10.Models;

namespace ApiMLSA10.Controllers
{
    [Produces("application/json")]
    [Route("api/Plantas")]
    public class PlantasController : Controller
    {

        private readonly IDBPlantas DBRecords;

        public PlantasController(IDBPlantas dbOps)
        {
            DBRecords = dbOps;
        }
        [HttpGet]
        public CadastroClones Get(string q)
        {
            if (q is null) { q = ""; }
            CadastroClones retorno = DBRecords.ClonesCadastro(q);
            retorno.totalitems = retorno.Clones.Count();
            retorno.kind = "ClonesMLSA";
            return retorno;
        }

        [HttpGet("{id}")]
        public IActionResult GetDadosPlantas(int id, string param)
        {
            if (param is null) { param = ""; }

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                DadosPlantas result = DBRecords.GetDadosPlantas(id,param);
                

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
        


    }
}