using ApiMLSA10.Models;
using System.Collections.Generic;

namespace ApiMLSA2021.Models
{
    public class PadraoDelphi
    {
        public List<object> Estrutura { get; set; }
        public List<object> Dados { get; set; }

        public PadraoDelphi()
        {
            Estrutura = new List<object>();
            Dados = new List<object>();

        }
    }

    public class PadraoDelphiMulti
    {
        public List<PadraoDelphi> Multi { get; set; }
        public PadraoDelphiMulti()
        {
            Multi = new List<PadraoDelphi>();
        }
    }

}
