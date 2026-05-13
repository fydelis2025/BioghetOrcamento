using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class __Produto__ : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsPostBack.Equals(false))
            {
                PadraoDefault();
            }
        }
        catch(HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    public bioghet_produto _produto;
    public Bioghet_Fornecedor _fornecedor;
    public Bioghet_Armazenamento _armazenamento;
    public Bioghet_Estoque _estoque;
    private int retorno;
    private void PadraoDefault()
    {
        try
        {
            Random codigo = new Random();

            _produto = null;
            _fornecedor = null;
            _armazenamento = null;
            _estoque = null;

            ChAparelho.Checked = true;
            ChNovo.Checked = true;
            ChTestado.Checked = true;

            TxDescricao.Text = String.Empty;
            TxCodigo.Text = codigo.Next(999999).ToString();
            TxBarra.Text = String.Empty;
            TxSerie.Text = String.Empty;
            //CbTipoPecas.Text = String.Empty;
            TxPrecoCusto.Text = "0";
            TxPorcVarejo.Text = "0";
            TxVendaVarejo.Text = "0";
            TxPorcAtacado.Text = "0";
            TxPrecoAtacado.Text = "0";
            TxFornecedor.Text = String.Empty;
            TxCNPJ.Text = String.Empty;
            TxTelefone.Text = String.Empty;
            TxContato.Text = String.Empty;
            DtCompra.Text = DateTime.Now.ToString("dd-MM-yy");
            TxGarantia.Text = "0";
            DtGarantia.Text = DateTime.Now.ToString("dd-MM-yy");
            //-----------------------------------

            TxPrateleira.Text = "0";
            TxCompartimento.Text = "0";
            TxGaveta.Text = "0";
            TxCaixa.Text = "0";
            TxEstGeral.Text = "0";
            TxLado.Text = "0";
            TxPrateleira_.Text = "0";
            TxCaixa_.Text = "0";
            TxGancho.Text = "0";
            TxQtde.Text = "0";

            //------------------------------------

            TxPrateleira.Text = "P-";
            TxCompartimento.Text = "C-";
            TxGaveta.Text = "G-";
            TxCaixa.Text = "CX-";
            TxEstGeral.Text = "0";
            TxLado.Text = "L-";
            TxPrateleira_.Text = "P-";
            TxCaixa_.Text = "CX-";
            TxGancho.Text = "GA-";
            TxQtde.Text = "0";
            TxQuantidade.Text = "0";

            TxDescricao.Focus();

            CbTipoPecas.Items.Clear();

            List<Bioghet_TipoPecas> _TipoPecas = _ConsultaSQL_DB.Listar_TipoPeca(_ConsultaSQL_DB.Consultar_IDTipoServico("CELULAR"));

            for (int TipoPecas = 0; TipoPecas < _TipoPecas.Count; TipoPecas++)
            {
                CbTipoPecas.Items.Add(_TipoPecas[TipoPecas].ID.ToString() + " - " + _TipoPecas[TipoPecas].Descricao.ToUpper());
            }

            CbFilial.Items.Clear();

            List<Filial> _filial = _ConsultaSQL_DB.Listar_Filial();

            for(int i = 0; i < _filial.Count; i++)
            {
                CbFilial.Items.Add(_filial[i].ID + " - " + _filial[i].RazaoSocial);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtIncluirEstoque_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            _armazenamento = null;

            TxPrateleira.Text = "P-";
            TxCompartimento.Text = "C-";
            TxGaveta.Text = "G-";
            TxCaixa.Text = "CX-";
            TxEstGeral.Text = "0";
            TxLado.Text = "L-";
            TxPrateleira_.Text = "P-";
            TxCaixa_.Text = "CX-";
            TxGancho.Text = "GA-";
            TxQtde.Text = "0";

            CbFilial.Focus();

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtSalvarEstoque_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            if (String.IsNullOrWhiteSpace(TxCodigo.Text))
            {
                throw new Exception("CAMPO CODIGO INTERNO É OBRIGATÓRIO");
            }
            else
            {
                if (_armazenamento == null)
                {
                    _armazenamento = new Bioghet_Armazenamento();
                    _armazenamento.ID = _ConsultaSQL_DB.Consultar_ID_Produto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), int.Parse(CbFilial.Text.Remove(2)));
                    _armazenamento.CodigoProduto = TxCodigo.Text;
                    _armazenamento.Filial = int.Parse(CbFilial.Text.Remove(2).Replace(" ", ""));
                    _armazenamento.Prateleira = TxPrateleira.Text;
                    _armazenamento.Gaveta = TxGaveta.Text;
                    _armazenamento.Caixa = TxCaixa.Text;
                    _armazenamento.Compartimento = TxCompartimento.Text;
                    _armazenamento.EstoqueGeral = Int32.Parse(TxEstGeral.Text);
                    _armazenamento.Lado = TxLado.Text;
                    _armazenamento.LadoPrateleira = TxPrateleira_.Text;
                    _armazenamento.LadoGancho = TxGancho.Text;
                    _armazenamento.LadoCaixa = TxCaixa_.Text;
                    _armazenamento.Qtde = Int32.Parse(TxQtde.Text);
                    _armazenamento.TipoPeca = Int32.Parse(CbTipoPecas.Text.Remove(2));
                    _armazenamento.QtdePeca = Int32.Parse(TxQuantidade.Text);

                    //Int32 _retornopeca = _ConsultaSQL_DB.Consultar_QTDEPeca(TxCodigo.Text, int.Parse(CbFilial.Text.Remove(2)));

                    //if (_retornopeca.Equals(0))
                    //{
                    retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Armazenamento(_armazenamento);

                    if (retorno.Equals(1))
                    {
                        _armazenamento = null;
                        throw new HttpException("Armazenamento criado com sucesso");
                    }
                    else
                    {
                        //MessageBox.Show("Error no armazenamento do produto, favor verifique", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    //}
                }
                else
                {
                    _armazenamento.ID = int.Parse(LbCodigoProduto.Text);
                    _armazenamento.CodigoProduto = TxCodigo.Text;
                    _armazenamento.Filial = int.Parse(CbFilial.Text.Remove(2).Replace(" ", "")); ;
                    _armazenamento.Prateleira = TxPrateleira.Text;
                    _armazenamento.Gaveta = TxGaveta.Text;
                    _armazenamento.Caixa = TxCaixa.Text;
                    _armazenamento.Compartimento = TxCompartimento.Text;
                    _armazenamento.EstoqueGeral = Int32.Parse(TxEstGeral.Text);
                    _armazenamento.Lado = TxLado.Text;
                    _armazenamento.LadoPrateleira = TxPrateleira_.Text;
                    _armazenamento.LadoGancho = TxGancho.Text;
                    _armazenamento.LadoCaixa = TxCaixa_.Text;
                    _armazenamento.Qtde = Int32.Parse(TxQtde.Text);
                    _armazenamento.TipoPeca = Int32.Parse(CbTipoPecas.Text.Remove(2));
                    _armazenamento.QtdePeca = Int32.Parse(TxQuantidade.Text);

                    retorno = Bioghet_Orcamento.Classes.Bioghet_UpdateSQL.Update_Armazenamento(_armazenamento);

                    if (retorno.Equals(1))
                    {
                        _armazenamento = null;
                        throw new HttpException("Armazenamento atualizado com sucesso");
                    }
                    else
                    {
                        // MessageBox.Show("Error ao atualizar o  armazenamento do produto, favor verifique", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtIncluir_Click(object sender, ImageClickEventArgs e)
    {
        PadraoDefault();
    }

    protected void Criar_Fornecedor()
    {
        try
        {
            if (_fornecedor == null)
            {
                _fornecedor = new Bioghet_Fornecedor();
                _fornecedor.CodigoProduto = TxCodigo.Text;
                _fornecedor.CNPJCPF = TxCNPJ.Text;
                _fornecedor.RazaoSocial = TxFornecedor.Text;
                _fornecedor.Telefone = TxTelefone.Text;
                _fornecedor.Contato = TxContato.Text;
                _fornecedor.IDProduto = _ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, _produto.TipoPeca, int.Parse(CbFilial.Text.Remove(2)));

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Fornecedor(_fornecedor);

                if (retorno.Equals(0))
                {
                    // MessageBox.Show("Fornecedor criado com sucesso", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //MessageBox.Show("Error no cadastro do produto, favor verifique", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                _fornecedor.CodigoProduto = TxCodigo.Text;
                _fornecedor.CNPJCPF = TxCNPJ.Text;
                _fornecedor.RazaoSocial = TxFornecedor.Text;
                _fornecedor.Telefone = TxTelefone.Text;
                _fornecedor.Contato = TxContato.Text;
                _fornecedor.IDProduto = int.Parse(LbCodigoProduto.Text);

                int retorno = Bioghet_Orcamento.Classes.Bioghet_UpdateSQL.Update_Fornecedor(_fornecedor);

                if (retorno.Equals(0))
                {
                    ///MessageBox.Show("Fornecedor atualizado com sucesso", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //MessageBox.Show("Error na atualização do fornecedor, favor verifique", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtSalvar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (String.IsNullOrWhiteSpace(TxCodigo.Text))
            {
                throw new HttpException("CAMPO CODIGO INTERNO É OBRIGATÓRIO");
            }
            else if (String.IsNullOrWhiteSpace(CbFilial.Text))
            {
                throw new HttpException("FILIAL É OBRIGATÓRIO");
            }
            else
            {
                if (_produto == null)
                {
                    _produto = new bioghet_produto();

                    _produto.CodigoInterno = TxCodigo.Text;
                    _produto.CodigoBarra = TxBarra.Text;
                    _produto.Serial = TxSerie.Text;
                    _produto.PrecoCusto = Decimal.Parse(TxPrecoCusto.Text);
                    _produto.PVarejo = Decimal.Parse(TxPorcVarejo.Text);
                    _produto.PrecoVarejo = Decimal.Parse(TxVendaVarejo.Text);
                    _produto.PAtacado = Decimal.Parse(TxPorcAtacado.Text);
                    _produto.PrecoAtacado = Decimal.Parse(TxPrecoAtacado.Text);
                    _produto.Desconto = 0;
                    _produto.DataCompra = DateTime.Parse(DtCompra.Text);
                    _produto.Garantia = Int32.Parse(TxGarantia.Text);
                    _produto.FimGarantia = DateTime.Parse(DtGarantia.Text);
                    _produto.Aparelho = ChAparelho.Checked;
                    _produto.Peca = ChPeca.Checked;
                    _produto.Novo = ChNovo.Checked;
                    _produto.Usado = ChUsado.Checked;
                    _produto.NTestada = ChNTestada.Checked;
                    _produto.Defeito = ChDefeito.Checked;
                    _produto.RetAparelho = ChRetorno.Checked;
                    _produto.Testado = ChTestado.Checked;
                    _produto.Descricao = TxDescricao.Text;
                    _produto.TipoPeca = int.Parse(CbTipoPecas.Text.Remove(2));
                    _produto.Quantidade = int.Parse(TxQuantidade.Text);
                    _produto.Lote = TxLote.Text;
                    _produto.Filial = int.Parse(CbFilial.Text.Remove(2).Replace(" ", ""));

                    int retornocadprod = _ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, _produto.TipoPeca, int.Parse(CbFilial.Text.Remove(2)));

                    if (retornocadprod.Equals(0))
                    {
                        int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Produto(_produto);

                        if (retorno.Equals(1))
                        {
                            throw new HttpException("Produto criado com sucesso");
                        }
                        else
                        {
                            throw new HttpException("Error no cadastro do produto, favor verifique");
                        }
                    }
                    else
                    {
                        throw new Exception("PRODUTO JA CADASTRADO");
                    }
                }
                else
                {
                    _produto.CodigoInterno = TxCodigo.Text;
                    _produto.CodigoBarra = TxBarra.Text;
                    _produto.Serial = TxSerie.Text;
                    _produto.PrecoCusto = Decimal.Parse(TxPrecoCusto.Text);
                    _produto.PVarejo = Decimal.Parse(TxPorcVarejo.Text);
                    _produto.PrecoVarejo = Decimal.Parse(TxVendaVarejo.Text);
                    _produto.PAtacado = Decimal.Parse(TxPorcAtacado.Text);
                    _produto.PrecoAtacado = Decimal.Parse(TxPrecoAtacado.Text);
                    _produto.Desconto = 0;
                    _produto.DataCompra = DateTime.Parse(DtCompra.Text);
                    _produto.Garantia = Int32.Parse(TxGarantia.Text);
                    _produto.FimGarantia = DateTime.Parse(DtGarantia.Text);
                    _produto.Aparelho = ChAparelho.Checked;
                    _produto.Peca = ChPeca.Checked;
                    _produto.Novo = ChNovo.Checked;
                    _produto.Usado = ChUsado.Checked;
                    _produto.NTestada = ChNTestada.Checked;
                    _produto.Defeito = ChDefeito.Checked;
                    _produto.RetAparelho = ChRetorno.Checked;
                    _produto.Testado = ChTestado.Checked;
                    _produto.Descricao = TxDescricao.Text;
                    _produto.TipoPeca = int.Parse(CbTipoPecas.Text.Remove(2));
                    _produto.Quantidade = int.Parse(TxQuantidade.Text);
                    _produto.Lote = TxLote.Text;
                    _produto.Filial = int.Parse(CbFilial.Text.Remove(2).Replace(" ", ""));
                    _produto.ID = int.Parse(LbCodigoProduto.Text);

                    int retorno = Bioghet_Orcamento.Classes.Bioghet_UpdateSQL.Update_Produto(_produto);

                    throw new HttpException("Produto atualizado com sucesso");

                    //if (retorno.Equals(1))
                    //{
                    //    MessageBox.Show("Produto atualizado com sucesso", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //}
                    //else
                    //{
                    //    MessageBox.Show("Error na atualização do produto, favor verifique", "Informações do Produto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //}
                }
                
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
        finally
        {
            Criar_Fornecedor();
        }
    }

    protected void BtEstoque_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            TxEstTotalPituba.Text = "0";
            TxTotalTJ.Text = "0";
            TxTotalBrio.Text = "0";
            TxTotalSP.Text = "0";
            TxTotalVT.Text = "0";
            TxTotalVT1.Text = "0";

            //--------------------PITUBA------------------------------//
            //_estoque = Classes.Bioghet_Consultas.Consultar_Estoque_Loja(TxCodigo.Text, Classes.Bioghet_Consultas.Consultar_CodigoFilial(LbLoja1.Text));
            _estoque = _ConsultaSQL_DB.Consultar_Estoque_Loja(TxCodigo.Text, int.Parse(LbLoja1.Text.Remove(2)));

            if (_estoque != null)
            {
                TxPratPituba.Text = _estoque.Prateleira;
                TxCompPituba.Text = _estoque.Compartimento;
                TxGavetaPituba.Text = _estoque.Gaveta;
                TxCaixaPituba.Text = _estoque.Caixa;
                TxESTPituba.Text = _estoque.EstoqueGeral.ToString();

                TxOrigPituba.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(1, TxCodigo.Text, int.Parse(LbLoja1.Text.Remove(2))).ToString();

                Tx1Pituba.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(2, TxCodigo.Text, int.Parse(LbLoja1.Text.Remove(2))).ToString();

                Tx2Pituba.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(3, TxCodigo.Text, int.Parse(LbLoja1.Text.Remove(2))).ToString();

                TxGePituba.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(4, TxCodigo.Text, int.Parse(LbLoja1.Text.Remove(2))).ToString();

                TxFrentQtde1.Text = _ConsultaSQL_DB.Consultar_QuantidadeFrenteLoja(TxCodigo.Text, int.Parse(LbLoja1.Text.Remove(2))).ToString();

                TxEstTotalPituba.Text = Convert.ToString(int.Parse(TxOrigPituba.Text) + int.Parse(Tx1Pituba.Text) + int.Parse(Tx2Pituba.Text) + int.Parse(TxGePituba.Text));

                TxTotalSaida1.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), 4), 4).ToString();
            }
            //----------------------------------------------------------//

            ////--------------------TELECENTRO------------------------------//
            //_estoque = Classes.Bioghet_Consultas.Consultar_Estoque_Loja(TxCodigo.Text, Classes.Bioghet_Consultas.Consultar_CodigoFilial(LbLoja2.Text));
            _estoque = _ConsultaSQL_DB.Consultar_Estoque_Loja(TxCodigo.Text, int.Parse(LbLoja2.Text.Remove(2)));

            if (_estoque != null)
            {
                TxPratTJ.Text = _estoque.Prateleira;
                TxCompTJ.Text = _estoque.Compartimento;
                TxGavetaTJ.Text = _estoque.Gaveta;
                TxCaixaTJ.Text = _estoque.Caixa;
                TxEstTJ.Text = _estoque.EstoqueGeral.ToString();

                TxOrigTJ.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(1, TxCodigo.Text, _ConsultaSQL_DB.Consultar_CodigoFilial(LbLoja2.Text)).ToString();

                Tx1TJ.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(2, TxCodigo.Text, _ConsultaSQL_DB.Consultar_CodigoFilial(LbLoja2.Text)).ToString();

                Tx2TJ.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(3, TxCodigo.Text, _ConsultaSQL_DB.Consultar_CodigoFilial(LbLoja2.Text)).ToString();

                TxGeTJ.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(4, TxCodigo.Text, _ConsultaSQL_DB.Consultar_CodigoFilial(LbLoja2.Text)).ToString();

                TxFrentQtde2.Text = _ConsultaSQL_DB.Consultar_QuantidadeFrenteLoja(TxCodigo.Text, _ConsultaSQL_DB.Consultar_CodigoFilial(LbLoja2.Text)).ToString();

                TxTotalTJ.Text = Convert.ToString(int.Parse(TxOrigTJ.Text) + int.Parse(Tx1TJ.Text) + int.Parse(Tx2TJ.Text) + int.Parse(TxGeTJ.Text));

                TxTotalSaida2.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), 5), 5).ToString();
            }
            ////--------------------------------------------------------------//


            //--------------------BOCA DO RIO------------------------------//
            //_estoque = Classes.Bioghet_Consultas.Consultar_Estoque_Loja(TxCodigo.Text, Classes.Bioghet_Consultas.Consultar_CodigoFilial(LbLoja3.Text));
            _estoque = _ConsultaSQL_DB.Consultar_Estoque_Loja(TxCodigo.Text, int.Parse(LbLoja3.Text.Remove(2)));

            if (_estoque != null)
            {
                TxPratBrio.Text = _estoque.Prateleira;
                TxCompBrio.Text = _estoque.Compartimento;
                TxGavetaBrio.Text = _estoque.Gaveta;
                TxCaixaBrio.Text = _estoque.Caixa;
                TxEstBrio.Text = _estoque.EstoqueGeral.ToString();

                TxOrigBrio.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(1, TxCodigo.Text, int.Parse(LbLoja3.Text.Remove(2))).ToString();

                Tx1Brio.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(2, TxCodigo.Text, int.Parse(LbLoja3.Text.Remove(2))).ToString();

                Tx2Brio.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(3, TxCodigo.Text, int.Parse(LbLoja3.Text.Remove(2))).ToString();

                TxGeBrio.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(4, TxCodigo.Text, int.Parse(LbLoja3.Text.Remove(2))).ToString();

                TxFrentQtde3.Text = _ConsultaSQL_DB.Consultar_QuantidadeFrenteLoja(TxCodigo.Text, int.Parse(LbLoja3.Text.Remove(2))).ToString();

                TxTotalBrio.Text = Convert.ToString(int.Parse(TxOrigBrio.Text) + int.Parse(Tx1Brio.Text) + int.Parse(Tx2Brio.Text) + int.Parse(TxGeBrio.Text));

                TxTotalSaida3.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), 11), 11).ToString();
            }
            //----------------------------------------------------------//

            ////-------------------SPTECH SP-----------------------------//
            //_estoque = Classes.Bioghet_Consultas.Consultar_Estoque_Loja(TxCodigo.Text, Classes.Bioghet_Consultas.Consultar_CodigoFilial(LbLoja4.Text));
            _estoque = _ConsultaSQL_DB.Consultar_Estoque_Loja(TxCodigo.Text, int.Parse(LbLoja4.Text.Remove(2)));
            if (_estoque != null)
            {
                TxPratSP.Text = _estoque.Prateleira;
                TxCompSP.Text = _estoque.Compartimento;
                TxGavetaSP.Text = _estoque.Gaveta;
                TxCaixaSP.Text = _estoque.Caixa;
                TxEstSP.Text = _estoque.EstoqueGeral.ToString();

                TxOrigSP.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(1, TxCodigo.Text, int.Parse(LbLoja4.Text.Remove(2))).ToString();

                Tx1SP.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(2, TxCodigo.Text, int.Parse(LbLoja4.Text.Remove(2))).ToString();

                Tx2SP.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(3, TxCodigo.Text, int.Parse(LbLoja4.Text.Remove(2))).ToString();

                TxGeSP.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(4, TxCodigo.Text, int.Parse(LbLoja4.Text.Remove(2))).ToString();

                TxFrentQtde4.Text = _ConsultaSQL_DB.Consultar_QuantidadeFrenteLoja(TxCodigo.Text, int.Parse(LbLoja4.Text.Remove(2))).ToString();

                TxTotalSP.Text = Convert.ToString(int.Parse(TxOrigSP.Text) + int.Parse(Tx1SP.Text) + int.Parse(Tx2SP.Text) + int.Parse(TxGeSP.Text));

                TxTotalSaida4.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), 12), 12).ToString();
            }
            ////----------------------------------------------------------//

            ////-------------------VIRUTAL1------------------------------//
            //_estoque = Classes.Bioghet_Consultas.Consultar_Estoque_Loja(TxCodigo.Text, Classes.Bioghet_Consultas.Consultar_CodigoFilial(LbLoja5.Text));
            _estoque = _ConsultaSQL_DB.Consultar_Estoque_Loja(TxCodigo.Text, int.Parse(LbLoja5.Text.Remove(2)));
            if (_estoque != null)
            {
                TxPratVT.Text = _estoque.Prateleira;
                TxCompVT.Text = _estoque.Compartimento;
                TxGavetaVT.Text = _estoque.Gaveta;
                TxCaixaVT.Text = _estoque.Caixa;
                TxEstVT.Text = _estoque.EstoqueGeral.ToString();

                TxOrigVT.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(1, TxCodigo.Text, int.Parse(LbLoja5.Text.Remove(2))).ToString();

                Tx1VT.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(2, TxCodigo.Text, int.Parse(LbLoja5.Text.Remove(2))).ToString();

                Tx2VT.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(3, TxCodigo.Text, int.Parse(LbLoja5.Text.Remove(2))).ToString();

                TxGeVT.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(4, TxCodigo.Text, int.Parse(LbLoja5.Text.Remove(2))).ToString();

                TxFrentQtde5.Text = _ConsultaSQL_DB.Consultar_QuantidadeFrenteLoja(TxCodigo.Text, int.Parse(LbLoja5.Text.Remove(2))).ToString();

                TxTotalVT.Text = Convert.ToString(int.Parse(TxOrigVT.Text) + int.Parse(Tx1VT.Text) + int.Parse(Tx2VT.Text) + int.Parse(TxGeVT.Text));

                TxTotalSaida5.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), 8), 8).ToString();
            }
            ////----------------------------------------------------------//

            ////-------------------VIRUTAL2------------------------------//
            _estoque = _ConsultaSQL_DB.Consultar_Estoque_Loja(TxCodigo.Text, int.Parse(LbLoja6.Text.Remove(2)));
            //_estoque = Classes.Bioghet_Consultas.Consultar_Estoque_Loja(TxCodigo.Text, Classes.Bioghet_Consultas.Consultar_CodigoFilial(LbLoja6.Text));
            if (_estoque != null)
            {
                TxPratVT1.Text = _estoque.Prateleira;
                TxCompVT1.Text = _estoque.Compartimento;
                TxGavetaVT1.Text = _estoque.Gaveta;
                TxCaixaVT1.Text = _estoque.Caixa;
                TxEstVT1.Text = _estoque.EstoqueGeral.ToString();

                TxOrigVT1.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(1, TxCodigo.Text, int.Parse(LbLoja6.Text.Remove(2))).ToString();

                Tx1VT1.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(2, TxCodigo.Text, int.Parse(LbLoja6.Text.Remove(2))).ToString();

                Tx2VT1.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(3, TxCodigo.Text, int.Parse(LbLoja6.Text.Remove(2))).ToString();

                TxGeVT1.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoque(4, TxCodigo.Text, int.Parse(LbLoja6.Text.Remove(2))).ToString();

                TxFrentQtde6.Text = _ConsultaSQL_DB.Consultar_QuantidadeFrenteLoja(TxCodigo.Text, int.Parse(LbLoja6.Text.Remove(2))).ToString();

                TxTotalVT1.Text = Convert.ToString(int.Parse(TxOrigVT1.Text) + int.Parse(Tx1VT1.Text) + int.Parse(Tx2VT1.Text) + int.Parse(TxGeVT1.Text));

                TxTotalSaida6.Text = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), 9), 9).ToString();
            }
            ////----------------------------------------------------------//

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
        finally
        {
            Decimal Soma = 0;
            Decimal QtdeSaida;

            Soma = Decimal.Parse(TxEstTotalPituba.Text) + Decimal.Parse(TxTotalTJ.Text) + Decimal.Parse(TxTotalBrio.Text) + Decimal.Parse(TxTotalSP.Text) + Decimal.Parse(TxTotalVT.Text) + Decimal.Parse(TxTotalVT1.Text);

            LbGeral.Text = Soma.ToString();

            QtdeSaida = _ConsultaSQL_DB.Consultar_QuantidadeEstoqueSaida(_ConsultaSQL_DB.Consultar_IDProduto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), int.Parse(CbTipoPecas.Text.Remove(2))), int.Parse(CbFilial.Text.Remove(2)));

            //QtdeAtual = Classes.Bioghet_Consultas.Consultar_QuantidadeEstoque(Int32.Parse(CbTipoPecas.Text.Remove(2)), TxCodigo.Text, Int32.Parse(CbFilial.Text.Remove(2)));

            LbSaida.Text = QtdeSaida.ToString();

            //Decimal TotalAtual = Decimal.Subtract(QtdeAtual, QtdeSaida);

        }
    }

    protected void BtCalcularVarejo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Decimal Custo = Decimal.Parse(TxPrecoCusto.Text);
            Decimal MargemVarejo = Decimal.Parse(TxPorcVarejo.Text);

            Decimal Soma = Decimal.Multiply(Custo, MargemVarejo) / 100;

            TxVendaVarejo.Text = Decimal.Add(Soma, Custo).ToString("#####0.00");

            TxPorcAtacado.Focus();
            
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
    protected void BtCalcular_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Decimal Custo1 = Decimal.Parse(TxPrecoCusto.Text);
            Decimal MargemAtacado = Decimal.Parse(TxPorcAtacado.Text);

            Decimal Soma1 = Decimal.Multiply(Custo1, MargemAtacado) / 100;

            TxPrecoAtacado.Text = Decimal.Add(Soma1, Custo1).ToString("#####0.00");
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtTipo_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void BtConsultar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if(!String.IsNullOrWhiteSpace(TxCodigo.Text))
            {
                _produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigo(TxCodigo.Text);
                if (_produto != null)
                {
                    TxDescricao.Text = _produto.Descricao;
                    TxCodigo.Text = _produto.CodigoInterno;
                    TxBarra.Text = _produto.CodigoBarra;
                    TxSerie.Text = _produto.Serial;
                    TxLote.Text = _produto.Lote;
                    if (_produto.TipoPeca.Equals(1))
                    {
                        CbTipoPecas.SelectedIndex = 0;
                    }
                    else if (_produto.TipoPeca.Equals(2))
                    {
                        CbTipoPecas.SelectedIndex = 1;
                    }
                    else if (_produto.TipoPeca.Equals(3))
                    {
                        CbTipoPecas.SelectedIndex = 2;
                    }
                    else if (_produto.TipoPeca.Equals(4))
                    {
                        CbTipoPecas.SelectedIndex = 3;
                    }
                    else
                    {
                        CbTipoPecas.Text = "99 SEM CLASSIFICAÇÃO";
                    }
                    TxQuantidade.Text = _produto.Quantidade.ToString();
                    TxPrecoCusto.Text = _produto.PrecoCusto.ToString("#####0.00");
                    TxPorcVarejo.Text = _produto.PVarejo.ToString();
                    TxVendaVarejo.Text = _produto.PrecoVarejo.ToString("#####0.00");
                    TxPorcAtacado.Text = _produto.PAtacado.ToString();
                    TxPrecoAtacado.Text = _produto.PrecoAtacado.ToString("#####0.00");
                    //TxDesconto.Text = _produto.Desconto.ToString();

                    _fornecedor = _ConsultaSQL_DB.Consultar_FornecedorProduto(TxCodigo.Text, _produto.ID);
                    TxFornecedor.Text = _fornecedor.RazaoSocial;
                    TxCNPJ.Text = _fornecedor.CNPJCPF;
                    TxTelefone.Text = _fornecedor.Telefone;
                    TxContato.Text = _fornecedor.Contato;

                    _armazenamento = _ConsultaSQL_DB.Consultar_ArmazenamentoProduto(TxCodigo.Text, _produto.ID);
                    TxPrateleira.Text = _armazenamento.Prateleira;
                    TxCompartimento.Text = _armazenamento.Compartimento;
                    TxGaveta.Text = _armazenamento.Gaveta;
                    TxCaixa.Text = _armazenamento.Caixa;
                    TxEstGeral.Text = _armazenamento.EstoqueGeral.ToString();
                    TxLado.Text = _armazenamento.Lado;
                    TxPrateleira_.Text = _armazenamento.LadoPrateleira;
                    TxCaixa_.Text = _armazenamento.LadoCaixa;
                    TxGancho.Text = _armazenamento.LadoGancho;
                    TxQtde.Text = _armazenamento.Qtde.ToString();

                    if (_armazenamento.Filial.Equals(1))
                    {
                        CbFilial.SelectedIndex = 0;
                    }
                    else if (_armazenamento.Filial.Equals(2))
                    {
                        CbFilial.SelectedIndex = 1;
                    }
                    else if (_armazenamento.Filial.Equals(3))
                    {
                        CbFilial.SelectedIndex = 2;
                    }
                    else if (_armazenamento.Filial.Equals(4))
                    {
                        CbFilial.SelectedIndex = 3;
                    }
                    else if (_armazenamento.Filial.Equals(5))
                    {
                        CbFilial.SelectedIndex = 4;
                    }
                    else if (_armazenamento.Filial.Equals(6))
                    {
                        CbFilial.SelectedIndex = 5;
                    }
                    else
                    {
                        CbFilial.Items.Add("FILIAL NÃO ENCONTRADO");
                    }
                }
                else
                {
                    throw new HttpException("PRODUTO NÃO ENCONTRADO");
                }
            }
            else if (!String.IsNullOrWhiteSpace(TxBarra.Text))
            {
                _produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigoBarra(TxBarra.Text);
                if (_produto != null)
                {
                    TxDescricao.Text = _produto.Descricao;
                    TxCodigo.Text = _produto.CodigoInterno;
                    TxBarra.Text = _produto.CodigoBarra;
                    TxSerie.Text = _produto.Serial;
                    TxLote.Text = _produto.Lote;
                    if (_produto.TipoPeca.Equals(1))
                    {
                        CbTipoPecas.SelectedIndex = 0;
                    }
                    else if (_produto.TipoPeca.Equals(2))
                    {
                        CbTipoPecas.SelectedIndex = 1;
                    }
                    else if (_produto.TipoPeca.Equals(3))
                    {
                        CbTipoPecas.SelectedIndex = 2;
                    }
                    else if (_produto.TipoPeca.Equals(4))
                    {
                        CbTipoPecas.SelectedIndex = 3;
                    }
                    else
                    {
                        CbTipoPecas.Text = "99 SEM CLASSIFICAÇÃO";
                    }
                    TxQuantidade.Text = _produto.Quantidade.ToString();
                    TxPrecoCusto.Text = _produto.PrecoCusto.ToString("#####0.00");
                    TxPorcVarejo.Text = _produto.PVarejo.ToString();
                    TxVendaVarejo.Text = _produto.PrecoVarejo.ToString("#####0.00");
                    TxPorcAtacado.Text = _produto.PAtacado.ToString();
                    TxPrecoAtacado.Text = _produto.PrecoAtacado.ToString("#####0.00");
                    //TxDesconto.Text = _produto.Desconto.ToString();

                    _fornecedor = _ConsultaSQL_DB.Consultar_FornecedorProduto(TxBarra.Text, _produto.ID);
                    TxFornecedor.Text = _fornecedor.RazaoSocial;
                    TxCNPJ.Text = _fornecedor.CNPJCPF;
                    TxTelefone.Text = _fornecedor.Telefone;
                    TxContato.Text = _fornecedor.Contato;

                    _armazenamento = _ConsultaSQL_DB.Consultar_ArmazenamentoProduto(TxBarra.Text, _produto.ID);
                    TxPrateleira.Text = _armazenamento.Prateleira;
                    TxCompartimento.Text = _armazenamento.Compartimento;
                    TxGaveta.Text = _armazenamento.Gaveta;
                    TxCaixa.Text = _armazenamento.Caixa;
                    TxEstGeral.Text = _armazenamento.EstoqueGeral.ToString();
                    TxLado.Text = _armazenamento.Lado;
                    TxPrateleira_.Text = _armazenamento.LadoPrateleira;
                    TxCaixa_.Text = _armazenamento.LadoCaixa;
                    TxGancho.Text = _armazenamento.LadoGancho;
                    TxQtde.Text = _armazenamento.Qtde.ToString();

                    if (_armazenamento.Filial.Equals(1))
                    {
                        CbFilial.SelectedIndex = 0;
                    }
                    else if (_armazenamento.Filial.Equals(2))
                    {
                        CbFilial.SelectedIndex = 1;
                    }
                    else if (_armazenamento.Filial.Equals(3))
                    {
                        CbFilial.SelectedIndex = 2;
                    }
                    else if (_armazenamento.Filial.Equals(4))
                    {
                        CbFilial.SelectedIndex = 3;
                    }
                    else if (_armazenamento.Filial.Equals(5))
                    {
                        CbFilial.SelectedIndex = 4;
                    }
                    else if (_armazenamento.Filial.Equals(6))
                    {
                        CbFilial.SelectedIndex = 5;
                    }
                    else
                    {
                        CbFilial.Items.Add("FILIAL NÃO ENCONTRADO");
                    }
                }
                else
                {
                    throw new HttpException("PRODUTO NÃO ENCONTRADO");
                }
            }
           else
            {
                throw new HttpException("PRODUTO NÃO ENCONTRADO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtConsultar0_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (!String.IsNullOrWhiteSpace(TxSerie.Text))
            {
                _produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigoSerie(TxSerie.Text);
                if (_produto != null)
                {
                    TxDescricao.Text = _produto.Descricao;
                    TxCodigo.Text = _produto.CodigoInterno;
                    TxBarra.Text = _produto.CodigoBarra;
                    TxSerie.Text = _produto.Serial;
                    TxLote.Text = _produto.Lote;
                    if (_produto.TipoPeca.Equals(1))
                    {
                        CbTipoPecas.SelectedIndex = 0;
                    }
                    else if (_produto.TipoPeca.Equals(2))
                    {
                        CbTipoPecas.SelectedIndex = 1;
                    }
                    else if (_produto.TipoPeca.Equals(3))
                    {
                        CbTipoPecas.SelectedIndex = 2;
                    }
                    else if (_produto.TipoPeca.Equals(4))
                    {
                        CbTipoPecas.SelectedIndex = 3;
                    }
                    else
                    {
                        CbTipoPecas.Text = "99 SEM CLASSIFICAÇÃO";
                    }
                    TxQuantidade.Text = _produto.Quantidade.ToString();
                    TxPrecoCusto.Text = _produto.PrecoCusto.ToString("#####0.00");
                    TxPorcVarejo.Text = _produto.PVarejo.ToString();
                    TxVendaVarejo.Text = _produto.PrecoVarejo.ToString("#####0.00");
                    TxPorcAtacado.Text = _produto.PAtacado.ToString();
                    TxPrecoAtacado.Text = _produto.PrecoAtacado.ToString("#####0.00");
                    //TxDesconto.Text = _produto.Desconto.ToString();

                    _fornecedor = _ConsultaSQL_DB.Consultar_FornecedorProduto(TxSerie.Text, _produto.ID);
                    TxFornecedor.Text = _fornecedor.RazaoSocial;
                    TxCNPJ.Text = _fornecedor.CNPJCPF;
                    TxTelefone.Text = _fornecedor.Telefone;
                    TxContato.Text = _fornecedor.Contato;

                    _armazenamento = _ConsultaSQL_DB.Consultar_ArmazenamentoProduto(TxSerie.Text, _produto.ID);
                    TxPrateleira.Text = _armazenamento.Prateleira;
                    TxCompartimento.Text = _armazenamento.Compartimento;
                    TxGaveta.Text = _armazenamento.Gaveta;
                    TxCaixa.Text = _armazenamento.Caixa;
                    TxEstGeral.Text = _armazenamento.EstoqueGeral.ToString();
                    TxLado.Text = _armazenamento.Lado;
                    TxPrateleira_.Text = _armazenamento.LadoPrateleira;
                    TxCaixa_.Text = _armazenamento.LadoCaixa;
                    TxGancho.Text = _armazenamento.LadoGancho;
                    TxQtde.Text = _armazenamento.Qtde.ToString();

                    if (_armazenamento.Filial.Equals(1))
                    {
                        CbFilial.SelectedIndex = 0;
                    }
                    else if (_armazenamento.Filial.Equals(2))
                    {
                        CbFilial.SelectedIndex = 1;
                    }
                    else if (_armazenamento.Filial.Equals(3))
                    {
                        CbFilial.SelectedIndex = 2;
                    }
                    else if (_armazenamento.Filial.Equals(4))
                    {
                        CbFilial.SelectedIndex = 3;
                    }
                    else if (_armazenamento.Filial.Equals(5))
                    {
                        CbFilial.SelectedIndex = 4;
                    }
                    else if (_armazenamento.Filial.Equals(6))
                    {
                        CbFilial.SelectedIndex = 5;
                    }
                    else
                    {
                        CbFilial.Items.Add("FILIAL NÃO ENCONTRADO");
                    }
                }
                else
                {
                    throw new HttpException("PRODUTO NÃO ENCONTRADO");
                }
            }
            else if (!String.IsNullOrWhiteSpace(TxLote.Text))
            {
                _produto = _ConsultaSQL_DB.Consultar_ProdutoLojaCodigoLote(TxLote.Text);
                if (_produto != null)
                {
                    TxDescricao.Text = _produto.Descricao;
                    TxCodigo.Text = _produto.CodigoInterno;
                    TxBarra.Text = _produto.CodigoBarra;
                    TxSerie.Text = _produto.Serial;
                    TxLote.Text = _produto.Lote;
                    if (_produto.TipoPeca.Equals(1))
                    {
                        CbTipoPecas.SelectedIndex = 0;
                    }
                    else if (_produto.TipoPeca.Equals(2))
                    {
                        CbTipoPecas.SelectedIndex = 1;
                    }
                    else if (_produto.TipoPeca.Equals(3))
                    {
                        CbTipoPecas.SelectedIndex = 2;
                    }
                    else if (_produto.TipoPeca.Equals(4))
                    {
                        CbTipoPecas.SelectedIndex = 3;
                    }
                    else
                    {
                        CbTipoPecas.Text = "99 SEM CLASSIFICAÇÃO";
                    }
                    TxQuantidade.Text = _produto.Quantidade.ToString();
                    TxPrecoCusto.Text = _produto.PrecoCusto.ToString("#####0.00");
                    TxPorcVarejo.Text = _produto.PVarejo.ToString();
                    TxVendaVarejo.Text = _produto.PrecoVarejo.ToString("#####0.00");
                    TxPorcAtacado.Text = _produto.PAtacado.ToString();
                    TxPrecoAtacado.Text = _produto.PrecoAtacado.ToString("#####0.00");
                    //TxDesconto.Text = _produto.Desconto.ToString();

                    _fornecedor = _ConsultaSQL_DB.Consultar_FornecedorProduto(TxLote.Text, _produto.ID);
                    TxFornecedor.Text = _fornecedor.RazaoSocial;
                    TxCNPJ.Text = _fornecedor.CNPJCPF;
                    TxTelefone.Text = _fornecedor.Telefone;
                    TxContato.Text = _fornecedor.Contato;

                    _armazenamento = _ConsultaSQL_DB.Consultar_ArmazenamentoProduto(TxLote.Text, _produto.ID);
                    TxPrateleira.Text = _armazenamento.Prateleira;
                    TxCompartimento.Text = _armazenamento.Compartimento;
                    TxGaveta.Text = _armazenamento.Gaveta;
                    TxCaixa.Text = _armazenamento.Caixa;
                    TxEstGeral.Text = _armazenamento.EstoqueGeral.ToString();
                    TxLado.Text = _armazenamento.Lado;
                    TxPrateleira_.Text = _armazenamento.LadoPrateleira;
                    TxCaixa_.Text = _armazenamento.LadoCaixa;
                    TxGancho.Text = _armazenamento.LadoGancho;
                    TxQtde.Text = _armazenamento.Qtde.ToString();

                    if (_armazenamento.Filial.Equals(1))
                    {
                        CbFilial.SelectedIndex = 0;
                    }
                    else if (_armazenamento.Filial.Equals(2))
                    {
                        CbFilial.SelectedIndex = 1;
                    }
                    else if (_armazenamento.Filial.Equals(3))
                    {
                        CbFilial.SelectedIndex = 2;
                    }
                    else if (_armazenamento.Filial.Equals(4))
                    {
                        CbFilial.SelectedIndex = 3;
                    }
                    else if (_armazenamento.Filial.Equals(5))
                    {
                        CbFilial.SelectedIndex = 4;
                    }
                    else if (_armazenamento.Filial.Equals(6))
                    {
                        CbFilial.SelectedIndex = 5;
                    }
                    else
                    {
                        CbFilial.Items.Add("FILIAL NÃO ENCONTRADO");
                    }
                }
                else
                {
                    throw new HttpException("PRODUTO NÃO ENCONTRADO");
                }
            }
            else
            {
                throw new HttpException("PRODUTO NÃO ENCONTRADO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtExcluir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_Excluir.Excluir_Produto(TxCodigo.Text, int.Parse(CbTipoPecas.Text.Remove(2)), _ConsultaSQL_DB.Consultar_CodigoFilial(CbFilial.Text));

            if(retorno.Equals(1))
            {
                throw new HttpException("PRODUTO REMOVIDO COM SUCESSO");
            }
            else
            {
                throw new HttpException("ERRO AO REMOVER O PRODUTO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtListar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String fullURL = "window.open('Consultas/ViwerProdutos.aspx', '_blank');";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "OPEN_WINDOW", fullURL, true);
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}