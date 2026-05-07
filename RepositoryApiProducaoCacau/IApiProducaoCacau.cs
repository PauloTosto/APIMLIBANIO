using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;

namespace ApiMLSA10.RepositoryApiProducaoCacau
{
    public interface IApiProducaoCacau
    {
       Api_Cacau_Setores ProducaoCacauApi(string query);
        Api_Cacau_Quadras_Extendida ProducaoQuadrasCacauApi(string query);

       
    }
}
