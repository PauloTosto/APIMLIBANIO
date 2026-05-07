using ApiMLSA2021.Models;
using ApiMLSA2021.RepositoryPrevisaoSafra;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA2021.Controllers
{
    [Route("api/PrevisaoSafra")]
    [Produces("application/json")]
    public class PrevisaoSafraController : Controller
    {
        private readonly IPrevisaoSafra DBRecords;

        public PrevisaoSafraController(IPrevisaoSafra dbOps)
        {
            DBRecords = dbOps;
        }

        [HttpGet("{id}")]
        public IActionResult GetDadosPrevisaoSafra(int id, string param)
        {
            if (param is null) { param = ""; }
            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                if (id == 1)
                {
                    PesquisaSafra result = DBRecords.GetPrevisaoSafra(id, param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }
                    return Ok(result);
                }
                else if (id == 2)
                {
                    ColetaDadosPrevSafra result = DBRecords.GetColetaDadosPrevSafra(id, param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }

                    return Ok(result);
                }
                else { return NotFound(null); }
            }
            catch (Exception)
            {
                return NotFound(null);
            }
        }

    }
}
