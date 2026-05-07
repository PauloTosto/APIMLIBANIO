using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;
using ApiMLSA10.RepositoryGeoLocation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiMLSA10.Controllers
{
    [Produces("application/json")]
    [Route("api/GeoLocation")]
    public class GeoLocationController : Controller
    {
        private readonly IGeoLocation DBRecords;

        public GeoLocationController(IGeoLocation dbOps)
        {
            DBRecords = dbOps;
        }

        // GET: api/GeoLocation
        /*[HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }*/
        [HttpGet("{id}")]
        public IActionResult GetGeoLocation(int id, string param)
        {
            if (param is null) { param = ""; }

            try
            {
                param = System.Net.WebUtility.HtmlDecode(param);
                // if (id == 1)
               // {
                    GeoLocationDados  result = DBRecords.GetGeoLocationDados(id, param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }


                    return Ok(result);

               // }
               /* else
                {
                    Conformidade result = DBRecords.GetConformidades(id, param);
                    if (result == null)
                    {
                        return NotFound(result);
                    }


                    return Ok(result);

                }*/


            }
            catch (Exception)
            {
                return NotFound(null);
            }
        }

        // GET: api/GeoLocation/5
        // POST: api/GeoLocation
        [HttpPost]
        public void Post([FromBody]string value)
        {
        }
        
        // PUT: api/GeoLocation/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }
        
        // DELETE: api/ApiWithActions/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
