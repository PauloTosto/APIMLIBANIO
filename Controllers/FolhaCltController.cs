using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.RepositoryApiFolhaClt;
using ApiMLSA10.Models;


namespace ApiMLSA10.Controllers
{
    [Produces("application/json")]
    [Route("api/FolhaClt")]
    public class FolhaCltController : Controller
    {
        private readonly IApiFolhaClt DBRecords;

        public FolhaCltController(IApiFolhaClt dbOps)
        {
            DBRecords = dbOps;
        }
        [HttpGet]
        public Api_FolhaClt Get(string q)
        {
            if (q is null) { q = ""; }
            Api_FolhaClt retorno = DBRecords.FolhaCltApi(q);
            retorno.totalitems = retorno.folhaMensal.Count();
            retorno.kind = "FolhaClt";
            return retorno;
            /* Padrao_Google padrao_Google = new Padrao_Google();
            padrao_Google.totalitems = retorno.Count();
            padrao_Google.items = retorno;
            padrao_Google.kind = "trabalhadores";
            return padrao_Google;*/
        }

    }
}