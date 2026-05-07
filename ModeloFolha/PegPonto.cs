using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA2021.ModeloFolha
{

    static public  class RotinasPonto
    {
        


        static  public IList<ObjPonto> PegPonto(DateTime tdata, DateTime datadigitada, string tipo)

        {
            IList<ObjPonto> result = new List<ObjPonto>();
            DateTime inicio, fim;
            inicio = new DateTime(tdata.Year, tdata.Month, 1);
            if ((tipo == "") || (tipo==null))
                fim = new DateTime(tdata.Year, tdata.Month,
                       DateTime.DaysInMonth(tdata.Year, tdata.Month));
            else
            {
                if (tipo == "W")

                    fim = DiadoPonto(datadigitada, DayOfWeek.Wednesday);


                else
                    fim = DiadoPonto(datadigitada, DayOfWeek.Thursday);
            }
            tdata = DiadoPonto(tdata, DayOfWeek.Thursday);
            //int ind_semana;
            bool temsabado;

            while (tdata <= fim)
            {
                ObjPonto objPonto = new ObjPonto();
                objPonto.semana = tdata;
                objPonto.temdomingo = false;
                objPonto.inddomingo = 0;
                objPonto.inicio_semana = tdata;
                objPonto.horas_padrao = 44;
                objPonto.ndias = 0;
                objPonto.fim_semana = objPonto.inicio_semana.AddDays(6);
                //    ind_semana = 1;
                if (inicio > objPonto.inicio_semana)
                    objPonto.inicio_semana = inicio;
                if (fim < objPonto.fim_semana)
                    objPonto.fim_semana = fim;
                objPonto.ndias = (int)(objPonto.fim_semana - objPonto.inicio_semana).TotalDays + 1;
                objPonto.diainicial = (7 - objPonto.ndias) + 1;
                if ((objPonto.fim_semana == fim) && (objPonto.ndias != 7))
                    objPonto.diainicial = 1;
                objPonto.diafinal = objPonto.diainicial + objPonto.ndias - 1;
                temsabado = false;
                objPonto.indsabado = 0;
                while (((objPonto.inicio_semana.AddDays(objPonto.inddomingo)) <= objPonto.fim_semana) && (!objPonto.temdomingo))
                {
                    if (((objPonto.inicio_semana.AddDays(objPonto.inddomingo)).DayOfWeek == DayOfWeek.Saturday) && (!temsabado))
                    {
                        temsabado = true;
                        objPonto.indsabado = objPonto.diainicial + objPonto.inddomingo;
                    }
                    if ((objPonto.inicio_semana.AddDays(objPonto.inddomingo)).DayOfWeek == DayOfWeek.Sunday)
                    {
                        objPonto.temdomingo = true;
                        break;
                    }
                    objPonto.inddomingo = objPonto.inddomingo + 1;
                };
                if (objPonto.inicio_semana < new DateTime(2012, 02, 29))
                {
                    if (!objPonto.temdomingo)
                        objPonto.inddomingo = 0;
                    else
                        objPonto.inddomingo = objPonto.diainicial + objPonto.inddomingo;
                }
                else
                {
                    if (!objPonto.temdomingo)
                    {
                        objPonto.inddomingo = 0;
                        if (temsabado)
                            objPonto.inddomingo = objPonto.diainicial + objPonto.inddomingo;
                    }
                    else
                        objPonto.inddomingo = objPonto.diainicial + objPonto.inddomingo;
                };

                result.Add(objPonto);
                tdata = tdata.AddDays(7);
            }

            for (int i = 0; i < result.Count; i++)
            {
                ObjPonto objPonto = result[i];

                if (((i == (result.Count - 1)) || (i == 0)) && objPonto.temdomingo)
                {
                    objPonto.horas_padrao = 0;
                    int j = 0;
                    while ((objPonto.inicio_semana.AddDays(j)) <= objPonto.fim_semana)
                    {
                        if (objPonto.inicio_semana.AddDays(j).DayOfWeek != DayOfWeek.Sunday)
                            if (objPonto.inicio_semana.AddDays(j).DayOfWeek != DayOfWeek.Saturday)
                                objPonto.horas_padrao = objPonto.horas_padrao + 4;
                            else
                                objPonto.horas_padrao = objPonto.horas_padrao + 8;
                        j = j + 1;
                    };
                }
            }
            return result;
        }


        public static DateTime DiadoPonto(DateTime tdata, DayOfWeek tconst)
        {
            DateTime result = tdata;
            while (result.DayOfWeek != tconst)   //Thrusday"
                result = result.AddDays(-1);
            return result;
        }

        
    }


    public class ObjPonto {
        public DateTime semana { get; set; }
        public DateTime inicio_semana { get; set; }
        public DateTime fim_semana { get; set; }
        public bool temdomingo { get; set; }
        public int inddomingo { get; set; }
        public int indsabado { get; set; }
        public decimal horas_padrao { get; set; }
        public int ndias { get; set; }
        public int diainicial { get; set; }
        public int diafinal { get; set; }
    }


}
