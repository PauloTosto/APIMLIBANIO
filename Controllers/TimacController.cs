using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using ApiMLSA10.RepositoryTimac;
using ApiMLSA10.Models;
using static ApiMLSA10.Models.TimacRelatorios;


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ApiMLSA10.Controllers
{
    [Produces("application/json")]
    [Route("api/Timac")]

    public class TimacController : Controller
    {
        // GET: /<controller>/

        private readonly IDBTimac DBRecords;

        public TimacController(IDBTimac dbOps)
        {
            DBRecords = dbOps;
        }
       
        [HttpGet("{id}")]
        public IActionResult GetDadosTimac(int id, string param)
        {
            if (param is null) { param = ""; }

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                ApiTimacDados result = DBRecords.GetDadosTimac(id, param); 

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




        public IActionResult Index()
        {
            return View();
        }
    }
}
