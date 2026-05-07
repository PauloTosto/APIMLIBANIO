using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;

namespace ApiMLSA10.RepositoryPlantas
{
    public interface IDBPlantas
    {
        CadastroClones ClonesCadastro(string query);
        DadosPlantas GetDadosPlantas(int id, string param);
    }
}
