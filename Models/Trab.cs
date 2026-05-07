using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMLSA10.Models
{
   public class Trab
  {
    public int Id { get; set; }
    public string Codigo { get; set; } // codcad nchar(4)
    public string Nome { get; set; }    // NOMECAD, nvarchar(40)
    public string Centro { get; set; } // GLECAD, nchar(4) 
    public string Setor { get; set; }
    public string Genero { get; set; }  // SEXO, nchar(1)
    public DateTime Nasc { get; set; }
    public DateTime Admi { get; set; }
    public DateTime Demi { get; set; }
    public string Cpf { get; set; } //  <CPF, nchar(11),>

  }

  public class Trab_Completo
    {
    public int Id { get; set; }
    public string Codigo { get; set; } // codcad nchar(4)
    public string Nome { get; set; }    // NOMECAD, nvarchar(40)
    public string Centro { get; set; } // GLECAD, nchar(4) 
    public string Setor { get; set; }
    public string Genero { get; set; }  // SEXO, nchar(1)
    public DateTime Nasc { get; set; }
    public string Cod_Admi { get; set; }   //<COD_ADMI, nchar(2),>
    public string  CartTrab { get; set; } // <CARTTRAB, nchar(11),>
    public string Serie { get; set; }  // <SERIE, nchar
    public string CartIdent { get; set; } // <CARTIDENT, nchar(15),>
    public DateTime Admi { get; set; }
    public DateTime Demi { get; set; }
    public DateTime Prazo { get; set; }
    public double SalBase { get; set; } //<SALBASE, numeric(19,4),>
    public DateTime Opcao { get; set; }
    public string Avulso { get; set; } // <AVULSO, nchar(1),>
    public int Depend { get; set; } //   <DEPEND, numeric(19,4),>
    public string InscPis { get; set; } // <INSCPIS, nchar(11),>
    public string Cta_Fgts { get; set; } //<CTA_FGTS, nchar(11),>
    public DateTime Ult_Atual { get; set; } // <ULT_ATUAL, date,>
    public int Cbo { get; set; } // <CBO, numeric(19,4),>
    public string Categoria { get; set; } // <CATEGORIA, nvarchar(30),>
    public double VlrFgts { get; set; } // <VLRFGTS, numeric(19,4),>
    public DateTime DtaFgts { get; set; } // <DTAFGTS, date,>
    public string Mensalista { get; set; } // [] = <MENSALISTA, nchar(1),>
    public string Tipodemi { get; set; } // [] = <TIPODEMI, nchar(2),>
    public string Aviso { get; set; } //  = <AVISO, nchar(1),>
    public double SalResc { get; set; } //,[] = <SALRESC, numeric(19,4),>
    public string Banco { get; set; } // <BANCO1, nchar(3),>
    public string Conta1 { get; set; } // = <CONTA1, nchar(10),>
    public string Agencia1 { get; set; } //  = <AGENCIA1, nchar(8),>
    public string BcoAgCc { get; set; } //  <BCOAGCC, nvarchar(21),>
    public string Banco_Ok { get; set; } //  <BANCO_OK, nchar(2),>
    public string Cpf { get; set; } //  <CPF, nchar(11),>
    public Int64 Numero { get; set; } // <NUMERO, numeric(19,4),>

    public string Mae { get; set; } //,[MAE] = <MAE, nvarchar(40),>
    public string Pai { get; set; } //  ,[PAI] = <PAI, nvarchar(40),>
    public string Conjuge { get; set; } //  ,[CONJUGE] = <CONJUGE, nvarchar(40),>

    public DateTime EmiCId { get; set; } // ,[EMICID] = <EMICID, date,>
    public DateTime EmiCTrab { get; set; } //  ,[EMICTRAB] = <EMICTRAB, date,>
    public DateTime EmiPis { get; set; } //  ,[EMIPIS] = <EMIPIS, date,>

    public string EstCivil { get; set; } //,[] = <ESTCIVIL, nchar(1),>
    public string Cor { get; set; } //  ,[] = <COR, nchar(1),>
    public string NCidade { get; set; } //  ,[NCIDADE] = <NCIDADE, nvarchar(25),>
    public string NUF { get; set; } //   ,[NUF] = <NUF, nchar(2),>
    public string TitEleitor { get; set; } //  ,[TITELEITOR] = <TITELEITOR, nchar(12),>
    public string Reserv { get; set; } //  ,[] = <RESERV, nchar(8),>
    public string Reserv_Cat { get; set; } //  ,[] = <RESERV_CAT, nchar(2),>
    public string TpSangue { get; set; } //  ,[] = <TPSANGUE, nchar(10),>
    public string End_Rua { get; set; } //  ,[] = <END_RUA, nvarchar(50),>
    public string End_Cid { get; set; } //  ,[END_CID] = <END_CID, nvarchar(25),>
    public string End_Uf { get; set; } //  ,[END_UF] = <END_UF, nchar(2),>
    public string End_Cep { get; set; } //  ,[END_CEP] = <END_CEP, nchar(10),>
    public string Defic { get; set; } //  ,[DEFIC] = <DEFIC, nchar(1),>
    public string TpDefic { get; set; } //  ,[TPDEFIC] = <TPDEFIC, nchar(1),>
    public string Aprendiz { get; set; } //  ,[APRENDIZ] = <APRENDIZ, nchar(1),>
    public string TpMov { get; set; } //  ,[] = <TPMOV, nchar(2),>

    public double  IrDepend { get; set; } //,[] = <IRDEPEND, numeric(19,4),>
    public DateTime DtaAviso { get; set; } //   ,[] = <DTAAVISO, date,>
    public string GrauInst { get; set; } //  ,[] = <GRAUINST, nchar(2),>
  }
}

