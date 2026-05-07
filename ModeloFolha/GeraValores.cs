using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Specialized;
using System.Threading.Tasks;
using System.Data;

//using System.Data.Common;
//using System.Data.SqlTypes;
using System.Data.SqlClient;

namespace ApiMLSA2021.ModeloFolha
{
    public class GeraValores
    {
        public Dictionary<string, ObjTrab> ListaTrab { get; set; }
        public IList<ObjPonto> Pontos { get; set; }
        public Dictionary<string, ListaDados> listaDados { get; set; }
        public Dictionary<string, Codigo> tabcodigo { get; set; }
        public Dictionary<string, CltGratif> tabgratif { get; set; }

        public DataTable tabinss { get; set; } //SELECT data, faixa, valor1, valor2, taxa FROM TABINSS  ORDER BY DATA DESC,faixa
        public DataTable tabir { get; set; } //SELECT  data, faixa, base1, base2, aliq, deduzir FROM TABIR  ORDER BY DATA DESC,faixa
        /*SELECT TABIR.data, faixa, base1, base2, aliq, TABIR.deduzir,
 (SELECT MAX(irdedu.DEDUCAO) from irdedu where (TABIR.Data = IRDEDU.DATA) ) deduGeral
FROM TABIR
 ORDER BY TABIR.DATA DESC, faixa;*/
        //public DataTable tabirdedu { get; set; }//SELECT data, deducao FROM IRDEDU ORDER BY DATA DESC
        public DataTable tabsalfam { get; set; }//SELECT data, faixa, valor1, valor2, salfam FROM SALFAM ORDER BY DATA DESC,faixa
        

        public IList<DataTable> cltpontos { get; set; }
        public DateTime inicio { get; set; }
        public DateTime fim { get; set; }
        public Decimal salminimo { get; set; }
        public Decimal vlrfgts { get; set; }


        public GeraValores(Modelos param)
        {
            ListaTrab = new Dictionary<string, ObjTrab>();
            Pontos = RotinasPonto.PegPonto(param.Inicio, param.Datadigitada, param.Tipo);
            listaDados = new Dictionary<string, ListaDados>();
            tabcodigo = new Dictionary<string, Codigo>();
            inicio = param.Inicio;
            fim = param.Fim;
        }

        //public bool Execute()
        //{
        //    bool result = true;
        //    bool desconta_remun;
        //    for (int i = 0; i < Pontos.Count(); i++)
        //    {
        //        ObjPonto oponto = Pontos[i];

        //        IEnumerable<DataRow> cltponto = cltpontos[i].Rows.Cast<DataRow>();

        //        ObjTrab oTrab = null;
        //        ObjVet3 oVet3 = null;
        //        IEnumerable<DataRow> oh = cltponto.Select().Distinct(x => x.Field<string>("TRAB"));
        //        var linhasdistinct = cltponto.Select(c => new { trab = c.Table.Columns["TRAB"] }).Distinct().ToList();
        //    }
        //    return result;
        //}

