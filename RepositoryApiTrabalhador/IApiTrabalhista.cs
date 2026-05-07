using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;

namespace ApiMLSA10.RepositoryApiTrabalhador
{
    public interface IApiTrabalhista
    {
        IEnumerable<Trab_Api> TrabalhadoresApi(string query);
        int AddTrabalhador(Trab trabalhador);
        int UpdateTrabalhador(Trab trabalhador);
        Trab GetTrabalhadorData(int id);
        int DeleteTrabalhador(int id);
    } 
}
