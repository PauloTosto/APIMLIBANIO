using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.RepositoryGerencialSintetico;
using ApiMLSA10.Models;


namespace ApiMLSA10.Controllers
{
    [Produces("application/json")]
    [Route("api/GerencialSintetico")]
    public class GerencialSinteticoController : Controller
    {
        private readonly IApiGerencialSintetico DBRecords;

        public GerencialSinteticoController(IApiGerencialSintetico dbOps)
        {
            DBRecords = dbOps;
        }
        [HttpGet]
        public GerencialSintetico Get(string q)
        {
            if (q is null) { q = ""; }
            GerencialSintetico retorno = DBRecords.GerencialSinteticoApi(q);
            retorno.totalitems = retorno.CacauSetor.cacausetores.Count();
            retorno.kind = "Gerencial Sintetico";
            return retorno;
            /* Padrao_Google padrao_Google = new Padrao_Google();
            padrao_Google.totalitems = retorno.Count();
            padrao_Google.items = retorno;
            padrao_Google.kind = "trabalhadores";
            return padrao_Google;*/
        }
    }
}