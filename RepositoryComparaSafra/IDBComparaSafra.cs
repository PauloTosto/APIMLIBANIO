using ApiMLSA10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.RepositoryComparaSafra
{
    public interface IDBComparaSafra
    {
        ComparaSafra Pesquisa_ComparaSafra(string query);
    }
}
