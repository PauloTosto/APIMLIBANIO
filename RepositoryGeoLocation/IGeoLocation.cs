using ApiMLSA10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.RepositoryGeoLocation
{
    public interface IGeoLocation
    {
        GeoLocationDados GetGeoLocationDados(int id, string param);
    }
}