        public bool Execute()
        {

            bool result = true;
            bool desconta_remun = false;
            ObjGleba oGleba = null;

            List<string> Vet_sabado = new List<string>();
            for (int i = 1; i <= 4; i++)
                Vet_sabado.Add(' ' + i.ToString());
            for (int i = 1; i <= 9; i++)
                Vet_sabado.Add('.' + i.ToString());
            for (int i = 1; i <= 4; i++)
                Vet_sabado.Add('C' + i.ToString());


            for (int i = 0; i < Pontos.Count(); i++)
            {
                ObjPonto oponto = Pontos[i];

                DataTable cltponto = cltpontos[i];

                ObjTrab oTrab = null;
                ObjVet3 oVet3 = null;
                string ttrab = "";
                //DiaCodigo oDiaCodigo;
                foreach (DataRow orow in cltponto.Rows)
                {

                    if (!(ListaTrab.ContainsKey(orow["TRAB"].ToString())))
                    {
                        oTrab = new ObjTrab();
                        if (listaDados.ContainsKey(orow["TRAB"].ToString()))
                        {
                            oTrab.Ret_admi = listaDados[orow["TRAB"].ToString()].Ret_admi;
                            oTrab.Ret_demi = listaDados[orow["TRAB"].ToString()].Ret_demi;
                            oTrab.Dataadmi = listaDados[orow["TRAB"].ToString()].Dataadmi;
                            oTrab.Datademi = listaDados[orow["TRAB"].ToString()].Datademi;
                        }
                        for (int j = 0; j < Pontos.Count; j++)
                        {
                            ObjVet3 ovet3 = new ObjVet3();
                            for (int z = 0; z < 7; z++)
                            {
                                DiaCodigo odiacodigo = new DiaCodigo();
                                ovet3.Dados.Add(odiacodigo);
                            }
                            oTrab.Vet3.Add(ovet3);
                        }
                        ListaTrab.Add(orow["TRAB"].ToString(), oTrab);
                    }
                    if (ttrab != orow["TRAB"].ToString())
                    {
                        oTrab = ListaTrab[orow["TRAB"].ToString()];
                        desconta_remun = true;
                        oVet3 = oTrab.Vet3[i];
                        ttrab = orow["TRAB"].ToString();
                    }
                    //enquanto for o mesmo trabalhador
                    if (orow["TIPOMOV"].ToString().ToUpper() != "D")
                        continue;

                    if ((orow["FAZMOV"].ToString() == "") && (orow["BL"].ToString() == "") &&
                        (orow["NUM_MOD"].ToString() == "") && (orow["CODSER"].ToString() == "") &&
                        (orow["DIA1"].ToString() == "") && (orow["DIA2"].ToString() == "") &&
                  (orow["DIA3"].ToString() == "") && (orow["DIA4"].ToString() == "") &&
                  (orow["DIA5"].ToString() == "") && (orow["DIA6"].ToString() == "") &&
                  (orow["DIA6"].ToString() == ""))
                        continue;

                    //  oTrab.Vet2.
                    CltGleba CodGleba;
                    if (!(oTrab.Vet2.ContainsKey(orow["FAZMOV"].ToString() +
                        orow["BL"].ToString() + orow["NUM_MOD"].ToString() +
                          orow["CODSER"].ToString())))
                    {
                        oGleba = new ObjGleba();
                        oGleba.Fazmov = orow["FAZMOV"].ToString();
                        oGleba.Bl = orow["BL"].ToString();
                        oGleba.Nummod = orow["NUM_MOD"].ToString();
                        oGleba.Codser = orow["CODSER"].ToString();


                        for (int j = 0; j < Pontos.Count(); j++)
                        {
                            CodGleba = new CltGleba();
                            oGleba.Semana.Add(CodGleba);
                        }
                        oTrab.Vet2.Add(orow["FAZMOV"].ToString() +
                           orow["BL"].ToString() + orow["NUM_MOD"].ToString() +
                             orow["CODSER"].ToString(), oGleba);
                    }
                    else
                        oGleba = oTrab.Vet2[orow["FAZMOV"].ToString() +
                           orow["BL"].ToString() + orow["NUM_MOD"].ToString() +
                             orow["CODSER"].ToString()];

                    CodGleba = oGleba.Semana[i];
                    //rotinas de quantificação de serviço
                    if (Convert.ToDecimal(orow["QUANT"]) != 0)
                        CodGleba.Quant = CodGleba.Quant + Convert.ToDecimal(orow["QUANT"]);
                    if (orow["OK"].ToString().Trim() != "")
                    { // alterei aqui em junho de 2011

                        CodGleba.Quant = CodGleba.Quant; /*+
                        PegQuantidade(orow["BL"].ToString(),
                      orow["CODSER"].ToString(), orow["NUM_MOD"].ToString(),
                       oponto.semana, oponto.semana);
                        */
                        CodGleba.Ok = "X";

                    }
                    CltGratif oCltGratif = null;
                    if (tabgratif.ContainsKey(orow["SETOR"].ToString() +
                         orow["CODSER"].ToString()))
                        oCltGratif = tabgratif[orow["SETOR"].ToString() +
                         orow["CODSER"].ToString()];
                    else
                        if (tabgratif.ContainsKey("  " +
                         orow["CODSER"].ToString()))
                    {
                        oCltGratif = tabgratif["  " +
                                 orow["CODSER"].ToString()];
                    }
                    if (oCltGratif != null)
                    {
                        if ((oCltGratif.Perc_diaria == 0) && (oCltGratif.Vlr_real > 0) &&
                           (Convert.ToDecimal(orow["QUANT"]) > 0))
                        {
                            CodGleba.Gratif_adc = CodGleba.Gratif_adc +
                              (Convert.ToDecimal(orow["QUANT"]) * oCltGratif.Vlr_real);
                            DiaCodigo DiaCodigo = oVet3.Dados[oponto.diainicial - 1];
                            DiaCodigo.Gratif_adc = DiaCodigo.Gratif_adc +
                              Math.Round((Convert.ToDecimal(orow["QUANT"]) *
                              oCltGratif.Vlr_real), 2);
                            oVet3.Dados[oponto.diainicial - 1] = DiaCodigo;
                            oCltGratif = null;
                        }
                        
                    }
            
            for (int j = oponto.diainicial; j <= oponto.diafinal; j++)
                    {
                        if (oTrab.Ret_demi || oTrab.Ret_admi)
                        {
                            if (oTrab.Ret_demi &&
                            (oponto.semana.AddDays(j - 1) > oTrab.Datademi))
                                continue;
                            if (oTrab.Ret_admi &&
                       (oponto.semana.AddDays(j - 1) < oTrab.Dataadmi))
                                continue;
                        }
                        string campo = "DIA" + j.ToString().Trim();
                        if (orow[campo].ToString().Trim() == "")
                            continue;
                        if (!tabcodigo.ContainsKey(orow[campo].ToString()))
                            continue;                        // ShowMessage('Tabela de Codigo Incoerente :' + FieldbyName(campo) .asString);
                        Codigo oCodigo = tabcodigo[orow[campo].ToString()];
                        Boolean tret;
                        DiaCodigo DiaCodigo = oVet3.Dados[j - 1];
                        if ((oCodigo.Horas50 == 0) && (oCodigo.Horas100 == 0))
                        {


                            tret = false;
                            for (int z = 0; z < DiaCodigo.Vetcod.Count(); z++) //Low(DiaCodigo.Vetcod) to High(DiaCodigo.Vetcod)
                            {
                                if (DiaCodigo.Vetcod[z] == "  ")
                                {
                                    DiaCodigo.Vetcod[z] = oCodigo.Indcod;
                                    tret = true;
                                    break;
                                }
                            }
                            if (tret == false)
                            {
                                DiaCodigo.Vetcod.Add(oCodigo.Indcod);
                            }
                        }

                        if (oCodigo.Indcod == "FI")
                        {
                            oTrab.Vet7.Fi = oTrab.Vet7.Fi + 1;
                            desconta_remun = true;
                        }
                        if (oCodigo.Indcod == "A")
                            oTrab.Vet7.Doenca = oTrab.Vet7.Doenca + 1;


                        if (oCodigo.Indcod == "FE")
                            oTrab.Vet7.Fe = oTrab.Vet7.Fe + 1;
                        if ((oponto.temdomingo) && (j == oponto.inddomingo))
                            desconta_remun = true;



                        // horario normal
                        oCodigo.Diarias = Math.Round(oCodigo.Diarias, 4); // verificar ptRound se há necessidade de implementar

                        if (oCodigo.Diarias > 0)
                        {

                            if (fim < Convert.ToDateTime("01/01/2012"))
                            {

                                if ((oponto.inddomingo == j) && (oCodigo.Horas_efetivas > 0))

                                {
                                    CodGleba.Horasfe = CodGleba.Horasfe + oCodigo.Diarias;
                                    DiaCodigo.Horas_extra = DiaCodigo.Horas_extra +
                                      oCodigo.Diarias;
                                    if (orow["NOTURNO"].ToString() == "X")
                                    {
                                        CodGleba.Horasfen = CodGleba.Horasfen + oCodigo.Diarias;
                                        DiaCodigo.Horas_extran = DiaCodigo.Horas_extran +
                                          oCodigo.Diarias;
                                    }
                                }
                                else // caso de sabado
                                  if ((oponto.indsabado == j) &&
                                    (Vet_sabado.IndexOf(oCodigo.Indcod) != -1))
                                {
                                    CodGleba.Diarias = CodGleba.Diarias +
                                      (oCodigo.Diarias * 2);
                                    DiaCodigo.Diarias = DiaCodigo.Diarias +
                                      (oCodigo.Diarias * 2);
                                    if (orow["NOTURNO"].ToString() == "X")
                                    {
                                        CodGleba.Diariasn = CodGleba.Diariasn +
                                          (oCodigo.Diarias * 2);
                                        DiaCodigo.Diariasn = DiaCodigo.Diariasn +
                                          (oCodigo.Diarias * 2);

                                    }
                                }
                                else
                                {
                                    CodGleba.Diarias = CodGleba.Diarias + oCodigo.Diarias;
                                    DiaCodigo.Diarias = DiaCodigo.Diarias + oCodigo.Diarias;
                                    if (orow["NOTURNO"].ToString() == "X")
                                    {
                                        CodGleba.Diariasn = CodGleba.Diariasn +
                                          oCodigo.Diarias;
                                        DiaCodigo.Diariasn = DiaCodigo.Diariasn +
                                          oCodigo.Diarias;
                                    }
                                }
                            }
                            else
                            {


                                if ((oponto.indsabado == j) &&
                                  (Vet_sabado.IndexOf(oCodigo.Indcod) != -1))
                                {
                                    CodGleba.Diarias = CodGleba.Diarias +
                                      (oCodigo.Diarias * 2);
                                    DiaCodigo.Diarias = DiaCodigo.Diarias +
                                      (oCodigo.Diarias * 2);
                                    if (orow["NOTURNO"].ToString() == "X")
                                    {
                                        CodGleba.Diariasn = CodGleba.Diariasn +
                                          (oCodigo.Diarias * 2);
                                        DiaCodigo.Diariasn = DiaCodigo.Diariasn +
                                          (oCodigo.Diarias * 2);

                                    }
                                }
                                else
                                {
                                    CodGleba.Diarias = CodGleba.Diarias + oCodigo.Diarias;
                                    DiaCodigo.Diarias = DiaCodigo.Diarias + oCodigo.Diarias;
                                    if (orow["NOTURNO"].ToString() == "X")
                                    {
                                        CodGleba.Diariasn = CodGleba.Diariasn + oCodigo.Diarias;
                                        DiaCodigo.Diariasn = DiaCodigo.Diariasn +
                                          oCodigo.Diarias;
                                    }
                                }
                            }
                        }
                        if (oCodigo.Horasfe > 0)
                        {
                            CodGleba.Horasfe = CodGleba.Horasfe + oCodigo.Horasfe;
                            DiaCodigo.Horas_extra = DiaCodigo.Horas_extra +
                              oCodigo.Horasfe;
                            if (orow["NOTURNO"].ToString().Trim() == "X")
                            {
                                CodGleba.Horasfen = CodGleba.Horasfen + oCodigo.Horasfe;
                                DiaCodigo.Horas_extran = DiaCodigo.Horas_extran +
                                  oCodigo.Horasfe;

                            }
                        }

                        if (oCodigo.Horas50 > 0)
                        {
                            CodGleba.Horas50 = CodGleba.Horas50 + oCodigo.Horas50;
                            if (orow["NOTURNO"].ToString().Trim() == "X")
                            {
                                CodGleba.Horas50n = CodGleba.Horas50n + oCodigo.Horas50;
                            }
                            // DiaCodigo.Horas_Extra  = DiaCodigo.Horas_Extra + oCodigo.Horas50;
                        }
                        if (fim < Convert.ToDateTime("01/01/2012"))
                        {

                            if (oCodigo.Horas100 > 0)
                            {
                                CodGleba.Horas100 = CodGleba.Horas100 + oCodigo.Horas100;

                                // DiaCodigo.Horas_extra  = DiaCodigo.Horas_Extra + oCodigo.Horas100;
                            }
                        }
                        // HORAS EFETIVAMENTE TRABALHADAS

                        if (oCodigo.Horas_efetivas > 0)
                        {
                            if ((oponto.indsabado == j) && (oCodigo.Indcod.ToString() == "X"))

                            {
                                CodGleba.Horas_efetivas = CodGleba.Horas_efetivas +
                                  (oCodigo.Horas_efetivas / 2);
                                if (oCltGratif != null)
                                {
                                    CodGleba.Diarias_adc = CodGleba.Diarias_adc +
                                      ((oCodigo.Horas_efetivas / 2) *
                                      (oCltGratif.Perc_diaria / 100));
                                    DiaCodigo.Diarias_adc = DiaCodigo.Diarias_adc +
                                      ((oCodigo.Horas_efetivas / 2) *
                                      (oCltGratif.Perc_diaria / 100));
                                }
                               
                            }
                            else
                            {
                                if (oCltGratif != null)
                                {
                                    CodGleba.Diarias_adc = CodGleba.Diarias_adc +
                                      (oCodigo.Horas_efetivas * (oCltGratif.Perc_diaria / 100));
                                    DiaCodigo.Diarias_adc = DiaCodigo.Diarias_adc +
                                      (oCodigo.Horas_efetivas * (oCltGratif.Perc_diaria / 100));
                                }     
                                CodGleba.Horas_efetivas = CodGleba.Horas_efetivas +
                                  oCodigo.Horas_efetivas;
                            }
                        }

                        oVet3.Dados[j - 1] = DiaCodigo;
                    }
                    //Não é necessário
                    //   oGleba.Semana[i]  = CodGleba;
                    // oTrab.Vet2.Objects[ind_gleba]  = TObjGleba(oGleba);
                }
            }

            foreach (var oTrab1 in ListaTrab)
            {
                ObjTrab oTrab = oTrab1.Value;
                for (int n = 0; n < Pontos.Count(); n++)
                {
                    ObjPonto oponto = Pontos[n];
                    ObjVet3 oVet3 = oTrab.Vet3[n];
                    oVet3.Ponto = "";
                    for (int j = oponto.diainicial; j <= oponto.diafinal; j++)
                    {
                        if (oTrab.Ret_demi || oTrab.Ret_admi)
                        {
                            if ((oTrab.Ret_demi) && (oponto.semana.AddDays(j - 1) > oTrab.Datademi))
                                continue;
                            if ((oTrab.Ret_admi) && (oponto.semana.AddDays(j - 1) < oTrab.Dataadmi))

                            {
                                oVet3.Ponto = oVet3.Ponto + "  ";
                                continue;
                            }
                        }
                        DiaCodigo DiaCodigo = oVet3.Dados[j - 1];
                        //with DiaCodigo do
                        //{
                        if (DiaCodigo.Vetcod.Count == 1)
                            oVet3.Ponto = oVet3.Ponto + DiaCodigo.Vetcod[DiaCodigo.Vetcod.Count - 1].PadRight(2);
                        else if (DiaCodigo.Diarias != 0)
                        {
                            if ((DiaCodigo.Diarias >= 7.9M) && (DiaCodigo.Diarias <= 8.1M))
                            {
                                Boolean tret = false;
                                Boolean tret2 = false;

                                // for z = Low(VetCod) to High(VetCod) do
                                for (int z = 0; z < DiaCodigo.Vetcod.Count; z++)
                                    if (DiaCodigo.Vetcod[z].Substring(1, 1).ToUpper() == "Y")
                                    {
                                        tret2 = true;
                                        break;
                                    }
                                if (tret2)
                                {
                                    oVet3.Ponto = oVet3.Ponto + "Y6";
                                }
                                else
                                {
                                    for (int z = 0; z < DiaCodigo.Vetcod.Count; z++)
                                        if (DiaCodigo.Vetcod[z].PadRight(2) == "R ")
                                        {
                                            tret = true;
                                            break;
                                        }
                                    if (!tret)
                                        oVet3.Ponto = oVet3.Ponto + "X ";
                                    else
                                        oVet3.Ponto = oVet3.Ponto + "R ";
                                }
                            }
                            else
                            {
                                Boolean tret = false;
                                foreach (var tabcod1 in tabcodigo)
                                {
                                    Codigo tabcod = tabcod1.Value;
                                    if (Math.Round(tabcod.Diarias, 3)
                                          == Math.Round(DiaCodigo.Diarias, 3))
                                    {
                                        oVet3.Ponto = oVet3.Ponto + tabcod.Indcod;
                                        tret = true;
                                        break;
                                    }
                                }
                                if (tret == false)
                                {
                                    if (DiaCodigo.Diarias > 8)
                                        oVet3.Ponto = oVet3.Ponto + "X+";
                                    else
                                    {
                                        // ShowMessage("Nao Identificado Simbolo para Horas PAgas:");
                                        oVet3.Ponto = oVet3.Ponto + "? ";
                                    }
                                }
                            }


                        }
                        else
                        {
                            for (int z = 0; z < DiaCodigo.Vetcod.Count; z++)

                                if (DiaCodigo.Vetcod[z] != "R ")
                                {
                                    oVet3.Ponto = oVet3.Ponto + DiaCodigo.Vetcod[z];
                                    break;
                                }
                        }
                    }
                }
            }





            /*
             * for i := 0 to (ListaTRab.Count - 1) do
  begin
    IndTrab := i;
    oTrab := TObjTrab(ListaTRab.Objects[IndTrab]);
    for n := 0 to Campo_Mov.Count - 1 do
    begin
      oPonto := TObjPonto(Campo_Mov[n]);
      oVet3 := TObjVet3(oTrab.Vet3[n]);
      oVet3.ponto := '';

      for j := oPonto.DiaInicial to oPonto.DiaFinal do
      begin
        if (oTrab.ret_demi or oTrab.ret_admi) 
        {
          if oTrab.ret_demi and ((oPonto.semana + (j - 1)) > oTrab.datademi)
          
            continue;
          if oTrab.ret_admi and ((oPonto.semana + (j - 1)) < oTrab.dataadmi)
          
          {
            oVet3.ponto =oVet3.ponto + "  ";
            continue;
          }
        }
        DiaCodigo =oVet3.Dados[j - 1];
        with DiaCodigo do
        {
          if High(VetCod) == 0 
            oVet3.ponto =oVet3.ponto + completeDireita(VetCod[0], 2)
          else if Diarias != 0 
          {
            if (Diarias >= 7.9) and (Diarias <=8.1)    
            {
              tret =false;
              tret2 =false;

              for z =Low(VetCod) to High(VetCod) do
                if (copy(VetCod[z], 1, 1) == "Y") 
                {
                  tret2 =true;
                  break;
                }
              if tret2 
              {
                oVet3.ponto =oVet3.ponto + "Y6"
              end
              else
              {
                for z =Low(VetCod) to High(VetCod) do
                  if completeDireita(VetCod[z], 2) == "R " 
                  {
                    tret =true;
                    break;
                  }
                if not tret 
                  oVet3.ponto =oVet3.ponto + "X "
                else
                  oVet3.ponto =oVet3.ponto + "R ";
              }
            end
            else
            {
              tret =false;
              for w =0 to TABCODIGo.Count - 1 do
              {
                if (ptRound(TCLTCodigo(TABCODIGo[w]).Diarias, 3)
                  == ptRound(Diarias, 3)) 
                {
                  oVet3.ponto =oVet3.ponto + TCLTCodigo(TABCODIGo[w]).INDCod;
                  tret =true;
                  break;
                end
              }
              if (tret == false) 
              {
                if (Diarias > 8) 
                  oVet3.ponto =oVet3.ponto + "X+"
                else
                {
                  // ShowMessage("Nao Identificado Simbolo para Horas PAgas:");
                  oVet3.ponto =oVet3.ponto + "? ";
                }
              }
            }
          end
          else
          {
            for z =Low(VetCod) to High(VetCod) do
              if VetCod[z] != "R " 
              {
                oVet3.ponto =oVet3.ponto + VetCod[z];
                break;
              }
          }
        }
      end;
    end;
  end;

             */




            return result;


        }
    }
}



