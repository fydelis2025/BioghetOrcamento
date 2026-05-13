using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;

/// <summary>
/// Descrição resumida de CLSWEB_Parameter
/// </summary>
public class CLSWEB_Parameter
{
    public CLSWEB_Parameter()
    {
        //
        // TODO: Adicionar lógica do construtor aqui
        //

        
    }

    //MercadoPago
    public static String Key = "";
    public static String Token = "";


    public static int CodigoFilial;
    public static int TipoPeca;
    public static int CodigoDefeito;
    public static String RazaoSocial;
    public static Boolean Retorno;
    public static int CodigoMarca;
    public static Boolean RptOrcamento = false;
    public static String Campo = String.Empty;
    public static String NamePrinter = "POS-58-Series";
    public static String Session = String.Empty;
    public static Int32 Codigo;
    public static Int32 PadraoCupom;
    public static Decimal Valor, Margem, ValorMo, MargemMo, ValorMargem, VMO, VToal, PrecoNovo, PrecoUsado, MPNovo, MPUsado;
    public static String ChaveNFCe;
    public static String ProtocoloAutorizacao;
    public static Int32 Item;
    public static Boolean AtualizarModelo;
    public static Boolean AtualizarAparelho;
    public static Boolean AtualizarUsuario;
    public static Boolean AtualizarMargem;
    public static Boolean AtualizaDefeito;
    public static Boolean AtualizarMarca;
    public static Boolean AtualizarTipoServico;
    public static Boolean AtualizarTarifasOrcamento;
    public static String __TipoPeca__;
    public static String __Tipo__;
    public static String Defeito;
    public static Boolean ImprimirRecibo;
    public static Boolean OrcamentoGerado;
    public static Boolean ModeloCadastrado;
    public static Boolean Laudotecnico;
    public static Boolean Margens;
    public static Boolean RelatorioOrcamento;
    public static String URLImage;
    public static String Descricao;

    public static Decimal ValorRecibo;
    public static String ValorExtenso;
    public static String CPFRecibo;
    public static String NomeRecibo;
    public static String TipoRecibo;
    public static String MarcaRecibo;
    public static String ModeloRecibo;
    public static String DefeitoRecibo;
    public static Int32 GarantiaRecibo;
    
    public static List<String> Impressoras()
    {
        List<String> impr = new List<String>();
        foreach(String imp in PrinterSettings.InstalledPrinters)
        {
            impr.Add(imp);
        }

        return impr;
    }

    public enum ambiente
    {
        PRODUCAO = 1,
        HOMOLOGACAO = 2
    }

    public enum FormaEmissao
    {
        //Forma Emissao = 1-Normal, 2-Contigencia FS, 3-SCAN, 4-DPEC, 5-FS-DA
        NORMAL = 1,
        CONTIGENCIA = 2,
        SCAN = 3,
        DPEC = 4,
        FSDA = 5

    }

