using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.RepositoryLinhasTempo;
using ApiMLSA10.Models;

namespace ApiMLSA10.Controllers
{
    [Produces("application/json")]
    [Route("api/LinhaTempo")]
    public class LinhaTempoController : Controller
    {
        private readonly ILinhaTempo DBRecords;

        public LinhaTempoController(ILinhaTempo dbOps)
        {
            DBRecords = dbOps;
        }

        [HttpGet("{id}")]
        public IActionResult GetDadosLinhaTempo(int id, string param)
        {
            if (param is null) { param = ""; }

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                if (id == 1)
                {
                    DadosLinhaTempo result = DBRecords.GetLinhaTempo(id, param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }


                    return Ok(result);

                }
                else
                {
                    Conformidade result = DBRecords.GetConformidades(id, param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }


                    return Ok(result);

                }


            }
            catch (Exception)
            {
                return NotFound(null);
            }
        }


    }
}