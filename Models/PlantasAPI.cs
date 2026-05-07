using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{

    public class CadastroClones
    {
        public string kind { get; set; }
        public int totalitems { get; set; }
        public IList<DadosClone> Clones { get; set; }

    }


    public class DadosClone
    {  // para cada setor
        public int id { get; set; }
        public string COD { get; set; }
        public string NOME { get; set; }
        public int VARIEDADE { get; set; }
        public int COR { get; set; }
        public int ESTILO { get; set; }
        public int CORFRENTE { get; set; }
        public int CORFUNDO { get; set; }
    }


    public class DadosPlantas
    {
        public string kind { get; set; }
        public int totalitems { get; set; }
        public IList<Setor> setores { get; set; }
        public DadosPlantas()
        {
            setores = new List<Setor>();
            kind = "DadosPlantas";
        }

    }

    public class Setor
    {
       // public int SetorId { get; set; }
        public string descr { get; set; }
        public string setor { get; set; }
        public IList<Quadra> quadras { get; set; }
        public Int32 quadrasCount { get; set; }
        public Setor()
        {
            quadras = new List<Quadra>();
        }
    }

    public class Quadra
    {
        public Int32 quadrasId { get; set; }
        public string quadra { get; set; }
        public string descr { get; set; }
       // public string Setor { get; set; }
        public IList<Fila> filas { get; set; }
        public Int32 filasCount { get; set; }
        public Quadra()
        {
            filas = new List<Fila>();
        } 

    }

    public class Fila
    {
        public int idFila { get; set; } // =e o numero da fila (não o id)
        
        public IList<PlantaPt> plantas { get; set; }
        public Int32 plantasCount { get; set; }
        public Fila()
        {
            plantas = new List<PlantaPt>(); 
        }
    }
    public class PlantaPt
    {
        public Int32 idPlanta { get; set; }
        public DateTime dCadastro { get; set; }
        public string cultura { get; set; }
        public Int32 copa { get; set; } // area que ocupa
        public Int32 numPlanta { get; set; } // posição que ocupa dentro de uma fila
        public Cavalo cavalo { get; set; }
        public IList<Clone> clones { get; set; }
        public PosicaoGeografica posicaoGeografica { get; set; }
        public PlantaPt()
        {
            posicaoGeografica = new PosicaoGeografica();
            clones = new List<Clone>();
           // dCadastro = DateTime.MinValue;
           // copa = -1;
            //cavalo = new Cavalo();
        }
    }


    public class Cavalo // o "cavalo" são as informes sobre o "lugar geografico" geralmente qualquer planta 
    {
        public DateTime dDesmame { get; set; }
        public DateTime dMorte { get; set; }
        public DateTime dPlantio { get; set; }
        public Int32 idVaried { get; set; }

    }

    public class Clone 
    {
        public Int32 idClone { get; set; }
        public string basal { get; set; }
        public Int32 idVaried { get; set; }
        public DateTime dEnxerto { get; set; }
        public DateTime dMorte { get; set; }
   	    
    }

    public class PosicaoGeografica
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
        public double altura { get; set; }
        public PosicaoGeografica()
        {
            latitude = 0;
            longitude = 0;
            altura = 0;
        }

    }


}
