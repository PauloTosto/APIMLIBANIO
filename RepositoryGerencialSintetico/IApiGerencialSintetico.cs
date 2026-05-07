using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;

namespace ApiMLSA10.RepositoryGerencialSintetico
{
    public interface IApiGerencialSintetico
    {
        GerencialSintetico GerencialSinteticoApi(string query);
    }
}
