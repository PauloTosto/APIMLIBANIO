using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;

namespace ApiMLSA2021.ModeloFolha
{
    public class AtualizaFolha
    {
        GeraValores ovalores;
        List<CltFolha> ListaFolha;

        public AtualizaFolha(GeraValores param)
        {
            ovalores = param;
            ListaFolha = new List<CltFolha>();
        }
        public CltGleba Estemeshoras(ObjTrab oTrab)
        {
            CltGleba result = new CltGleba();

            //oGleba:= nil;
            foreach (var oGleba1 in oTrab.Vet2)
            {
                ObjGleba oGleba = oGleba1.Value;
                for (int i = 0; i < oGleba.Semana.Count; i++)
                {
                    CltGleba CodGleba = oGleba.Semana[i];
                    result.Diarias = result.Diarias + CodGleba.Diarias;
                    result.Diarias_adc = result.Diarias_adc + CodGleba.Diarias_adc;
                    result.Gratif_adc = result.Gratif_adc + CodGleba.Gratif_adc;
                    result.Horasfe = result.Horasfe + CodGleba.Horasfe;
                    result.Horas50 = result.Horas50 + CodGleba.Horas50;
                    result.Diariasn = result.Diariasn + CodGleba.Diariasn;
                    result.Horasfen = result.Horasfen + CodGleba.Horasfen;
                    result.Horas50n = result.Horas50n + CodGleba.Horas50n;
                    result.Horas100 = result.Horas100 + CodGleba.Horas100;
                    result.Horas_efetivas = result.Horas_efetivas + CodGleba.Horas_efetivas;

                }
            }
            return result;
        }

        private string tireosdecimais(string tlit)
        {
            string   result = "";
            for (int i = 1; i <= tlit.Length; i++)
                if ((tlit.Substring(i, 1) != ",") && (tlit.Substring(i, 1) != "."))
                    result = result + tlit.Substring(i, 1);
                else
                    break;
            return result;

        }

        private Decimal pttruncround(Decimal tvalor, int numero)
        {
            decimal tfrace, tint;
            int tfraceint;
            string tlit;
            decimal dividendo = 10.0M;
            if (numero==2) dividendo = 100.0M;
            else if (numero == 3) dividendo = 1000.0M;
            else if (numero == 4) dividendo = 10000.0M;
           
            tint = Convert.ToInt32(tvalor);

            tfrace = (tvalor - tint);
            tfrace = tfrace * dividendo;
            if (tfrace > 0)
            {
                //"0.0", CultureInfo.InvariantCultur
                tlit = tfrace.ToString("0.0");        //format('%2.1f', [tfrace]);
                tlit = tireosdecimais(tlit.Trim());
                tfraceint = Convert.ToInt32(tlit);
                tfrace = tfraceint / dividendo;
            }
            Decimal result = tint + tfrace;
            return result;
        }



        public CltGleba Estasemanahoras(ObjTrab oTrab, int i)
        {
            CltGleba result = new CltGleba();
            foreach (var oGleba1 in oTrab.Vet2)
            {
                ObjGleba oGleba = oGleba1.Value;
                if (i > (oGleba.Semana.Count - 1))
                    return result;
                else
                { CltGleba CodGleba = oGleba.Semana[i];
                    result.Diarias = result.Diarias + CodGleba.Diarias;
                    result.Diarias_adc = result.Diarias_adc + CodGleba.Diarias_adc;
                    result.Gratif_adc = result.Gratif_adc + CodGleba.Gratif_adc;
                    result.Horasfe = result.Horasfe + CodGleba.Horasfe;
                    result.Horas50 = result.Horas50 + CodGleba.Horas50;
                    result.Diariasn = result.Diariasn + CodGleba.Diariasn;
                    result.Horasfen = result.Horasfen + CodGleba.Horasfen;
                    result.Horas50n = result.Horas50n + CodGleba.Horas50n;
                    result.Horas100 = result.Horas100 + CodGleba.Horas100;
                    result.Horas_efetivas = result.Horas_efetivas + CodGleba.Horas_efetivas;
                    result.Vlrdiaria = CodGleba.Vlrdiaria;
                }
            }
            return result;
        }



        private decimal Domingo_hextra(decimal thoras, decimal tsal)
        {
            Decimal result = 0;
            if (thoras == 0)
                return result;
            if (ovalores.inicio < Convert.ToDateTime("01/01/2012"))
                result = Math.Round((thoras * (tsal / 240)), 2);
            else
                result = Math.Round((thoras * ((tsal / 220) * 2.0M)), 2);
            return result;
        }
        private decimal Normal_hextra(decimal thoras, decimal tsal)
        {
            Decimal result = 0;
            if (thoras == 0)
                return result;
            result = Math.Round((thoras * ((tsal / 220) * 1.5M)), 2);
            return result;
        }
        private decimal Noturno_hextra(decimal thoras, decimal tsal)
        {
            Decimal result = 0;
            if (thoras == 0)
                return result;
            result = Math.Round((thoras * ((tsal / 220) * 2.25M)), 2);
            return result;
        }

        private decimal Calcinss(DateTime tdata, decimal tvalor)
        {
            //SELECT data, faixa, valor1, valor2, taxa FROM TABINSS  ORDER BY DATA DESC,faixa
            decimal result = 0;
            string anomes = tdata.Year.ToString() + tdata.Month.ToString();
            Decimal valormax = 0;
            Decimal taxamax = 0;
            //int res = 0;
            DateTime datasai =DateTime.MinValue;
            foreach (DataRow orow in ovalores.tabinss.Rows)
            {
                string anomestabela = Convert.ToDateTime(orow["DATA"]).Year.ToString() +
                    Convert.ToDateTime(orow["DATA"]).Month.ToString();
                if (anomestabela.CompareTo(anomes) > 0)
                    continue;
                if (datasai == DateTime.MinValue)
                    datasai = Convert.ToDateTime(orow["DATA"]);
                else
                   if (datasai != Convert.ToDateTime(orow["DATA"]))
                    break;

                //if ((anomestabela.CompareTo(anomes) <= 0)  )
               // {

                //}
                if ((Convert.ToDecimal(orow["VALOR1"]) <= tvalor) && (Convert.ToDecimal(orow["VALOR2"]) >= tvalor))
                {
                    result = (Convert.ToDecimal(orow["TAXA"]) / 100) * tvalor;
                    break;
                }
                else
                if (Convert.ToDecimal(orow["TAXA"]) > taxamax)
                {
                    valormax = Convert.ToDecimal(orow["VALOR2"]);
                    taxamax = Convert.ToDecimal(orow["TAXA"]);
                }

                
            }
            if ((result == 0) && (tvalor > valormax))
            {
                result = ((taxamax / 100) * valormax);
            }
            // no INSS quando alcanÇar

            if ((result != 0) && (anomes.CompareTo("200203") > 0 ))
               result= pttruncround(result, 2);
           
            return result;
        }
        private Decimal Calcirf(string tcod, DateTime tdata,
                  Decimal tvalor, Decimal tinss,int ndepir)
        {
            Decimal result= 0;
            string anomes = tdata.Year.ToString() + tdata.Month.ToString();
            tvalor = tvalor - tinss;
            //bool pesquise_depend= false;
            Decimal irded= 0;
            foreach (DataRow orow in ovalores.tabir.Rows)
            {
                string anomestabela = Convert.ToDateTime(orow["DATA"]).Year.ToString() +
                    Convert.ToDateTime(orow["DATA"]).Month.ToString();
                if (anomestabela.CompareTo(anomes) > 0)
                    continue;
                
                if ((Convert.ToDecimal(orow["BASE1"]) <= tvalor) && (Convert.ToDecimal(orow["BASE2"]) >= tvalor)
                  && (Convert.ToDecimal(orow["ALIQ"]) == 0))
                {
                    result = -1;
                    continue;
                }
                //if (!pesquise_depend)
                //{

                //    irded = Math.Round(ndepir * Convert.ToDecimal(orow["DeduGeral"]), 2);                   //PesqDeduzIR(tcod, tdata);
                //    tvalor = tvalor - irded;
                //    pesquise_depend= true;
                //}
                if ((Convert.ToDecimal(orow["BASE1"]) <= tvalor) && (Convert.ToDecimal(orow["BASE2"]) >= tvalor))
                {
                    irded = Math.Round(ndepir * Convert.ToDecimal(orow["DeduGeral"]), 2);                   //PesqDeduzIR(tcod, tdata);
                    tvalor = tvalor - irded;
                    result = ((Convert.ToDecimal(orow["ALIQ"]) / 100) * tvalor) -
                          Convert.ToDecimal(orow["DEDUZIR"]);
                    break;
                }
            }
            if (result == -1) 
            {
                result = 0;
            }
            // no INSS quando alcanÇar

            if ((result != 0) && (anomes.CompareTo("200203") > 0))
                result = pttruncround(result, 2);




            return result;
        }

