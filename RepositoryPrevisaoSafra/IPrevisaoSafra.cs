using ApiMLSA2021.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA2021.RepositoryPrevisaoSafra
{
    public interface IPrevisaoSafra
    {
        PesquisaSafra GetPrevisaoSafra(int id, string param);
        ColetaDadosPrevSafra GetColetaDadosPrevSafra(int id, string param);

    }
}