public class Padrao_Google
{
  public string kind { get; set; }
  public int totalitems { get; set; }
  public IEnumerable<Trab_Api> items { get; set; }
}


public class Trab_Api // modelo google
{
  public string Id { get; set; }
  public DadosGerais dadosgerais { get; set; }
}

public class DadosGerais
{
  // public Endereco endereco { get; set; }
  public DadosPessoais dadosPessoais { get; set; }
  public Locado lotado { get; set; }
  public Admissao admissao { get; set; }
  // public Demissao demissao { get; set; }
  public IList<Filho> filhos { get; set; } 

}
  // sub-classes
  public class Endereco
{
  public string End_Rua { get; set; } //  ,[] = <END_RUA, nvarchar(50),>
  public string End_Cid { get; set; } //  ,[END_CID] = <END_CID, nvarchar(25),>
  public string End_Uf { get; set; } //  ,[END_UF] = <END_UF, nchar(2),>
  public string End_Cep { get; set; } //  ,[END_CEP] = <END_CEP, nchar(10),>
  public string NCidade { get; set; } //  ,[NCIDADE] = <NCIDADE, nvarchar(25),>
  public string NUF { get; set; } //   ,[NUF] = <NUF, nchar(2),>

}
public class DadosPessoais
{
  public string Codigo { get; set; } // codcad nchar(4)
  public string Nome { get; set; }    // NOMECAD, nvarchar(40)
  public string Genero { get; set; }  // SEXO, nchar(1)
  public DateTime Nasc { get; set; }
 // por enquanto nao !!!
 /* public string Mae { get; set; } //,[MAE] = <MAE, nvarchar(40),>
  public string Pai { get; set; } //  ,[PAI] = <PAI, nvarchar(40),>
  public string Conjuge { get; set; } //  ,[CONJUGE] = <CONJUGE, nvarchar(40),>


  public string EstCivil { get; set; } //,[] = <ESTCIVIL, nchar(1),>
  public string Cor { get; set; } //  ,[] = <COR, nchar(1),>
  public string TpSangue { get; set; } //  ,[] = <TPSANGUE, nchar(10),>
  public string Defic { get; set; } //  ,[DEFIC] = <DEFIC, nchar(1),>
  public string TpDefic { get; set; } //  ,[TPDEFIC] = <TPDEFIC, nchar(1),>
  public string GrauInst { get; set; } //  ,[] = <GRAUINST, nchar(2),>*/
}