    public enum Login { Usuario = 1, Administrador = 2 };
    public enum Status { APROVADO = 1, IMPRESSO = 2, NAOAPROVADO = 3, AGUARDANDO = 4, DIGITADO = 5 };
    public enum Calculo { PY = 1, ML = 2, DV = 3, GE = 4, DF = 5 };
    public enum StatusInternet { ONLINE = 1, OFFILINE = 2 };
    public enum Filial { BIOGHET_PITUBA = 2, BIOGHET_BRIO = 3, TELECENTRO = 1 };
    public enum _logs { USUARIO_LOGADO = 1, ERROLOGON = 2, ORCAMENTO_CRIADO = 3, ORCAMENTO_EXCLUIDO = 4, ORCAMENTO_IMPRESSO = 5 };
    public enum FormaPagamento { DINHEIRO = 1, CREDITO = 2, DEBITO = 3 };
    public enum TipoDefeito { TELA_FRONTAL = 1, PLACA_PRINCIPAL = 2, BATERIA = 3, CONECTOR = 4, MICROFONE = 5, AUTOFALANTE = 6, CAMERA = 7 };
    public static string EscreverExtenso(decimal valor)
    {
        if (valor <= 0 | valor >= 1000000000000000)
            return "Valor não suportado pelo sistema.";
        else
        {
            string strValor = valor.ToString("000000000000000.00");
            string valor_por_extenso = string.Empty;
            for (int i = 0; i <= 15; i += 3)
            {
                valor_por_extenso += Escrever_Valor_Extenso(Convert.ToDecimal(strValor.Substring(i, 3)));
                if (i == 0 & valor_por_extenso != string.Empty)
                {
                    if (Convert.ToInt32(strValor.Substring(0, 3)) == 1)
                        valor_por_extenso += " TRILHÃO" + ((Convert.ToDecimal(strValor.Substring(3, 12)) > 0) ? " E " : string.Empty);
                    else if (Convert.ToInt32(strValor.Substring(0, 3)) > 1)
                        valor_por_extenso += " TRILHÕES" + ((Convert.ToDecimal(strValor.Substring(3, 12)) > 0) ? " E " : string.Empty);
                }
                else if (i == 3 & valor_por_extenso != string.Empty)
                {
                    if (Convert.ToInt32(strValor.Substring(3, 3)) == 1)
                        valor_por_extenso += " BILHÃO" + ((Convert.ToDecimal(strValor.Substring(6, 9)) > 0) ? " E " : string.Empty);
                    else if (Convert.ToInt32(strValor.Substring(3, 3)) > 1)
                        valor_por_extenso += " BILHÕES" + ((Convert.ToDecimal(strValor.Substring(6, 9)) > 0) ? " E " : string.Empty);
                }
                else if (i == 6 & valor_por_extenso != string.Empty)
                {
                    if (Convert.ToInt32(strValor.Substring(6, 3)) == 1)
                        valor_por_extenso += " MILHÃO" + ((Convert.ToDecimal(strValor.Substring(9, 6)) > 0) ? " E " : string.Empty);
                    else if (Convert.ToInt32(strValor.Substring(6, 3)) > 1)
                        valor_por_extenso += " MILHÕES" + ((Convert.ToDecimal(strValor.Substring(9, 6)) > 0) ? " E " : string.Empty);
                }
                else if (i == 9 & valor_por_extenso != string.Empty)
                    if (Convert.ToInt32(strValor.Substring(9, 3)) > 0)
                        valor_por_extenso += " MIL" + ((Convert.ToDecimal(strValor.Substring(12, 3)) > 0) ? " E " : string.Empty);
                if (i == 12)
                {
                    if (valor_por_extenso.Length > 8)
                        if (valor_por_extenso.Substring(valor_por_extenso.Length - 6, 6) == "BILHÃO" | valor_por_extenso.Substring(valor_por_extenso.Length - 6, 6) == "MILHÃO")
                            valor_por_extenso += " DE";
                        else
                            if (valor_por_extenso.Substring(valor_por_extenso.Length - 7, 7) == "BILHÕES" | valor_por_extenso.Substring(valor_por_extenso.Length - 7, 7) == "MILHÕES"
| valor_por_extenso.Substring(valor_por_extenso.Length - 8, 7) == "TRILHÕES")
                            valor_por_extenso += " DE";
                        else
                                if (valor_por_extenso.Substring(valor_por_extenso.Length - 8, 8) == "TRILHÕES")
                            valor_por_extenso += " DE";
                    if (Convert.ToInt64(strValor.Substring(0, 15)) == 1)
                        valor_por_extenso += " REAL";
                    else if (Convert.ToInt64(strValor.Substring(0, 15)) > 1)
                        valor_por_extenso += " REAIS";
                    if (Convert.ToInt32(strValor.Substring(16, 2)) > 0 && valor_por_extenso != string.Empty)
                        valor_por_extenso += " E ";
                }
                if (i == 15)
                    if (Convert.ToInt32(strValor.Substring(16, 2)) == 1)
                        valor_por_extenso += " CENTAVO";
                    else if (Convert.ToInt32(strValor.Substring(16, 2)) > 1)
                        valor_por_extenso += " CENTAVOS";
            }
            return valor_por_extenso;
        }
    }
    public static string Escrever_Valor_Extenso(decimal valor)
    {
        if (valor <= 0)
            return string.Empty;
        else
        {
            string montagem = string.Empty;
            if (valor > 0 & valor < 1)
            {
                valor *= 100;
            }
            string strValor = valor.ToString("000");
            int a = Convert.ToInt32(strValor.Substring(0, 1));
            int b = Convert.ToInt32(strValor.Substring(1, 1));
            int c = Convert.ToInt32(strValor.Substring(2, 1));
            if (a == 1) montagem += (b + c == 0) ? "CEM" : "CENTO";
            else if (a == 2) montagem += "DUZENTOS";
            else if (a == 3) montagem += "TREZENTOS";
            else if (a == 4) montagem += "QUATROCENTOS";
            else if (a == 5) montagem += "QUINHENTOS";
            else if (a == 6) montagem += "SEISCENTOS";
            else if (a == 7) montagem += "SETECENTOS";
            else if (a == 8) montagem += "OITOCENTOS";
            else if (a == 9) montagem += "NOVECENTOS";
            if (b == 1)
            {
                if (c == 0) montagem += ((a > 0) ? " E " : string.Empty) + "DEZ";
                else if (c == 1) montagem += ((a > 0) ? " E " : string.Empty) + "ONZE";
                else if (c == 2) montagem += ((a > 0) ? " E " : string.Empty) + "DOZE";
                else if (c == 3) montagem += ((a > 0) ? " E " : string.Empty) + "TREZE";
                else if (c == 4) montagem += ((a > 0) ? " E " : string.Empty) + "QUATORZE";
                else if (c == 5) montagem += ((a > 0) ? " E " : string.Empty) + "QUINZE";
                else if (c == 6) montagem += ((a > 0) ? " E " : string.Empty) + "DEZESSEIS";
                else if (c == 7) montagem += ((a > 0) ? " E " : string.Empty) + "DEZESSETE";
                else if (c == 8) montagem += ((a > 0) ? " E " : string.Empty) + "DEZOITO";
                else if (c == 9) montagem += ((a > 0) ? " E " : string.Empty) + "DEZENOVE";
            }
            else if (b == 2) montagem += ((a > 0) ? " E " : string.Empty) + "VINTE";
            else if (b == 3) montagem += ((a > 0) ? " E " : string.Empty) + "TRINTA";
            else if (b == 4) montagem += ((a > 0) ? " E " : string.Empty) + "QUARENTA";
            else if (b == 5) montagem += ((a > 0) ? " E " : string.Empty) + "CINQUENTA";
            else if (b == 6) montagem += ((a > 0) ? " E " : string.Empty) + "SESSENTA";
            else if (b == 7) montagem += ((a > 0) ? " E " : string.Empty) + "SETENTA";
            else if (b == 8) montagem += ((a > 0) ? " E " : string.Empty) + "OITENTA";
            else if (b == 9) montagem += ((a > 0) ? " E " : string.Empty) + "NOVENTA";
            if (strValor.Substring(1, 1) != "1" & c != 0 & montagem != string.Empty) montagem += " E ";
            if (strValor.Substring(1, 1) != "1")
                if (c == 1) montagem += "UM";
                else if (c == 2) montagem += "DOIS";
                else if (c == 3) montagem += "TRÊS";
                else if (c == 4) montagem += "QUATRO";
                else if (c == 5) montagem += "CINCO";
                else if (c == 6) montagem += "SEIS";
                else if (c == 7) montagem += "SETE";
                else if (c == 8) montagem += "OITO";
                else if (c == 9) montagem += "NOVE";
            return montagem;
        }
    }
}