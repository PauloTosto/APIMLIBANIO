using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;
namespace ApiMLSA10.RepositoryLinhasTempo
{
    public interface ILinhaTempo
    {
        DadosLinhaTempo GetLinhaTempo(int id, string param);
        Conformidade  GetConformidades(int id, string param);
    }
}
