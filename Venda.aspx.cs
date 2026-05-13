using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class _Venda_ : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            CLSWEB_Parameter.CodigoFilial = _ConsultaSQL_DB.Consultar_CodigoFilial(CLSWEB_Parameter.RazaoSocial);

            if (Page.IsPostBack.Equals(false))
            {
                PadraoDefault();

            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private void PadraoDefault()
    {
        try
        {
            TxValorPagar.Text = "0,00";
            TxSubTotal.Text = "0,00";
            TxTotal.Text = "0,00";
            TxTotalGeral.Text = "0,00";
            TxDesconto.Text = "0,00";
            TxPreco.Text = "0,00";
            TxQuant.Text = "0";
            TxQuantidade.Text = "0";
            CLSWEB_Parameter.Item = 0;
            CbVendedor.Items.Clear();
            List<Funcionario> func = _ConsultaSQL_DB.Listar_Funcionario();

            for (int i = 0; i < func.Count; i++)
            {
                CbVendedor.Items.Add(func[i].Nome);
            }

            CbFormaPagamento.Items.Clear();
            List<Bioghet_DescricaoPagamento> Listar_Tarifas = _ConsultaSQL_DB.Listar_DescricaoPagamento();
            for (int i = 0; i < Listar_Tarifas.Count; i++)
            {
                CbFormaPagamento.Items.Add(Listar_Tarifas[i].Descricao);
            }

            Random numerocupom = new Random();
            CLSWEB_Parameter.PadraoCupom = numerocupom.Next(99999);

            
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private void NovaVenda()
    {

    }

    [ScriptMethod]
    [WebMethod]
    public static List<String> GetCompletionList(String prefixText, int count)
    {

        return _ConsultaSQL_DB.Listar_ProdutoLojaString(prefixText, CLSWEB_Parameter.CodigoFilial);
    }

    private bioghet_produto produto;

    private Boolean _ExecutaConsulta;
    protected void BtConsultar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            _ExecutaConsulta = true;

            if (!String.IsNullOrWhiteSpace(TxCodigo.Text))
            {

                if (_ExecutaConsulta.Equals(true))
                {
                    _ExecutaConsulta = false;

                    produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigo(TxCodigo.Text);

                    if (produto != null)
                    {
                        TxCodigo.Text = produto.CodigoInterno;
                        TxNumero.Text = produto.CodigoBarra;
                        TxSerie.Text = produto.Serial;
                        TxDescricao.Text = produto.Descricao;
                        TxQuant.Text = produto.Quantidade.ToString();
                        TxPreco.Text = produto.PrecoVarejo.ToString("#####0.00");
                        CLSWEB_Parameter.TipoPeca = produto.TipoPeca;

                        if (produto.Quantidade == 0)
                        {
                            throw new HttpException("PRODUTO COM ESTOQUE ZERADO, FAVOR VERIFIQUE");
                        }

                    }
                    else
                    {
                        throw new HttpException("PRODUTO NÃO ENCONTRADO");
                    }
                }
                
            }
            
            if (!String.IsNullOrWhiteSpace(TxNumero.Text))
            {
                if (_ExecutaConsulta.Equals(true))
                {
                    _ExecutaConsulta = false;

                    produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigoBarra(TxNumero.Text);

                    if (produto != null)
                    {
                        TxCodigo.Text = produto.CodigoInterno;
                        TxNumero.Text = produto.CodigoBarra.ToString();
                        TxSerie.Text = produto.Serial;
                        TxDescricao.Text = produto.Descricao;
                        TxQuant.Text = produto.Quantidade.ToString();
                        TxPreco.Text = produto.PrecoVarejo.ToString("#####0.00");
                        CLSWEB_Parameter.TipoPeca = produto.TipoPeca;

                        if (produto.Quantidade == 0)
                        {
                            throw new HttpException("PRODUTO COM ESTOQUE ZERADO, FAVOR VERIFIQUE");
                        }

                    }
                    else
                    {
                        produto = null;
                        throw new HttpException("PRODUTO NÃO ENCONTRADO");
                    }
                }
            }
            
            if (!String.IsNullOrWhiteSpace(TxSerie.Text))
            {

            }
            
            if (!String.IsNullOrWhiteSpace(TxDescricao.Text))
            {
                if (_ExecutaConsulta.Equals(true))
                {

                    _ExecutaConsulta = false;
                    CLSWEB_Parameter.CodigoFilial = _ConsultaSQL_DB.Consultar_CodigoFilial(CLSWEB_Parameter.RazaoSocial);
                    produto = _ConsultaSQL_DB.Consultar_ProdutoLojaDigito(TxDescricao.Text, CLSWEB_Parameter.CodigoFilial);

                    if (produto != null)
                    {
                        TxCodigo.Text = produto.CodigoInterno;
                        TxNumero.Text = produto.CodigoBarra.ToString();
                        TxSerie.Text = produto.Serial;
                        TxDescricao.Text = produto.Descricao;
                        TxQuant.Text = produto.Quantidade.ToString();
                        TxPreco.Text = produto.PrecoVarejo.ToString("#####0.00");
                        CLSWEB_Parameter.TipoPeca = produto.TipoPeca;

                        if (produto.Quantidade == 0)
                        {
                            throw new HttpException("PRODUTO COM ESTOQUE ZERADO, FAVOR VERIFIQUE");
                        }
                    }
                    else
                    {
                        throw new HttpException("PRODUTO NÃO ENCONTRADO");
                    }
                }
            }
         
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
        finally
        {
            
        }
    }

    protected void BtCalcular_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            TxTotal.Text = Decimal.Multiply(Decimal.Parse(TxPreco.Text), Decimal.Parse(TxQuantidade.Text)).ToString("#####0.00");
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    Bioghet_FormaPagamento _Pagamento = null;
    Bioghet_VendaNFCe _NFCe = null;
    Bioghet_Venda _venda = null;
    Int32 item = 0;
    protected void BtIncluir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigo(TxCodigo.Text);

            int QuantidadeEstoque = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(produto.TipoPeca, TxCodigo.Text, CLSWEB_Parameter.CodigoFilial);

            if (QuantidadeEstoque <= 0)
            {
                throw new HttpException("VENDA INVÁLIDA ESTOQUE ZERADO, FAVOR VERIFIQUE");
            }
            else if (int.Parse(TxQuantidade.Text) > QuantidadeEstoque)
            {
                throw new HttpException("VENDA INVÁLIDA QUANTIDADE EXCEDIDA, FAVOR VERIFIQUE");
            }
            else
            {
                CLSWEB_Parameter.Item = CLSWEB_Parameter.Item + 1;
               
                CbVendedor.Items.Clear();
                List<Funcionario> func = _ConsultaSQL_DB.Listar_Funcionario();

                for (int i = 0; i < func.Count; i++)
                {
                    CbVendedor.Items.Add(func[i].Nome);
                }

                CbFormaPagamento.Items.Clear();
                List<Bioghet_DescricaoPagamento> Listar_Tarifas = _ConsultaSQL_DB.Listar_DescricaoPagamento();
                for (int i = 0; i < Listar_Tarifas.Count; i++)
                {
                    CbFormaPagamento.Items.Add(Listar_Tarifas[i].Descricao);
                }

                
                _venda = new Bioghet_Venda();
                _venda.Item = CLSWEB_Parameter.Item;
                _venda.Produto = int.Parse(TxCodigo.Text);
                _venda.Qtde = int.Parse(TxQuantidade.Text);
                _venda.Total = Decimal.Parse(TxTotal.Text);
                _venda.Cupom = CLSWEB_Parameter.PadraoCupom;
                _venda.Filial = CLSWEB_Parameter.CodigoFilial;
                _venda.DataVenda = DateTime.Now;

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQLSQL.Criar_Venda(_venda);

                if (retorno.Equals(1))
                {
                    //DgVenda.DataSource = null;
                     SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
                    conn.Open();

                    SqlCommand comando = new SqlCommand("SELECT DISTINCT V.ITEM, P.CODIGOINTERNO AS CODIGO, P.DESCRICAO, V.QUANTIDADE, P.PRECOVAREJO, V.TOTAL FROM BIOGHET_PRODUTO P, BIOGHET_VENDA V WHERE V.PRODUTO = P.CODIGOINTERNO AND P.CODIGOINTERNO =" + TxCodigo.Text + " AND V.CUPOM = " + CLSWEB_Parameter.PadraoCupom + " AND P.FILIAL = " + CLSWEB_Parameter.CodigoFilial, conn);
                    SqlDataReader reader = comando.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    DgVenda.DataSource = dt;
                    DgVenda.DataBind();
                    conn.Close();

                }

                Decimal QtdeAtual = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(produto.TipoPeca, TxCodigo.Text, CLSWEB_Parameter.CodigoFilial);

                Decimal TotalEstoque = Decimal.Subtract(QtdeAtual, Decimal.Parse(TxQuantidade.Text));

                TxQuant.Text = TotalEstoque.ToString();

                int IDProduto = _ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, produto.TipoPeca, CLSWEB_Parameter.CodigoFilial);

                int retornoestoque = Bioghet_Orcamento.CLSWeb.CLSWEB_Update.Update_QuantidadeArmazenamento(Int32.Parse(TotalEstoque.ToString()), TxCodigo.Text, CLSWEB_Parameter.CodigoFilial, IDProduto);
                int retornoestoqueproduto = Bioghet_Orcamento.CLSWeb.CLSWEB_Update.Update_QuantidadeProduto(Int32.Parse(TotalEstoque.ToString()), TxCodigo.Text, CLSWEB_Parameter.CodigoFilial, IDProduto);

                TxDesconto.Text = "0,00";
                TxTotal.Text = "0,00";
                TxPreco.Text = "0,00";
                TxQuant.Text = "0";
                TxQuantidade.Text = "0";
                TxCodigo.Text = String.Empty;
                TxNumero.Text = String.Empty;
                TxSerie.Text = String.Empty;
                TxDescricao.Text = String.Empty;

            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtSalvar_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void BtImprimir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            String CPF = String.Empty;

            _Pagamento = new Bioghet_FormaPagamento();
            _Pagamento.Cupom = CLSWEB_Parameter.PadraoCupom;
            _Pagamento.TotalVenda = Decimal.Parse(TxTotalGeral.Text);
            _Pagamento.ValorPago = Decimal.Parse(TxValorPagar.Text);
            _Pagamento.Troco = Decimal.Subtract(Decimal.Parse(TxTotalGeral.Text), Decimal.Parse(TxValorPagar.Text));
            _Pagamento.FormaPgto = _ConsultaSQL_DB.Consultar_CodigoPagamento(CbFormaPagamento.Text);
            _Pagamento.Finalizado = true;

            int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Finalizar_Venda(_Pagamento);

            CLSWEB_Parameter.ChaveNFCe = Bioghet_GerarChaveNFCe.montaChaveAcessoNFe("29", DateTime.Now.Year, DateTime.Now.Month, "15215825000109", "1", CLSWEB_Parameter.PadraoCupom.ToString(), Convert.ToString((int)CLSWEB_Parameter.FormaEmissao.NORMAL));

            //Realsoft_POS58.Printer_Pos58e pos = new Realsoft_POS58.Printer_Pos58e();

            String Cupom, CorpoCupom, FinalizaVenda, Formapagamento = String.Empty;

            Bioghet_Empresa _empresa = _ConsultaSQL_DB.Consultar_DadosFilial(CLSWEB_Parameter.CodigoFilial);

            Cupom = "<p>" + "<h3>" + "UNIVERSO DO CELULAR".PadLeft(30,' ') + "</p>" + "</h3>";
            Cupom += "<p>" + "<h5>" + "  CNPJ: ".PadLeft(5, ' ') + _empresa.CNPJ.PadLeft(5, ' ') + "I.E:" + "025.475.151" + "</p>" + "</h5>";
            Cupom += "<p>" + "<h5>" + "TELEFONE: ".PadLeft(12) + _empresa.Telefone.PadLeft(5, ' ') + " / " + _empresa.Celular.PadLeft(5, ' ') + "</p>" + "</h5>";
            Cupom += "<p>" + "<h5>" + "LOJA: ".PadLeft(12) + _empresa.RazaoSocial.PadLeft(5, ' ') + "</p>" + "</h5>";
            Cupom += "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";
            Cupom += "<p>" + "<h5>" + "DANFE NFC-e - Documento Auxiliar da Venda " + "</p>" + "</h5>";
            Cupom += "<p>" + "<h5>" + "Fiscal de Consumidor Eletronica".PadLeft(25, ' ') + "</p>" + "</h5>";
            Cupom += "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";

            //pos.charFontBText(CLSWEB_Parameter.NamePrinter);
            //pos.printText(CLSWEB_Parameter.NamePrinter, Cupom);

            List<bioghet_produto> Produto = _ConsultaSQL_DB.Listar_IMPVenda(CLSWEB_Parameter.PadraoCupom);

            CorpoCupom = "";
            for (int i = 0; i < Produto.Count; i++)
            {
                CorpoCupom += "<p>" + "<h5>" + "Codigo:   " + Produto[i].CodigoInterno + " Cod.Barra " + Produto[i].CodigoBarra + "</p>" + "</h5>";
                CorpoCupom += "<p>" + "<h5>" + "N  Serie: " + Produto[i].Serial + " Lote      " + Produto[i].Lote + "</p>" + "</h5>";
                CorpoCupom += "<p>" + "<h5>" + "Qtde    " + "Descricao".PadLeft(5, ' ') + "</p>" + "</h5>";
                CorpoCupom += "<p>" + "<h5>" + Produto[i].Quantidade + " " + Produto[i].Descricao.PadLeft(10, ' ') + "</p>" + "</h5>";
                CorpoCupom += "<p>" + "<h5>" + "Preco   " + Produto[i].PrecoVarejo.ToString().PadLeft(5, ' ') + "     Total " + Produto[i].Total.ToString().PadLeft(5, ' ') + "</p>" + "</h5>";
                CorpoCupom += "<p>" + "<h5>" + "</p>" + "</h5>";
            }

            //pos.charFontBText(CLSWEB_Parameter.NamePrinter);
            //pos.printText(CLSWEB_Parameter.NamePrinter, CorpoCupom);

            Formapagamento = "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";
            Formapagamento += "<p>" + "<h5>" + "Valor Total     " + TxTotalGeral.Text.PadLeft(20, ' ') + "</p>" + "</h5>";
            Formapagamento += "<p>" + "<h5>" + "Valor Pago      " + TxValorPagar.Text.PadLeft(20, ' ') + "</p>" + "</h5>";
            Formapagamento += "<p>" + "<h5>" + "Troco           " + Decimal.Subtract(Decimal.Parse(TxTotalGeral.Text), Decimal.Parse(TxValorPagar.Text)).ToString().PadLeft(20, ' ') + "</p>" + "</h5>";
            Formapagamento += "<p>" + "<h5>" + "Forma Pagamento " + CbFormaPagamento.Text.PadLeft(20, ' ') + "</p>" + "</h5>";
            Formapagamento += "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";

            //pos.charFontBText(CLSWEB_Parameter.NamePrinter);
            //pos.printText(CLSWEB_Parameter.NamePrinter, Formapagamento);

            FinalizaVenda = "<p>" + "<h5>" + "Numero: " + CLSWEB_Parameter.PadraoCupom.ToString() + " Serie: " + "1" + " Emissao: " + DateTime.Now.ToString("dd-MM-yy") + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "- Via do Consumidor ".PadLeft(28, ' ') + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "Consute em: http://nfe.sefaz.ba.gov.br/servicos/nfce/Modulos/Geral/NFCEC_consulta_chave_acesso.aspx " + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "Chave de Acesso".PadLeft(25, ' ') + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + CLSWEB_Parameter.ChaveNFCe.PadLeft(10, ' ') + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";
            if (String.IsNullOrEmpty(CPF))
            {
                FinalizaVenda += "<p>" + "<h5>" + "Consumidor nao identificado".PadLeft(30, ' ') + "</p>" + "</h5>";
            }
            else
            {
                FinalizaVenda += CPF.PadLeft(28, ' ') + Environment.NewLine;
            }

            FinalizaVenda += "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "Consulta via leitor de QR Code".PadLeft(30, ' ') + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "*************************************" + "</p>" + "</h5>";
            FinalizaVenda += "<p>" + "<h5>" + "Prot. autorizacao: " + "" + "</p>" + "</h5>";

            //pos.charFontBText(CLSWEB_Parameter.NamePrinter);
            //pos.printText(CLSWEB_Parameter.NamePrinter, FinalizaVenda);

            
            String Scriptprintweb = "var myWindow = window.open();";
            Scriptprintweb += "myWindow.document.write('"+Cupom+ CorpoCupom+Formapagamento+FinalizaVenda+"');";
            Scriptprintweb += "myWindow.print();";

            ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", Scriptprintweb, true);

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
        finally
        {
            TxValorPagar.Text = "0,00";
            TxSubTotal.Text = "0,00";
            TxTotal.Text = "0,00";
            TxTotalGeral.Text = "0,00";
            TxDesconto.Text = "0,00";
            TxPreco.Text = "0,00";
            TxQuant.Text = "0";
            TxQuantidade.Text = "0";
            TxCodigo.Text = String.Empty;
            TxNumero.Text = String.Empty;
            TxSerie.Text = String.Empty;
            TxDescricao.Text = String.Empty;
            CLSWEB_Parameter.Item = 0;

            DgVenda.DataSource = null;
        }

    }

    protected void DgVenda_DataBound(object sender, EventArgs e)
    {
        try
        {
           
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private Decimal Total;
    protected void DgVenda_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if(e.Row.RowType == DataControlRowType.DataRow)
            {
                Total = Total + Decimal.Parse(DataBinder.Eval(e.Row.DataItem, "Total").ToString());
                TxSubTotal.Text = Total.ToString("#####0.00");
                TxTotalGeral.Text = Total.ToString("#####0.00");
            }
            
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void CbFormaPagamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }

    protected void CbFormaPagamento_TextChanged(object sender, EventArgs e)
    {
        
    }

    protected void BtDesconto_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Decimal SubTotal = Decimal.Parse(TxSubTotal.Text);
            Decimal Desconto = Decimal.Parse(TxDesconto.Text);

            Desconto = Decimal.Multiply(SubTotal, Desconto) / 100;

            TxTotalGeral.Text = Decimal.Subtract(SubTotal, Desconto).ToString("#####0.00");

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }

    }

    protected void BtParcelas_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (CbFormaPagamento.Text.Equals("CREDITO"))
            {
                CbParcelas.Enabled = true;

                CbParcelas.Items.Clear();

                List<Bioghet_Tarifas> Listar_Tarifas = _ConsultaSQL_DB.Listar_Parcelas();

                for (int i = 0; i < Listar_Tarifas.Count; i++)
                {
                    CbParcelas.Items.Add(Listar_Tarifas[i].Parcela.ToString());
                }
            }
            else if (CbFormaPagamento.Text.Equals("MERCADO PAGO"))
            {
                String fullURL = "window.open('/Pagamento/MercadoPago.aspx', '_blank', 'height=330,width=350');";
                ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
            }
            else if (CbFormaPagamento.Text.Equals("PAGSEGURO"))
            {
                String fullURL = "window.open('/Pagamento/PagSeguro.aspx', '_blank', 'height=550,width=600');";
                ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
            }
            else
            {
                CbParcelas.Enabled = false;
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgVenda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //Page.Controls.Add(new LiteralControl("Confirm()"));

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CONFIRMAR", "Confirm()", true);

            string confirmValue = Request.Form["confirm_value"];

            if (confirmValue == "Yes")
            {
                int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_Excluir.Excluir_iTEMVenda(CLSWEB_Parameter.PadraoCupom, CLSWEB_Parameter.CodigoFilial, int.Parse(DgVenda.SelectedRow.Cells[0].Text));

                if (retorno.Equals(1))
                {
                    SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
                    conn.Open();
					
                    SqlCommand comando = new SqlCommand("SELECT DISTINCT V.ITEM, P.CODIGOINTERNO AS CODIGO, P.DESCRICAO, V.QUANTIDADE, P.PRECOVAREJO, V.TOTAL FROM BIOGHET_PRODUTO P, BIOGHET_VENDA V WHERE V.PRODUTO = P.CODIGOINTERNO AND P.CODIGOINTERNO =" + TxCodigo.Text + " AND V.CUPOM = " + CLSWEB_Parameter.PadraoCupom, conn);
                    SqlDataReader reader = comando.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    DgVenda.DataSource = dt;
                    DgVenda.DataBind();
                    conn.Close();
                }

            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgVenda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       
    }

    protected void BtCancelarVenda_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            
            
            Realsoft_POS58.Printer_Pos58e pos = new Realsoft_POS58.Printer_Pos58e();
            String Cupom = String.Empty;

            Bioghet_Empresa _empresa = _ConsultaSQL_DB.Consultar_DadosFilial(CLSWEB_Parameter.CodigoFilial);

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CONFIRMAR", "Confirmcancel()", true);

            string confirmValue = Request.Form["confirm_value"];

            if (confirmValue == "Yes")
            {
                int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_Excluir.Excluir_Venda(CLSWEB_Parameter.PadraoCupom, CLSWEB_Parameter.CodigoFilial);

                if (retorno.Equals(1))
                {
                    
                    //Cupom = "BIOGHET TECNOLOGIA".PadLeft(28,' ') + Environment.NewLine;
                    Cupom = "  CNPJ: ".PadLeft(5, ' ') + _empresa.CNPJ.PadLeft(5, ' ') + "I.E:" + "025.475.151" + Environment.NewLine;
                    Cupom += "TELEFONE: ".PadLeft(12) + _empresa.Telefone.PadLeft(5, ' ') + " / " + _empresa.Celular.PadLeft(5, ' ') + Environment.NewLine;
                    Cupom += "LOJA: ".PadLeft(12) + _empresa.RazaoSocial.PadLeft(5, ' ') + Environment.NewLine;
                    Cupom += "*************************************" + Environment.NewLine;
                    Cupom += "DANFE NFC-e - Documento Auxiliar da Nota " + Environment.NewLine;
                    Cupom += "Fiscal de Consumidor Eletronica".PadLeft(25, ' ') + Environment.NewLine;
                    Cupom += "*************************************" + Environment.NewLine;
                    Cupom += "CANCELAMENTO DO CUPOM: " + CLSWEB_Parameter.PadraoCupom.ToString() + Environment.NewLine;
                    Cupom += "*************************************" + Environment.NewLine;
                    Cupom += "CUPOM CANCELADO".PadLeft(10, ' ') + Environment.NewLine;

                    pos.charFontBText(CLSWEB_Parameter.NamePrinter);
                    pos.printText(CLSWEB_Parameter.NamePrinter, Cupom);

                    PadraoDefault();

                    TxValorPagar.Text = "0,00";
                    TxSubTotal.Text = "0,00";
                    TxTotal.Text = "0,00";
                    TxTotalGeral.Text = "0,00";
                    TxDesconto.Text = "0,00";
                    TxPreco.Text = "0,00";
                    TxQuant.Text = "0";
                    TxQuantidade.Text = "0";
                    TxCodigo.Text = String.Empty;
                    TxNumero.Text = String.Empty;
                    TxSerie.Text = String.Empty;
                    TxDescricao.Text = String.Empty;
                    CLSWEB_Parameter.Item = 0;
                    DgVenda.DataSource = null;
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtConsultarProduto_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String fullURL = "window.open('Consultas/ViewerModelos.aspx', '_blank', 'height=1024,width=1024');";
            ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtLimpar_Click(object sender, ImageClickEventArgs e)
    {
        TxDesconto.Text = "0,00";
        TxTotal.Text = "0,00";
        TxPreco.Text = "0,00";
        TxQuant.Text = "0";
        TxQuantidade.Text = "0";
        TxCodigo.Text = String.Empty;
        TxNumero.Text = String.Empty;
        TxSerie.Text = String.Empty;
        TxDescricao.Text = String.Empty;
    }
}
