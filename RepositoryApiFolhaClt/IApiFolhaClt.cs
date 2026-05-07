using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiMLSA10.Models;
namespace ApiMLSA10.RepositoryApiFolhaClt
{
    public interface IApiFolhaClt
    {
        Api_FolhaClt FolhaCltApi(string query);
    }
}
