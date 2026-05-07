using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ApiMLSA10.Models;
using ApiMLSA10.RepositoryApiTrabalhador;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ApiMLSA10.Controllers
{
  [Produces("application/json")]
  [Route("api/Trabalhador")]

  public class TrabalhadorController : Controller
  {
    // GET: api/<controller>
   // TrabalhadorDataAccessLayer objemployee = new TrabalhadorDataAccessLayer();
        private readonly IApiTrabalhista DBRecords;

        public TrabalhadorController(IApiTrabalhista dbOps)
        {
            DBRecords = dbOps;
        }
        
  public Padrao_Google Get(string q)
    {
      if (q is null) { q = ""; }
      IEnumerable<Trab_Api> retorno = DBRecords.TrabalhadoresApi(q);
      Padrao_Google padrao_Google = new Padrao_Google();
      padrao_Google.totalitems = retorno.Count();
      padrao_Google.items = retorno;
      padrao_Google.kind = "trabalhadores";
      return padrao_Google;
    }


    [HttpPost]
    //[Route("api/Trabalhador/Create")]
    public int Create([FromBody] Trab trabalhador)
    {
      return DBRecords.AddTrabalhador(trabalhador);
    }

    [HttpGet("{id}", Name = "Get")]
    public Trab Details(int id)
    {
      return DBRecords.GetTrabalhadorData(id);
    }
    [HttpPut]
    //[Route("api/Trabalhador/Edit")]
    // [HttpPut("{id}")]
    public int Edit([FromBody]Trab trabalhador)
    {
      return DBRecords.UpdateTrabalhador(trabalhador);
    }
    [HttpDelete("{id}", Name = "Delete")]
  //  [Route("api/Trabalhador/Delete/{id}")]
    public int Delete(int id)
    {
      return DBRecords.DeleteTrabalhador(id);
    }
  }
}
