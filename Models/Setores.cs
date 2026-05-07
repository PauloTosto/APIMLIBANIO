using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    public class Setores
    {
      public int ID { get; set; }
      public string Cod { get; set; }
      public string SetorDescri { get; set; }
      public DateTime Inicio { get; set; }
      public DateTime Fim { get; set; }
      public IList <Centros> centros { get; set; }
    }
  public class Centros
  {
    public int ID { get; set; }
    public string CodSetor { get; set; }
    public string Cod { get; set; }
    public string Descri { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }
  }

}
