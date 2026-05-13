using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class __Bazar__ : System.Web.UI.Page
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

    private void PadraoDefault()
    {
        try
        {
            _bazar = null;
            TxValor.Text = "0,00";
            TxPartNumber.Text = String.Empty;
            TxSerie.Text = String.Empty;
            TxPrateleira.Text = "0";
            TxCaixa.Text = "0";
            TxCompartimento.Text = "0";
            TxQuantidade.Text = "0";
            TxDescricao.Text = String.Empty;
            CbTipo.Items.Clear();
            CbModelo.Text = String.Empty;
            TxObs.Text = String.Empty;

            List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

            for (int servico = 0; servico < _servico.Count; servico++)
            {
                CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }

    }

    private static Int32 codigoMarca = 0;
    private Bioghet_Bazar _bazar;
    protected void BtTipo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            List<Marca> _marca = _ConsultaSQL_DB.Listar_Marca(CbTipo.Text);

            CbMarca.Items.Clear();
            for (int m = 0; m < _marca.Count; m++)
            {
                CbMarca.Items.Add(_marca[m].Descricao.ToUpper());
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    [ScriptMethod]
    [WebMethod]
    public static List<String> GetCompletionList(String prefixText, int count)
    {

        return _ConsultaMysql_DB.Listar_StringDescricao(codigoMarca, prefixText);
    }
    protected void BtModelo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            CbModelo.Text = String.Empty;

            codigoMarca = _ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text);
            List<Modelo> _modelo = _ConsultaMysql_DB.Listar_Modelo(_ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text));

            //CbModelo.Items.Clear();

            //for (int i = 0; i < _modelo.Count; i++)
            //{
            //    CbModelo.Items.Add(_modelo[i].Descricao.ToUpper());
            //}
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtIncluir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            PadraoDefault();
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
            if (_bazar == null)
            {
                _bazar = new Bioghet_Bazar();
                _bazar.Tipo = CbTipo.Text;
                _bazar.Marca = CbMarca.Text;
                _bazar.Modelo = CbModelo.Text;
                _bazar.PartNumber = TxPartNumber.Text;
                _bazar.Serie = TxSerie.Text;
                _bazar.Status = CbStatus.Text;
                _bazar.Valor = Decimal.Parse(TxValor.Text);
                _bazar.Prateleira = int.Parse(TxPrateleira.Text);
                _bazar.Caixa = int.Parse(TxCaixa.Text);
                _bazar.Compartimento = int.Parse(TxCompartimento.Text);
                _bazar.Quantidade = int.Parse(TxQuantidade.Text);
                _bazar.OBS = TxObs.Text;
                _bazar.DataCriacao = DateTime.Now;
                _bazar.Descricao = TxDescricao.Text;

                if (!String.IsNullOrWhiteSpace(TxSerie.Text))
                {
                    int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Bazar(_bazar);

                    if (retorno.Equals(1))
                    {
                        throw new HttpException("BAZAR CRIADO COM SUCESSO");
                    }
                    else
                    {
                        throw new HttpException("ERRO NO CADASTRO DO BAZAR");
                    }
                }
                else
                {
                    _bazar = null;
                    throw new HttpException("NÚMERO DE SÉRIE OBRIGATORIO");
                }
            }
            else
            {
                _bazar.Tipo = CbTipo.Text;
                _bazar.Marca = CbMarca.Text;
                _bazar.Modelo = CbModelo.Text;
                _bazar.PartNumber = TxPartNumber.Text;
                _bazar.Serie = TxSerie.Text;
                _bazar.Status = CbStatus.Text;
                _bazar.Valor = Decimal.Parse(TxValor.Text);
                _bazar.Prateleira = int.Parse(TxPrateleira.Text);
                _bazar.Caixa = int.Parse(TxCaixa.Text);
                _bazar.Compartimento = int.Parse(TxCompartimento.Text);
                _bazar.Quantidade = int.Parse(TxQuantidade.Text);
                _bazar.OBS = TxObs.Text;
                _bazar.DataCriacao = DateTime.Now;
                _bazar.Descricao = TxDescricao.Text;

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Update_Bazar(_bazar);

                if (retorno.Equals(1))
                {
                    throw new HttpException("BAZAR ATUALIZADO COM SUCESSO");
                }
                else
                {
                    throw new Exception("ERRO AO ATUALIZAR O BAZAR");
                }
            }
        }
        catch(HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}