        private Decimal Calc_salfam(DateTime tdata,
          Decimal tvalor, int depend)
        {
            Decimal result = 0;
            string anomes = tdata.Year.ToString() + tdata.Month.ToString();
            foreach (DataRow orow in ovalores.tabsalfam.Rows)
            {
                string anomestabela = Convert.ToDateTime(orow["DATA"]).Year.ToString() +
                    Convert.ToDateTime(orow["DATA"]).Month.ToString();
                if (anomestabela.CompareTo(anomes) > 0)
                    continue;

                if ((Convert.ToDecimal(orow["VALOR1"]) <= tvalor) && (Convert.ToDecimal(orow["VALOR2"]) >= tvalor))
                {
                    result = Math.Round(Convert.ToDecimal(orow["SALFAM"]) * depend, 2);
                    break;
                }
            }
            return result;
        }
        public bool Execute()
        {
            Boolean result = true;
            CltGleba Vet_Salario;
            int dias_uteis = 0;
            foreach (var oponto in ovalores.Pontos)
                dias_uteis = dias_uteis + oponto.ndias;

            int ndias_periodo = ovalores.fim.Subtract(ovalores.inicio).Days + 1;

            decimal totalfolha = 0;
            decimal total_ferias = 0;
            decimal total_decimo = 0;
            decimal total_fgts = 0;

            foreach (var oTrab1 in ovalores.ListaTrab)
            {
                ObjTrab oTrab = oTrab1.Value;
                string tponto = "";

                for (int j = 0; j < oTrab.Vet3.Count(); j++)
                    tponto = tponto + oTrab.Vet3[j];

                CltGleba Vet_Horas = Estemeshoras(oTrab);

                decimal tdias = Math.Round((Vet_Horas.Diarias / 8), 2);

                if (!((tdias != 0) || (tponto != "") || (Vet_Horas.Horasfe != 0) ||
                (Vet_Horas.Diarias_adc != 0) || (Vet_Horas.Gratif_adc != 0) ||
               (Vet_Horas.Horas50 != 0) || (Vet_Horas.Horas100 != 0) || (tponto != "")))
                    continue;

                {
                    decimal tsal = 0;
                    Boolean tdemi = false;
                    int tdep = 0;
                    decimal dias_trab = 0;
                    if (!(ovalores.listaDados.ContainsKey(oTrab1.Key)))
                        continue;
                    ListaDados oDados = ovalores.listaDados[oTrab1.Key];
                    tsal = oDados.Tsal;
                    dias_trab = oDados.Dias_trab;
                    // para os nao demitidos
                    decimal dia_real = Math.Round(tsal / ndias_periodo, 4);

                    // calculo de horas extras simples (ou seja trabalho no domingo e feriados)
                    Vet_Salario = new CltGleba();
                    Vet_Salario.Diarias = Math.Round(((Vet_Horas.Diarias / 8) * dia_real), 2);
                    // horas normais
                    if (Vet_Horas.Diarias_adc > 0)
                    {
                        Vet_Salario.Diarias_adc =
                          Math.Round(((Vet_Horas.Diarias_adc / 8) * dia_real), 2);
                    }
                    if (Vet_Horas.Gratif_adc > 0)
                    {
                        Vet_Salario.Diarias_adc = Vet_Salario.Diarias_adc +
                        Vet_Horas.Gratif_adc;
                    }

                    Vet_Salario.Horasfe = Domingo_hextra(Vet_Horas.Horasfe, tsal);
                    // horas em feriados
                    Vet_Salario.Horas50 = Normal_hextra(Vet_Horas.Horas50, tsal);
                    // horas extra 50 %
                    if (ovalores.fim < Convert.ToDateTime("01/01/2012"))
                    {
                        Vet_Salario.Horas100 = Noturno_hextra(Vet_Horas.Horas100, tsal);
                        // horas extra 100 %
                    }
                    else
                    {
                        if ((Vet_Horas.Diariasn + Vet_Horas.Horasfen + Vet_Horas.Horas50n) > 0)

                        {

                            Vet_Salario.Diariasn =
                              Math.Round(((Vet_Horas.Diariasn / 8) * dia_real), 2);
                            // horas normais
                            Vet_Salario.Horasfen = Domingo_hextra(Vet_Horas.Horasfen, tsal);
                            // horas em feriados
                            Vet_Salario.Horas50n = Normal_hextra(Vet_Horas.Horas50n, tsal);
                            // caculo do adcional noturno                                          // horas extra 50 %
                            Vet_Salario.Horas100 =
                              Math.Round(((Vet_Salario.Diariasn + Vet_Salario.Horasfen +
                              Vet_Salario.Horas50n) * 0.25M), 2);
                        }
                    }
                    //try
                    //{
                    //           MANDAR o ObjTRab
                    //    Vet_reg = Grave_Real_Corrente(Vet_Salario, Vet_Horas,
                    //     TObjCadast(ListaCad.Objects[indcad]).gleba, tponto, tsal, dia_real,
                    //     ndias_periodo, dias_trab, TObjCadast(ListaCad.Objects[indcad]));
                    //}
                    //catch (Exception)
                    //{ }

                    totalfolha = (totalfolha + Vet_Salario.Diarias + Vet_Salario.Diarias_adc
                     + Vet_Salario.Horasfe + Vet_Salario.Horas50 + Vet_Salario.Horas100);
                    //if (Vet_reg.Count > 0) 
                    //{
                    //  for j = 0 to Vet_reg.Count - 1 do
                    //        {
                    //    Vet_SalEduc.Add(Vet_reg[j]);

                    //        }
                    //}
                }
            }






            return result;
        }


        