public class Locado
{
  public string Centro { get; set; } // GLECAD, nchar(4) 
  public string Setor { get; set; }
  // extra tabela
  public string NomeSetor { get; set; }

}

public class Admissao
{
  public string Cod_Admi { get; set; }   //<COD_ADMI, nchar(2),>
  public DateTime Admi { get; set; }

  public string Mensalista { get; set; } // [] = <MENSALISTA, nchar(1),>
}
public class Demissao
{
  public string Tipodemi { get; set; } // [] = <TIPODEMI, nchar(2),>
  public DateTime Demi { get; set; }
  public DateTime Prazo { get; set; }
  public DateTime DtaAviso { get; set; } //   ,[] = <DTAAVISO, date,>
  public string Aviso { get; set; } //  = <AVISO, nchar(1),>
  public double SalResc { get; set; } //,[] = <SALRESC, numeric(19,4),>
}
public class Empresa
{
  public DateTime Opcao { get; set; }
  public double SalBase { get; set; } //<SALBASE, numeric(19,4),>

  public string Avulso { get; set; } // <AVULSO, nchar(1),>
  public int Depend { get; set; } //   <DEPEND, numeric(19,4),>
  public DateTime Ult_Atual { get; set; } // <ULT_ATUAL, date,>

  public int Cbo { get; set; } // <CBO, numeric(19,4),>
  public string Categoria { get; set; } // <CATEGORIA, nvarchar(30),>

  public double VlrFgts { get; set; } // <VLRFGTS, numeric(19,4),>
  public DateTime DtaFgts { get; set; } // <DTAFGTS, date,>

  public Int64 Numero { get; set; } // <NUMERO, numeric(19,4),>
  public string Aprendiz { get; set; } //  ,[APRENDIZ] = <APRENDIZ, nchar(1),>
  public string TpMov { get; set; } //  ,[] = <TPMOV, nchar(2),>

  public double IrDepend { get; set; } //,[] = <IRDEPEND, numeric(19,4),>

}
public class Documentos
{
  public string Cpf { get; set; } //  <CPF, nchar(11),>
  public string CartTrab { get; set; } // <CARTTRAB, nchar(11),>
  public string Serie { get; set; }  // <SERIE, nchar
  public string CartIdent { get; set; } // <CARTIDENT, nchar(15),>
  public string InscPis { get; set; } // <INSCPIS, nchar(11),>
  public string Cta_Fgts { get; set; } //<CTA_FGTS, nchar(11),>
  public string TitEleitor { get; set; } //  ,[TITELEITOR] = <TITELEITOR, nchar(12),>
  public string Reserv { get; set; } //  ,[] = <RESERV, nchar(8),>
  public string Reserv_Cat { get; set; } //  ,[] = <RESERV_CAT, nchar(2),>

  public DateTime EmiCId { get; set; } // ,[EMICID] = <EMICID, date,>
  public DateTime EmiCTrab { get; set; } //  ,[EMICTRAB] = <EMICTRAB, date,>
  public DateTime EmiPis { get; set; } //  ,[EMIPIS] = <EMIPIS, date,>

}

public class Bancos
{
  public string Banco { get; set; } // <BANCO1, nchar(3),>
  public string Conta1 { get; set; } // = <CONTA1, nchar(10),>
  public string Agencia1 { get; set; } //  = <AGENCIA1, nchar(8),>
  public string BcoAgCc { get; set; } //  <BCOAGCC, nvarchar(21),>
  public string Banco_Ok { get; set; } //  <BANCO_OK, nchar(2),>

}

public class Filho
{
  public int Id { get; set; } 
  // por enquanto NÃO
  // public string Codcad { get; set; } // = <nchar(4),>
  public string Nome { get; set; } //  = <nvarchar(40),>
  public DateTime Nasc { get; set; }
  public DateTime Data_Cad { get; set; }

}


