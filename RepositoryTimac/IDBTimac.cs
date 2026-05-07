using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static ApiMLSA10.Models.TimacRelatorios;



namespace ApiMLSA10.RepositoryTimac
{
    public interface IDBTimac
    {
       ApiTimacDados GetDadosTimac(int id, string param);

        

    }
}