        private IList<int> Grave_Real_Corrente(CltGleba salmes, CltGleba horasmes, string tcentro, string tponto,
            decimal tsal, decimal dia_real, int ndias_periodo, int dias_trab, ListaDados objcad, ObjTrab oTrab, string codtrab)
        {
            //ObjGleba oGleba;
            //ObjFerias ovaloresFerias;
            //Decimal total_ferias = 0, total_decimo = 0, totalfolha = 0, total_fgts = 0;

            List<int> result = new List<int>();
            //if ((salmes.Diarias + salmes.Diarias_adc + salmes.Horasfe + salmes.Horas50 +
            // salmes.Horas100) == 0)
            //{
            //    CltFolha ofolha = new CltFolha();
            //    ofolha.Trab = codtrab;
            //    ofolha.Data = ovalores.fim;
            //    ofolha.Centro = tcentro;
            //    //implementar
            //    ofolha.Setor = ""; //oSetores.SetorAtualData(tcentro, fim);
            //    if (oTrab.Vet2.Count() > 0)
            //    {
            //        oGleba = oTrab.Vet2.First().Value;
            //        ofolha.Num_mod = oGleba.Nummod;
            //        ofolha.Codser = oGleba.Codser;
            //    }
            //    if (objcad.Emferias)
            //    {
            //        ovaloresFerias = ValoresFerias(oTrab, ovalores.fim);
            //        total_ferias = total_ferias + Math.Round(((ovaloresFerias.Prov_ferias / 12) * 1.3333M), 2);
            //        total_decimo = total_decimo + Math.Round((ovaloresFerias.Prov_ferias / 12), 2);
            //        ofolha.Ferias = Math.Round(((ovaloresFerias.Prov_ferias / 12) * 1.3333M), 2);
            //        ofolha.Decimo = Math.Round((ovaloresFerias.Prov_ferias / 12), 2);
            //    }
            //    ofolha.Ponto = tponto;
            //    ofolha.Faltas = oTrab.Vet7.Fi;

            //    ListaFolha.Add(ofolha);
            //    result.Add(ListaFolha.Count - 1);
            //    return result;
            //}
            //else
            //{
            //    List<CltGleba> Horasefetivas;
            //    List<int> Reg_hxs, Reg_hxa, Reg_hxn, Reg_centro, Reg_salario, Reg_gratif;

            //    CltGleba rsalmes = new CltGleba();
            //    CltGleba Vet_tot = new CltGleba();
            //    CltGleba Vet_horas = new CltGleba();
            //    CltGleba Vet_salario = new CltGleba();

            //    rsalmes.Diarias = salmes.Diarias;
            //    rsalmes.Horasfe = salmes.Horasfe;
            //    rsalmes.Horas50 = salmes.Horas50;
            //    rsalmes.Horas100 = salmes.Horas100;
            //    rsalmes.Diarias_adc = salmes.Diarias_adc;

            //    Horasefetivas = new List<CltGleba>();
            //    Reg_hxs = new List<int>();
            //    Reg_hxa = new List<int>();
            //    Reg_hxn = new List<int>();

            //    Reg_centro = new List<int>();
            //    Reg_salario = new List<int>();
            //    Reg_gratif = new List<int>();
            //    for (int i = 0; i < ovalores.Pontos.Count; i++)
            //    {
            //        CltGleba ocltgleba = Estasemanahoras(oTrab, i);
            //        if (ocltgleba.Vlrdiaria == 0)
            //            ocltgleba.Vlrdiaria = dia_real;
            //        ocltgleba.Diarias = Math.Round(((ocltgleba.Diarias / 8) * ocltgleba.Vlrdiaria), 2);
            //        ocltgleba.Diarias_adc = Math.Round(((ocltgleba.Diarias_adc / 8) * ocltgleba.Vlrdiaria), 2);
            //        if (ocltgleba.Gratif_adc > 0)
            //            ocltgleba.Diarias_adc = ocltgleba.Diarias_adc + ocltgleba.Gratif_adc;
            //        Horasefetivas.Add(ocltgleba);
            //    }

            //    decimal tsalariorateio = 0;
            //    for (int i = 0; i < Horasefetivas.Count; i++)
            //    {
            //        CltGleba ocltgleba = Horasefetivas[i];
            //        if (ocltgleba.Horas_efetivas != 0)
            //            tsalariorateio = tsalariorateio + ocltgleba.Diarias;
            //    }
            //    tsalariorateio = (rsalmes.Diarias - tsalariorateio);
            //    if (tsalariorateio < 0)      tsalariorateio = 0;
            
            //    // calcule os valores de salario para cada centro de resultado
            //    foreach (var oGleba1 in oTrab.Vet2) // para cada gleba/bloco/setor
            //    {
            //        oGleba = oGleba1.Value;
            //        Vet_horas = new CltGleba();
            //        Vet_salario = new CltGleba();
            //        // verifca as horas efetivas de cada gleba/ servico
            //      /*  for (int i_semana = 0; i_semana < oGleba.Semana.Count; i_semana++)
            //        {
            //            CltGleba ocltgleba = oGleba.Semana[i_semana];
            //            Vet_horas.Horas_efetivas = Vet_horas.Horas_efetivas +
            //            ocltgleba.Horas_efetivas;
            //        }*/

            //        for (int i_semana = 0; i_semana < oGleba.Semana.Count; i_semana++)
            //        {
            //            CltGleba ocltgleba = oGleba.Semana[i_semana];
            //            Vet_horas.Horas_efetivas = Vet_horas.Horas_efetivas +
            //               ocltgleba.Horas_efetivas;

            //            Vet_horas.Diarias = Vet_horas.Diarias + ocltgleba.Diarias;
            //            Vet_horas.Diarias_adc = Vet_horas.Diarias_adc + ocltgleba.Diarias_adc;
            //            Vet_horas.Gratif_adc = Vet_horas.Gratif_adc + ocltgleba.Gratif_adc;
            //            Vet_horas.Horasfe = Vet_horas.Horasfe + ocltgleba.Horasfe;
            //            Vet_horas.Horas50 = Vet_horas.Horas50 + ocltgleba.Horas50;
            //            Vet_horas.Diariasn = Vet_horas.Diariasn + ocltgleba.Diariasn;
            //            Vet_horas.Horasfen = Vet_horas.Horasfen + ocltgleba.Horasfen;
            //            Vet_horas.Horas50n = Vet_horas.Horas50n + ocltgleba.Horas50n;

            //            Vet_horas.Horas100 = Vet_horas.Horas100 + ocltgleba.Horas100;
            //            Vet_horas.Quant = Vet_horas.Quant + ocltgleba.Quant;
            //            if (ocltgleba.Vlrdiaria == 0)
            //                ocltgleba.Vlrdiaria = dia_real;
            //            Vet_salario.Diarias = Vet_salario.Diarias +
            //              Math.Round(((ocltgleba.Diarias / 8) * ocltgleba.Vlrdiaria), 2);
            //            Vet_salario.Diarias_adc = Vet_salario.Diarias_adc +
            //              Math.Round(((ocltgleba.Diarias_adc / 8) * ocltgleba.Vlrdiaria), 2);
            //            Vet_salario.Diarias_adc = Vet_salario.Diarias_adc + ocltgleba.Gratif_adc;
            //            Vet_salario.Horasfe = Vet_salario.Horasfe + Domingo_hextra(ocltgleba.Horasfe,
            //              tsal); // horas em feriados
            //            Vet_salario.Horas50 = Vet_salario.Horas50 + Normal_hextra(ocltgleba.Horas50,
            //              tsal); // horas extra 50 %
            //            if (ovalores.fim < Convert.ToDateTime("01/01/2012"))
            //            {
            //                Vet_salario.Horas100 = Vet_salario.Horas100 +
            //                  Noturno_hextra(ocltgleba.Horas100, tsal); // horas extra 100 %
            //            }
            //            else
            //            {
            //                if ((Vet_horas.Diariasn + Vet_horas.Horasfen + Vet_horas.Horas50n) > 0)

            //                {
            //                    Vet_salario.Diariasn = Vet_salario.Diariasn +
            //                      Math.Round(((ocltgleba.Diarias / 8) * ocltgleba.Vlrdiaria), 2);
            //                    Vet_salario.Horasfen = Vet_salario.Horasfen +
            //                      Domingo_hextra(ocltgleba.Horasfe, tsal); // horas em feriados
            //                    Vet_salario.Horas50n = Vet_salario.Horas50n +
            //                      Normal_hextra(ocltgleba.Horas50, tsal); // horas extra 50 %

            //                    // caculo do adcional noturno                                          // horas extra 50 %
            //                    Vet_salario.Horas100 =
            //                      Math.Round((Vet_salario.Diariasn + Vet_salario.Horasfen +
            //                      Vet_salario.Horas50n) * 0.25M, 2);
            //                }
            //            }
            //        }


            //        if ((Vet_salario.Diarias + Vet_salario.Diarias_adc + Vet_salario.Horasfe +
            //                 Vet_salario.Horas50 + Vet_salario.Horas100) != 0)
            //        {
            //            CltFolha ofolha = new CltFolha();
            //            ListaFolha.Add(ofolha);
            //            ofolha.Trab = codtrab;
            //            ofolha.Data = ovalores.fim;
            //            //implementar
            //            ofolha.Setor = ""; //oSetores.SetorAtualData(tcentro, fim);
            //            ofolha.Hx = Vet_horas.Diarias;
            //            ofolha.Salario = Vet_salario.Diarias;
            //            // FieldbyName("SALARIO").asFloat = Vet_salario.Diarias;
            //            ofolha.Gratif = Vet_salario.Diarias_adc;
            //            ofolha.Hxs = Vet_horas.Horasfe;
            //            ofolha.Vlr_hxs = Vet_salario.Horasfe;
            //            ofolha.Hxa = Vet_horas.Horas50;
            //            ofolha.Vlr_hxa = Vet_salario.Horas50;
            //            ofolha.Hxn = Vet_horas.Horas100;
            //            ofolha.Vlr_hxn = Vet_salario.Horas100;
            //            ofolha.Centro = oGleba.Fazmov;
            //            ofolha.Quadra = oGleba.Bl;
            //            ofolha.Num_mod = oGleba.Nummod;
            //            ofolha.Codser = oGleba.Codser;
            //            ofolha.Quant = Vet_horas.Quant;
            //            ofolha.Hefetiva = Vet_horas.Horas_efetivas;

            //            ofolha.Setor = oGleba.Fazmov.Substring(1, 2);
                        
            //            // aqui reparto a folha para que reflita os custos de cada Gleba
            //            // inclusão 
            //            result.Add(ListaFolha.Count - 1);

            //            rsalmes.Diarias = rsalmes.Diarias - ofolha.Salario;
            //            rsalmes.Diarias_adc = rsalmes.Diarias_adc - ofolha.Gratif;
            //            rsalmes.Horasfe = rsalmes.Horasfe - ofolha.Vlr_hxs;
            //            rsalmes.Horas50 = rsalmes.Horas50 - ofolha.Vlr_hxa;
            //            rsalmes.Horas100 = rsalmes.Horas100 - ofolha.Vlr_hxn;

            //            Vet_tot.Diarias = Vet_tot.Diarias - ofolha.Salario;
            //            Vet_tot.Diarias_adc = Vet_tot.Diarias_adc - ofolha.Gratif;
            //            Vet_tot.Horasfe = Vet_tot.Horasfe - ofolha.Vlr_hxs;
            //            Vet_tot.Horas50 = Vet_tot.Horas50 - ofolha.Vlr_hxa;
            //            Vet_tot.Horas100 = Vet_tot.Horas100 - ofolha.Vlr_hxn;

            //            Reg_centro.Add(ListaFolha.Count - 1);

            //            if (ofolha.Salario != 0)
            //                Reg_salario.Add(ListaFolha.Count - 1);
            //            if (ofolha.Gratif != 0)
            //                Reg_gratif.Add(ListaFolha.Count - 1);
            //            if (ofolha.Vlr_hxs != 0)
            //                Reg_hxs.Add(ListaFolha.Count - 1);
            //            if (ofolha.Vlr_hxa != 0)  //FieldbyName("VLR_HXA").asFloat != 0
            //                Reg_hxa.Add(ListaFolha.Count - 1);
            //            if (ofolha.Vlr_hxn != 0) //FieldbyName("VLR_HXN").asFloat != 0
            //                Reg_hxn.Add(ListaFolha.Count - 1);

            //        }
            //    }
            //    // with adocltfolhageral do
            //    //   begin

            //    if ((Reg_salario.Count > 0) && (rsalmes.Diarias != 0))
            //    {
            //        if (Reg_salario[Reg_salario.Count - 1] < ListaFolha.Count)
            //        {
            //            CltFolha ofolha = ListaFolha[Reg_salario[Reg_salario.Count - 1]];
            //            ofolha.Salario = ofolha.Salario + rsalmes.Diarias;
            //        }
            //        Vet_tot.Diarias = Vet_tot.Diarias + rsalmes.Diarias;
            //    }

            //    if ((Reg_gratif.Count > 0) && (rsalmes.Diarias_adc != 0))
            //    {
            //        if (Reg_gratif[Reg_gratif.Count - 1] < ListaFolha.Count)
            //        {
            //            CltFolha ofolha = ListaFolha[Reg_gratif[Reg_gratif.Count - 1]];
            //            ofolha.Gratif = ofolha.Gratif + rsalmes.Diarias_adc;
            //        }
            //        Vet_tot.Diarias_adc = Vet_tot.Diarias_adc + rsalmes.Diarias_adc;
            //    }

            //    if ((Reg_hxs.Count > 0) && (rsalmes.Horasfe != 0))
            //    {
            //        if (Reg_hxs[Reg_hxs.Count - 1] < ListaFolha.Count)
            //        {
            //            CltFolha ofolha = ListaFolha[Reg_hxs[Reg_hxs.Count - 1]];
            //            ofolha.Vlr_hxs = ofolha.Vlr_hxs + rsalmes.Horasfe;
            //        }
            //        Vet_tot.Horasfe = Vet_tot.Horasfe + rsalmes.Horasfe;
            //    }
            //    if ((Reg_hxa.Count > 0) && (rsalmes.Horas50 != 0))
            //    {
            //        if (Reg_hxa[Reg_hxa.Count - 1] < ListaFolha.Count)
            //        {
            //            CltFolha ofolha = ListaFolha[Reg_hxa[Reg_hxa.Count - 1]];
            //            ofolha.Vlr_hxa = ofolha.Vlr_hxa + rsalmes.Horas50;
            //        }
            //        Vet_tot.Horas50 = Vet_tot.Horas50 + rsalmes.Horas50;
            //    }

            //    if ((Reg_hxn.Count > 0) && (rsalmes.Horas100 != 0))
            //    {
            //        if (Reg_hxn[Reg_hxn.Count - 1] < ListaFolha.Count)
            //        {
            //            CltFolha ofolha = ListaFolha[Reg_hxn[Reg_hxn.Count - 1]];
            //            ofolha.Vlr_hxn = ofolha.Vlr_hxn + rsalmes.Horas100;
            //        }
            //        // POrque as HORAS100 estao somando nas HORAS50 ?????????? no original do DELPHI????
            //        Vet_tot.Horas50 = Vet_tot.Horas100 + rsalmes.Horas100;
            //    }

            //    Decimal r_salario = salmes.Diarias + salmes.Horasfe + salmes.Horas50 +
            //                 salmes.Horas100 + salmes.Diarias_adc;

            //    Decimal tsalario = r_salario;
            //    Decimal tferias_inss = Math.Round(((tsalario / 12) * 1.333M), 2);
            //    Decimal tferias = tferias_inss; // + ptRound((0.027 * tFERIAS_INSS), 2);
            //    Decimal tdecimo_inss = Math.Round((tsalario / 12), 2);
            //    Decimal tdecimo = tdecimo_inss; // + ptRound((0.027 * TDECIMO_INSS), 2);

            //    /// ENTRAR O CONCEITO DE SALARIO CONTRIBUIÇAO
            //    // O SEJA SE O EMPREGADO NESTE MES TEVE OGOZO DE FERIAS //
            //    // O VALOR DAS FERIAS // O INSS TEM QUE SER RECALCULADO E
            //    // A DIFERENCA LANCADO NO SALARIO CONTRIBUICAO

            //    Decimal salario_ferias = 0; // valor virtual que será utilizado para o rateio
            //                                // de provisoes de ferias e decimo quando o trabalhador estiver em gozo de ferias

            //    Decimal tinss = Calcinss(ovalores.fim, tsalario);
            //    Decimal r_inss = tinss;
            //    Decimal tirfonte = Calcirf(codtrab, ovalores.fim, tsalario, tinss,objcad.Irdepend);
            //    Decimal r_irfonte = tirfonte;

            //    Decimal tfgts = pttruncround(((ovalores.vlrfgts / 100) * tsalario), 2);
            //      //  Valor_fgts(tsalario, ovalores.fim);
            //    Decimal r_fgts = tfgts;

            //    total_fgts = total_fgts + tfgts;

            //    Decimal tsalfam = 0;

            //    if (!objcad.Emferias)
            //    {
            //        int tdepend = objcad.Ndepend;
            //        // Pesquise_Dep(ListaTRab[indTRab],fim);  // pg_110b.prg
            //        if (tdepend > 0)
            //        {
            //            tsalfam = Calc_salfam(ovalores.fim, tsalario, tdepend);
            //            if (dias_trab != 0)
            //                tsalfam = Math.Round((dias_trab / ndias_periodo) * tsalfam, 2);
            //        }
            //    }
            //    else
            //    {
            //        if (ovalores.fim >= Convert.ToDateTime("01/04/2009"))
            //        {
            //            ovaloresFerias = ValoresFerias(oTrab, ovalores.fim);

            //            // verifica se a faixa de contribuição p/ desc.INSS mudou!
            //            Decimal insssalcontrib = Calcinss(ovalores.fim, (ovaloresFerias.Salcontrib + tsalario));
            //            if (insssalcontrib >= (ovaloresFerias.Inss + tinss))
            //            { // analise a diferença à maior
            //                insssalcontrib = insssalcontrib - (ovaloresFerias.Inss + tinss);
            //                if (insssalcontrib > 0.02M)  // se a dif.for maior q 0,02
            //                {
            //                    tinss = tinss + insssalcontrib;
            //                    r_inss = tinss;
            //                }
            //            }
            //            else
            //            {
            //                // tinss = InssSalContrib - ovaloresFerias.INSS;
            //                r_inss = insssalcontrib - ovaloresFerias.Inss; // tinss;
            //            }
            //            // calcula se o salario familia mudou de faixa em função do Salario Contrib. (ferias+salario)
            //            int tdepend = objcad.Ndepend;
            //            // Pesquise_Dep(ListaTRab[indTRab],fim);  // pg_110b.prg
            //            if (tdepend > 0)
            //            {
            //                tsalfam = Calc_salfam(ovalores.fim,
            //                 (tsalario + ovaloresFerias.Salcontrib), tdepend);
            //                if (tsalfam > ovaloresFerias.Salfam)
            //                { // diferença a mais pago no SALFAM . OQUE FAZER???
            //                    tsalfam = (tsalfam - ovaloresFerias.Salfam);
            //                }
            //                else
            //                    tsalfam = 0;

            //            }

            //            salario_ferias = ovaloresFerias.Prov_ferias;
            //        }
            //    }
            //    decimal r_salfam = tsalfam;

            //    decimal maiorrateio = 0;
            //    int regPivot = -1;

            //    // verifica se existe algum lançamento de férias isolado
            //    // e afere tudo aí

            //    //  // usarei o R_FERIAS E R_DECIMO para auxiliar nesta passagem...
            //    //R_Ferias = tFerias;
            //    // R_DEcimo = TDecimo;

            //    bool rateio_ferias = false;
            //    if (salario_ferias != 0)
            //    {
            //        for (int i = 0; i < Reg_centro.Count; i++)
            //        {
            //            if (Reg_centro[Reg_centro.Count - 1] < ListaFolha.Count)
            //            {
            //                CltFolha ofolha = ListaFolha[Reg_centro[Reg_centro.Count - 1]];
            //                if ((ofolha.Salario + ofolha.Gratif + ofolha.Vlr_hxa +
            //                 ofolha.Vlr_hxs + ofolha.Vlr_hxn) == 0)
            //                {
            //                    ofolha.Ferias = Math.Round(((ovaloresFerias.Prov_ferias / 12) * 1.3333M), 2);
            //                    ofolha.Decimo = Math.Round((ovaloresFerias.Prov_ferias / 12), 2);
            //                    total_ferias = total_ferias + ofolha.Ferias;
            //                    total_decimo = total_decimo + ofolha.Decimo;

            //                    salario_ferias = 0;
            //                    rateio_ferias = true;
            //                    break;

            //                }
            //            }


            //        }
            //        if (!rateio_ferias)
            //        {
            //            tferias = tferias +
            //             Math.Round(((ovaloresFerias.Prov_ferias / 12) * 1.3333M), 2);
            //            tdecimo = tdecimo + Math.Round((ovaloresFerias.Prov_ferias / 12), 2);
            //        }
            //    }
            //    // usei o r_ferias e r_decimo para acrescentar o valor das parcelas que
            //    // porconta do lancamento de valor salario zero do pessoal com gozo integeral de ferias no mes
              
            //    // calcula fgts sobre provisão - (desativado)
            //    // Tfgts_Fe = Valor_FGts(tFerias, fim);
            //    // RFgts_fE = Tfgts_Fe;

            //    // Tfgts_Dec = Valor_FGts(tDEcimo, fim);
            //    // RFgts_Dec = Tfgts_Dec;

            //    total_ferias = total_ferias + tferias;
            //    total_decimo = total_decimo + tdecimo;

            //    //
            //    Decimal r_ferias = tferias;
            //    Decimal r_decimo = tdecimo;

                                
            //    Decimal trateio = 0;
            //    regPivot = -1;
            //    // rateiro dos valores pelos centro visando precisão numerica
            //    for (int i = 0; i < Reg_centro.Count; i++)
            //    {
            //        if (Reg_centro[i] >= ListaFolha.Count) continue;

            //        CltFolha ofolha = ListaFolha[Reg_centro[i]];
            //        trateio = (ofolha.Salario + ofolha.Gratif
            //                  + ofolha.Vlr_hxa + ofolha.Vlr_hxs +
            //                            ofolha.Vlr_hxn) / tsalario;

            //        ofolha.Fgts = Math.Round(trateio * tfgts, 2);
            //        ofolha.Salfam = Math.Round(trateio * tsalfam, 2);
            //        ofolha.Inss = Math.Round(trateio * tinss, 2);
            //        ofolha.Irfonte = Math.Round(trateio * tirfonte, 2);
            //        ofolha.Ferias = Math.Round(trateio * tferias, 2);
            //        ofolha.Decimo = Math.Round(trateio * tdecimo, 2);
            //        //   ofolha.FGTS_FE = Math.Round(trateio * Tfgts_Fe, 2);
            //        //  ofolha.FGTS_DEC = Math.Round(trateio * Tfgts_Dec, 2);
            //        //  ofolha.MULTA_FGTS = Math.Round(trateio * TMulta_FGTS, 2);



            //        if (maiorrateio < trateio)

            //        {
            //            maiorrateio = trateio;
            //            regPivot = Reg_centro[i];
            //        }
            //        r_fgts = r_fgts - ofolha.Fgts;
            //        r_salfam = r_salfam - ofolha.Salfam;
            //        r_inss = r_inss - ofolha.Inss;
            //        r_irfonte = r_irfonte - ofolha.Irfonte;
            //        r_ferias = r_ferias - ofolha.Ferias;
            //        r_decimo = r_decimo - ofolha.Decimo;
            //        // RFgts_fE = RFgts_fE - ofolha.FGTS_FE;
            //        // RFgts_Dec = RFgts_Dec - ofolha.FGTS_DEC;
            //        // RMulta_Fgts = RMulta_Fgts - ofolha.MULTA_FGTS;

            //    }

            //    if (regPivot != -1)
            //    {
            //        CltFolha ofolha = ListaFolha[regPivot];

            //        ofolha.Fgts = ofolha.Fgts + r_fgts;
            //        ofolha.Inss = ofolha.Inss + r_inss;
            //        ofolha.Irfonte = ofolha.Irfonte +
            //          r_irfonte;
            //        ofolha.Salfam = ofolha.Salfam + r_salfam;
            //        ofolha.Ferias = ofolha.Ferias + r_ferias;
            //        ofolha.Decimo = ofolha.Decimo + r_decimo;
            //        //  ofolha.FGTS_FE = ofolha.FGTS_FE
            //        //    + RFgts_fE;
            //        //  ofolha.FGTS_DEC = ofolha.FGTS_DEC +
            //        //  RFgts_Dec;
            //        // ofolha.MULTA_FGTS = ofolha.MULTA_FGTS +
            //        //  RMulta_Fgts;
            //        ofolha.Ponto = tponto;
            //        ofolha.Faltas = oTrab.Vet7.Fi;
            //    }
            //}
            return result;
        }
        /*
         * function TAtualizaFolha.Grave_Real_Corrente(SalMes, horasMes: TCLTGleba;
  tcentro, tponto: string; tsal, dia_real: double;
  ndias_periodo, dias_trab: integer; objcad: TObjCadast): TList;
var
  ttrab, tsetoratual: string;
  tdata: TDateTime;
  tfgts, tsalario, tsalfam, tinss, tFerias, TDecimo, tsalariorateio, trateio,
    tIRFONTE, R_IRFONTE: double;
  tFERIAS_INSS, TDECIMO_INSS: double;

  R_Fgts, R_SalFam, R_Inss, R_Ferias, R_Salario, R_DEcimo, maiorrateio: double;

  i, ind_gleba, i_semana, tdepend: integer;
  Vet_Horas, Vet_Salario, Vet_tot., RSALMES, oCLTGLEBA: TCLTGleba;
  Tfgts_Fe, RFgts_fE, Tfgts_Dec, RFgts_Dec, TMulta_FGTS, RMulta_Fgts: double;
  tcampo: string;
  HorasEfetivas, Reg_HXS, Reg_HXA, Reg_HXN, Reg_Centro, Reg_SAlario, Vet_reg,
    Reg_Gratif: TList;

  oTrab: TObjTrab;
  oGleba: TObjGleba;
  regPivot, obook: TobjBookMark;

  ovaloresFerias: TObjFerias;
  // objcad :TobjCadast;
  InssSalContrib: double;
  // indcad : integer;
  salario_ferias: double;
  rateio_ferias: Boolean;
begin

  result := TList.Create;
  Reg_HXS := TList.Create;
  Reg_HXA := TList.Create;
  Reg_HXN := TList.Create;
  Reg_Centro := TList.Create;
  Reg_SAlario := TList.Create;
  Reg_Gratif := TList.Create;
  
  HorasEfetivas := TList.Create;

  for i := 0 to Campo_Mov.Count - 1 do
  begin
    oCLTGLEBA := EstaSemanaHoras(i);
    with oCLTGLEBA do
    begin
      if VlrDiaria = 0 
        VlrDiaria := dia_real;
      Diarias := ptRound(((Diarias / 8) * VlrDiaria), 2);
      Diarias_ADC := ptRound(((Diarias_ADC / 8) * VlrDiaria), 2);
      if (GRATIF_ADC > 0) 
        Diarias_ADC := Diarias_ADC + GRATIF_ADC;
    end;
    HorasEfetivas.Add(oCLTGLEBA);
  end;

  // parte do salario ganho sem que tenha sido efetivamente trabalhado
  // ?? est'a incompleto deverias considerar as horas efetivamente trabalhadas incluindo extra
  tsalariorateio := 0;
  for i := 0 to HorasEfetivas.Count - 1 do
  begin
    oCLTGLEBA := HorasEfetivas[i];
    with oCLTGLEBA do
    begin
      if Horas_Efetivas <> 0 
        tsalariorateio := tsalariorateio + Diarias;
    end;

  end;
  tsalariorateio := (RSALMES.Diarias - tsalariorateio);
  if tsalariorateio < 0 
    tsalariorateio := 0;

  oTrab := TObjTrab(ListaTRab.Objects[IndTrab]);

  // calcule os valores de salario para cada centro de resultado
  for ind_gleba := 0 to oTrab.Vet2.Count - 1 do // para cada gleba/bloco/setor
  begin
    oGleba := TObjGleba(oTrab.Vet2.Objects[ind_gleba]);
    with Vet_Horas do
    begin
      Diarias := 0;
      Diarias_ADC := 0;
      HorasFe := 0;
      Horas50 := 0;
      DiariasN := 0;
      HorasFeN := 0;
      Horas50N := 0;
      GRATIF_ADC := 0;
      Horas100 := 0;
      Horas_Efetivas := 0;
      Quant := 0;
    end;
    with Vet_Salario do
    begin
      Diarias := 0;
      Diarias_ADC := 0;
      GRATIF_ADC := 0;
      HorasFe := 0;
      Horas50 := 0;
      DiariasN := 0;
      HorasFeN := 0;
      Horas50N := 0;
      Horas100 := 0;
      Horas_Efetivas := 0;
      Quant := 0;
    end;
    // verifca as horas efetivas de cada gleba servico
    for i_semana := 0 to oGleba.semana.Count - 1 do
    begin
      oCLTGLEBA := TCLTGleba(oGleba.semana[i_semana]);
      Vet_Horas.Horas_Efetivas := Vet_Horas.Horas_Efetivas +
        oCLTGLEBA.Horas_Efetivas;
    end;

    for i_semana := 0 to oGleba.semana.Count - 1 do
    begin
      oCLTGLEBA := TCLTGleba(oGleba.semana[i_semana]);
      with oCLTGLEBA do
      begin
        Vet_Horas.Diarias := Vet_Horas.Diarias + Diarias;
        Vet_Horas.Diarias_ADC := Vet_Horas.Diarias_ADC + Diarias_ADC;
        Vet_Horas.GRATIF_ADC := Vet_Horas.GRATIF_ADC + GRATIF_ADC;
        Vet_Horas.HorasFe := Vet_Horas.HorasFe + HorasFe;
        Vet_Horas.Horas50 := Vet_Horas.Horas50 + Horas50;
        Vet_Horas.DiariasN := Vet_Horas.DiariasN + DiariasN;
        Vet_Horas.HorasFeN := Vet_Horas.HorasFeN + HorasFeN;
        Vet_Horas.Horas50N := Vet_Horas.Horas50N + Horas50N;

        Vet_Horas.Horas100 := Vet_Horas.Horas100 + Horas100;
        Vet_Horas.Quant := Vet_Horas.Quant + Quant;
        if VlrDiaria = 0 
          VlrDiaria := dia_real;
        Vet_Salario.Diarias := Vet_Salario.Diarias +
          ptRound(((Diarias / 8) * VlrDiaria), 2);
        Vet_Salario.Diarias_ADC := Vet_Salario.Diarias_ADC +
          ptRound(((Diarias_ADC / 8) * VlrDiaria), 2);
        Vet_Salario.Diarias_ADC := Vet_Salario.Diarias_ADC + GRATIF_ADC;
        Vet_Salario.HorasFe := Vet_Salario.HorasFe + Domingo_HExtra(HorasFe,
          tsal); // horas em feriados
        Vet_Salario.Horas50 := Vet_Salario.Horas50 + Normal_HExtra(Horas50,
          tsal); // horas extra 50 %
        if (fim < strtodate('01/01/2012')) 
        begin
          Vet_Salario.Horas100 := Vet_Salario.Horas100 +
            Noturno_HExtra(Horas100, tsal); // horas extra 100 %
        end
        else
        begin
          if ((Vet_Horas.DiariasN + Vet_Horas.HorasFeN + Vet_Horas.Horas50N) > 0)
          
          begin
            Vet_Salario.DiariasN := Vet_Salario.DiariasN +
              ptRound(((Diarias / 8) * VlrDiaria), 2);
            Vet_Salario.HorasFeN := Vet_Salario.HorasFeN +
              Domingo_HExtra(HorasFe, tsal); // horas em feriados
            Vet_Salario.Horas50N := Vet_Salario.Horas50N +
              Normal_HExtra(Horas50, tsal); // horas extra 50 %

            // caculo do adcional noturno                                          // horas extra 50 %
            Vet_Salario.Horas100 :=
              ptRound((Vet_Salario.DiariasN + Vet_Salario.HorasFeN +
              Vet_Salario.Horas50N) * 0.25, 2);
          end;
        end;
      end;

    end;

    if (Vet_Salario.Diarias + Vet_Salario.Diarias_ADC + Vet_Salario.HorasFe +
      Vet_Salario.Horas50 + Vet_Salario.Horas100) <> 0 
    begin
      with adocltfolhageral do
      begin
        append;
        FieldbyName('TRAB').asString := ListaTRab[IndTrab];
        FieldbyName('DATA').AsDateTime := fim;
        FieldbyName('HX').asFloat := Vet_Horas.Diarias;
        FieldbyName('SALARIO').asFloat := Vet_Salario.Diarias;
        FieldbyName('GRATIF').asFloat := Vet_Salario.Diarias_ADC;
        FieldbyName('HXS').asFloat := Vet_Horas.HorasFe;
        FieldbyName('VLR_HXS').asFloat := Vet_Salario.HorasFe;
        FieldbyName('HXA').asFloat := Vet_Horas.Horas50;
        FieldbyName('VLR_HXA').asFloat := Vet_Salario.Horas50;
        FieldbyName('HXN').asFloat := Vet_Horas.Horas100;
        FieldbyName('VLR_HXN').asFloat := Vet_Salario.Horas100;
        FieldbyName('CENTRO').asString := oGleba.FAZMOV;
        FieldbyName('QUADRA').asString := oGleba.BL;
        FieldbyName('NUM_MOD').asString := oGleba.NUM_MOD;
        FieldbyName('CODSER').asString := oGleba.CODSER;
        FieldbyName('QUANT').asFloat := Vet_Horas.Quant;
        FieldbyName('HEFETIVA').asFloat := Vet_Horas.Horas_Efetivas;

        FieldbyName('SETOR').asString := copy(oGleba.FAZMOV, 1, 2);
        // oSetores.SetorAtualData(oGleba.FAZMOV,fim);

        try
          post;
        except // MyClass.Free;
        end;
        obook := TobjBookMark.Create;
        obook.bmark := GetBookMark;
        result.Add(obook);
        with RSALMES do
        begin
          Diarias := Diarias - FieldbyName('SALARIO').asFloat;
          Diarias_ADC := Diarias_ADC - FieldbyName('GRATIF').asFloat;
          HorasFe := HorasFe - FieldbyName('VLR_HXS').asFloat;
          Horas50 := Horas50 - FieldbyName('VLR_HXA').asFloat;
          Horas100 := Horas100 - FieldbyName('VLR_HXN').asFloat;
        end;
        with Vet_tot. do
        begin
          Diarias := Diarias + FieldbyName('SALARIO').asFloat;
          Diarias_ADC := Diarias_ADC - FieldbyName('GRATIF').asFloat;
          HorasFe := HorasFe + FieldbyName('VLR_HXS').asFloat;
          Horas50 := Horas50 + FieldbyName('VLR_HXA').asFloat;
          Horas100 := Horas100 + FieldbyName('VLR_HXN').asFloat;
        end;

        Reg_Centro.Add(obook);
        if FieldbyName('SALARIO').asFloat <> 0 
          Reg_SAlario.Add(obook);
        if FieldbyName('GRATIF').asFloat <> 0 
          Reg_Gratif.Add(obook);
        if FieldbyName('VLR_HXS').asFloat <> 0 
          Reg_HXS.Add(obook);
        if FieldbyName('VLR_HXA').asFloat <> 0 
          Reg_HXA.Add(obook);
        if FieldbyName('VLR_HXN').asFloat <> 0 
          Reg_HXN.Add(obook);

      end;
    end;
  end;
  with adocltfolhageral do
  begin
    if (Reg_SAlario.Count > 0) and (RSALMES.Diarias <> 0) 
    begin
      GotoBookMark(TobjBookMark(Reg_SAlario[Reg_SAlario.Count - 1]).bmark);
      edit;
      FieldbyName('SALARIO').asFloat := FieldbyName('SALARIO').asFloat +
        RSALMES.Diarias;
      try
        post;
      except
      end;
      Vet_tot..Diarias := Vet_tot..Diarias + RSALMES.Diarias;
    end;
    if (Reg_Gratif.Count > 0) and (RSALMES.Diarias_ADC <> 0) 
    begin
      GotoBookMark(TobjBookMark(Reg_Gratif[Reg_Gratif.Count - 1]).bmark);
      edit;
      FieldbyName('GRATIF').asFloat := FieldbyName('GRATIF').asFloat +
        RSALMES.Diarias_ADC;
      try
        post;
      except
      end;
      Vet_tot..Diarias_ADC := Vet_tot..Diarias_ADC + RSALMES.Diarias_ADC;
    end;
    if (Reg_HXS.Count > 0) and (RSALMES.HorasFe <> 0) 
    begin
      GotoBookMark(TobjBookMark(Reg_HXS[Reg_HXS.Count - 1]).bmark);
      edit;
      FieldbyName('VLR_HXS').asFloat := FieldbyName('VLR_HXS').asFloat +
        RSALMES.HorasFe;
      try
        post;
      except

      end;
      Vet_tot..HorasFe := Vet_tot..HorasFe + RSALMES.HorasFe;
    end;
    if (Reg_HXA.Count > 0) and (RSALMES.Horas50 <> 0) 
    begin
      GotoBookMark(TobjBookMark(Reg_HXA[Reg_HXA.Count - 1]).bmark);
      edit;
      FieldbyName('VLR_HXA').asFloat := FieldbyName('VLR_HXA').asFloat +
        RSALMES.Horas50;
      try
        post;
      except

      end;

      Vet_tot..Horas50 := Vet_tot..Horas50 + RSALMES.Horas50;
    end;
    if (Reg_HXN.Count > 0) and (RSALMES.Horas100 <> 0) 
    begin
      GotoBookMark(TobjBookMark(Reg_HXN[Reg_HXN.Count - 1]).bmark);
      edit;
      FieldbyName('VLR_HXN').asFloat := FieldbyName('VLR_HXN').asFloat +
        RSALMES.Horas100;
      try
        post;
      except
      end;

      Vet_tot..Horas50 := Vet_tot..Horas100 + RSALMES.Horas100;
    end;
  end;

  R_Salario := SalMes.Diarias + SalMes.HorasFe + SalMes.Horas50 +
    SalMes.Horas100 + SalMes.Diarias_ADC;
  tsalario := R_Salario;
  tFERIAS_INSS := ptRound(((tsalario / 12) * 1.333), 2);
  tFerias := tFERIAS_INSS; // + ptRound((0.027 * tFERIAS_INSS), 2);
  TDECIMO_INSS := ptRound((tsalario / 12), 2);
  TDecimo := TDECIMO_INSS; // + ptRound((0.027 * TDECIMO_INSS), 2);

  /// ENTRAR O CONCEITO DE SALARIO CONTRIBUIÇAO
  // O SEJA SE O EMPREGADO NESTE MES TEVE OGOZO DE FERIAS //
  // O VALOR DAS FERIAS // O INSS TEM QUE SER RECALCULADO E
  // A DIFERENCA LANCADO NO SALARIO CONTRIBUICAO

  salario_ferias := 0; // valor virtual que será utilizado para o rateio
  // de provisoes de ferias e decimo quando o trabalhador estiver em gozo de ferias

  tinss := CalcInss(fim, tsalario);
  R_Inss := tinss;
  tIRFONTE := CalcIRF(ListaTRab[IndTrab], fim, tsalario, tinss);
  R_IRFONTE := tIRFONTE;

  tfgts := Valor_FGts(tsalario, fim);
  R_Fgts := tfgts;

  total_fgts := total_fgts + tfgts;

  tsalfam := 0;

  if not objcad.emferias 
  begin
    tdepend := objcad.ndepend;
    // Pesquise_Dep(ListaTRab[indTRab],fim);  // pg_110b.prg
    IF tdepend > 0 
    begin
      tsalfam := Calc_SalFAm(fim, tsalario, tdepend);
      if dias_trab <> 0 
        tsalfam := ptRound((dias_trab / ndias_periodo) * tsalfam, 2);
    end;
  end
  else
  begin
    if (fim >= strtodate('01/04/2009')) 
    begin
      ovaloresFerias := ValoresFerias(ListaTRab[IndTrab], fim);

      // verifica se a faixa de contribuição p/ desc.INSS mudou!
      InssSalContrib := CalcInss(fim, (ovaloresFerias.Salcontrib + tsalario));
      if (InssSalContrib >= (ovaloresFerias.INSS + tinss)) 
      begin // analise a diferença à maior
        InssSalContrib := InssSalContrib - (ovaloresFerias.INSS + tinss);
        If InssSalContrib > 0.02  // se a dif.for maior q 0,02
        begin
          tinss := tinss + InssSalContrib;
          R_Inss := tinss;
        end;
      end
      else
      begin
        // tinss := InssSalContrib - ovaloresFerias.INSS;
        R_Inss := InssSalContrib - ovaloresFerias.INSS; // tinss;
      end;
      // calcula se o salario familia mudou de faixa em função do Salario Contrib. (ferias+salario)
      tdepend := objcad.ndepend;
      // Pesquise_Dep(ListaTRab[indTRab],fim);  // pg_110b.prg
      IF tdepend > 0 
      begin
        tsalfam := Calc_SalFAm(fim,
          (tsalario + ovaloresFerias.Salcontrib), tdepend);
        if (tsalfam > ovaloresFerias.SALFAM) 
        begin // diferença a mais pago no SALFAM . OQUE FAZER???
          tsalfam := (tsalfam - ovaloresFerias.SALFAM);
        end
        else
          tsalfam := 0;

      end;

      salario_ferias := ovaloresFerias.Prov_Ferias;
    end;
  end;
  R_SalFam := tsalfam;

  maiorrateio := 0;
  regPivot := nil;

  // verifica se existe algum lançamento de férias isolado
  // e afere tudo aí

//  // usarei o R_FERIAS E R_DECIMO para auxiliar nesta passagem...
  //R_Ferias := tFerias;
 // R_DEcimo := TDecimo;

  rateio_ferias := false;
  if (salario_ferias <> 0) 
  begin
    for i := 0 TO Reg_Centro.Count - 1 do
    begin
      with adocltfolhageral do
      begin
        GotoBookMark(TobjBookMark(Reg_Centro[i]).bmark);

        if ((FieldbyName('SALARIO').asFloat + FieldbyName('GRATIF').asFloat +
          FieldbyName('VLR_HXA').asFloat + FieldbyName('VLR_HXS').asFloat +
          FieldbyName('VLR_HXN').asFloat) = 0) 
        begin
          edit;
          FieldbyName('FERIAS').asFloat :=
            ptRound(((ovaloresFerias.Prov_Ferias / 12) * 1.3333), 2);
          FieldbyName('DECIMO').asFloat :=
            ptRound((ovaloresFerias.Prov_Ferias / 12), 2);

        //  FieldbyName('FGTS_FE').asFloat := Valor_FGts(FieldbyName('FERIAS').asFloat, fim);
         // FieldbyName('FGTS_DEC').asFloat := Valor_FGts(FieldbyName('DECIMO').asFloat, fim);

          post;
          total_ferias := total_ferias + FieldbyName('FERIAS').asFloat;
          total_decimo := total_decimo+ FieldbyName('DECIMO').asFloat;;

          salario_ferias := 0;
          rateio_ferias := true;
          break;
        end;

      end;
    end;
    if (not rateio_ferias) 
    begin
      tFerias := tFerias +
        ptRound(((ovaloresFerias.Prov_Ferias / 12) * 1.3333), 2);
      tDEcimo := tDEcimo + ptRound((ovaloresFerias.Prov_Ferias / 12), 2);
    end;
  end;
  // usei o r_ferias e r_decimo para acrescentar o valor das parcelas que
  // porconta do lancamento de valor salario zero do pessoal com gozo integeral de ferias no mes
  // calcula fgts sobre provisão
 // Tfgts_Fe := Valor_FGts(tFerias, fim);
 // RFgts_fE := Tfgts_Fe;

 // Tfgts_Dec := Valor_FGts(tDEcimo, fim);
 // RFgts_Dec := Tfgts_Dec;

  total_ferias := total_ferias + tFerias;
  total_decimo := total_decimo + tDEcimo;

  //
  R_Ferias := tFerias;
  R_Decimo := tDECIMO;






  // provisionamento do fgts sobre a provisao de ferias e decimo

 // TMulta_FGTS := ptRound(((tfgts + Tfgts_Fe + Tfgts_Dec) * 0.40), 2);
 // RMulta_Fgts := TMulta_FGTS;





  // tsalario := tsalario + salario_ferias;

  // rateio_ferias := false;

  for i := 0 TO Reg_Centro.Count - 1 do
  begin
    with adocltfolhageral do
    begin
      GotoBookMark(TobjBookMark(Reg_Centro[i]).bmark);

      trateio := (FieldbyName('SALARIO').asFloat + FieldbyName('GRATIF').asFloat
        + FieldbyName('VLR_HXA').asFloat + FieldbyName('VLR_HXS').asFloat +
        FieldbyName('VLR_HXN').asFloat) / tsalario;

      edit;
      FieldbyName('FGTS').asFloat := ptRound(trateio * tfgts, 2);
      FieldbyName('SALFAM').asFloat := ptRound(trateio * tsalfam, 2);
      FieldbyName('INSS').asFloat := ptRound(trateio * tinss, 2);
      FieldbyName('IRFONTE').asFloat := ptRound(trateio * tIRFONTE, 2);
      FieldbyName('FERIAS').asFloat := ptRound(trateio * tFerias, 2);
      FieldbyName('DECIMO').asFloat := ptRound(trateio * TDecimo, 2);
   //   FieldbyName('FGTS_FE').asFloat := ptRound(trateio * Tfgts_Fe, 2);
    //  FieldbyName('FGTS_DEC').asFloat := ptRound(trateio * Tfgts_Dec, 2);
    //  FieldbyName('MULTA_FGTS').asFloat := ptRound(trateio * TMulta_FGTS, 2);
      try
        post;
      except
      end;

      IF maiorrateio < trateio 
      begin
        maiorrateio := trateio;
        regPivot := TobjBookMark(Reg_Centro[i]);
      end;
      R_Fgts := R_Fgts - FieldbyName('FGTS').asFloat;
      R_SalFam := R_SalFam - FieldbyName('SALFAM').asFloat;
      R_Inss := R_Inss - FieldbyName('INSS').asFloat;
      R_IRFONTE := R_IRFONTE - FieldbyName('IRFONTE').asFloat;
      R_Ferias := R_Ferias - FieldbyName('FERIAS').asFloat;
      R_DEcimo := R_DEcimo - FieldbyName('DECIMO').asFloat;
     // RFgts_fE := RFgts_fE - FieldbyName('FGTS_FE').asFloat;
     // RFgts_Dec := RFgts_Dec - FieldbyName('FGTS_DEC').asFloat;
     // RMulta_Fgts := RMulta_Fgts - FieldbyName('MULTA_FGTS').asFloat;
    end;
  END;

  if regPivot <> nil 
  begin
    with adocltfolhageral do
    begin
      GotoBookMark(regPivot.bmark);
      edit;
      FieldbyName('FGTS').asFloat := FieldbyName('FGTS').asFloat + R_Fgts;
      FieldbyName('INSS').asFloat := FieldbyName('INSS').asFloat + R_Inss;
      FieldbyName('IRFONTE').asFloat := FieldbyName('IRFONTE').asFloat +
        R_IRFONTE;
      FieldbyName('SALFAM').asFloat := FieldbyName('SALFAM').asFloat + R_SalFam;
      FieldbyName('FERIAS').asFloat := FieldbyName('FERIAS').asFloat + R_Ferias;
      FieldbyName('DECIMO').asFloat := FieldbyName('DECIMO').asFloat + R_DEcimo;
    //  FieldbyName('FGTS_FE').asFloat := FieldbyName('FGTS_FE').asFloat
    //    + RFgts_fE;
    //  FieldbyName('FGTS_DEC').asFloat := FieldbyName('FGTS_DEC').asFloat +
      //  RFgts_Dec;
     // FieldbyName('MULTA_FGTS').asFloat := FieldbyName('MULTA_FGTS').asFloat +
      //  RMulta_Fgts;
      FieldbyName('PONTO').asString := tponto;
      try
        FieldbyName('FALTAS').AsInteger :=
          TObjTrab(ListaTRab.Objects[IndTrab]).Vet7.FI;
      except
      end;

      try
        post;
      except
      end;

      // FreeBookMark(regPivot);
    end;
  end;

  Reg_HXS.Destroy;
  Reg_HXA.Destroy;
  Reg_HXN.Destroy;
  Reg_Centro.Destroy;
  Reg_SAlario.Destroy;
  Reg_Gratif.Destroy;

end;

         */




    }
}
