using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
    public class GerencialSintetico
    {
            public string kind { get; set; }
            public int totalitems { get; set; }
            public DadosPreco PrecosCacau { get; set; }
            public Receitas ReceitasSetor { get; set; }
            public Consolidado CacauSetor { get; set; }
            public DadosFolha Folhas { get; set; }
            public DadosInsumos Insumos { get; set; }
        // public IList<Periodo> Periodos { get; set; }

    }
    public class Receitas
    {
        public IList<ReceitaSetor> receitas { get; set; }
        public Receitas()
        {
            receitas = new List<ReceitaSetor>();
        }
    }

    public class ReceitaSetor
    {
        public string setor { get; set; }
        public string prod { get; set; }
        public string descricao { get; set; }
        public string tipodesc { get; set; }
        public double quant { get; set; }
        public double valor { get; set; }
        public Int32 tipo { get; set; }
    }


    public class Consolidado
    {
        public IList<CacauProducaoSetor> cacausetores { get; set; }
        public Consolidado()
        {
            cacausetores = new List<CacauProducaoSetor>();
        }
    }

    public class CacauProducaoSetor
    {
        public string setor { get; set; }
        public double area { get; set; }
        public double producao { get; set; }
        public double bulk_kg { get; set; }
        public double fino_kg { get; set; }
        public double po { get; set; }
    }



    public class DadosPreco
    {
        public DateTime inicio { get; set; }
        public DateTime fim { get; set; }
        public IList<PrecoCacau> precos { get; set; }
        public DadosPreco()
        {
            precos = new List<PrecoCacau>();
        }

    }
    public class PrecoCacau
    {
        public Int32 prod_tp { get; set; }
        public string descricao { get; set; }
        public Int32 certif { get; set; }
        public string certificacao { get; set; }
        public double valor { get; set; }
        public double quant { get; set; }
        public double pmedio { get; set; }
    }



    public class DadosFolha
    {
        public IList<FolhaClassificada> folhasetor { get; set; }
        public DadosFolha()
        {
            folhasetor = new List<FolhaClassificada>();
        }

    }
    public class FolhaClassificada
    {
        public string setor { get; set; }
        public double manejo { get; set; }
        public double beneficiamento { get; set; }
        public double adm { get; set; }
        public double transporte { get; set; }
        public double invest { get; set; }
        public double soma { get; set; }
    }


    public class DadosInsumos
    {
        public IList<InsumosClassificado> insumoscusteio { get; set; }
        public IList<InsumosClassificado> insumosinvest { get; set; }
        public DadosInsumos()
        {
            insumoscusteio = new List<InsumosClassificado>();
            insumosinvest = new List<InsumosClassificado>();
        }

    }
    public class InsumosClassificado
    {
        public string setor { get; set; }
        public double fertilizantes { get; set; }
        public double defensivos { get; set; }
        public double outros { get; set; }
        public double energia { get; set; }
        public double medicos { get; set; }
        public double epi { get; set; }
        public double vigia { get; set; }
        public double soma { get; set; }
    }
    


}
