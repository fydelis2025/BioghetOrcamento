using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class BioMargem : System.Web.UI.Page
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
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    Bioghet_Margens _margem;
    private void PadraoDefault()
    {
        try
        {
            CbTipo.Items.Clear();
            List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

            for (int servico = 0; servico < _servico.Count; servico++)
            {
                CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
            }

            CbDefeito.Items.Clear();

            List<Defeito> _Listardef = _ConsultaSQL_DB.Listar_Defeito(CbTipo.Text);

            for (int r = 0; r < _Listardef.Count; r++)
            {
                CbDefeito.Items.Add(_Listardef[r].Descricao);
            }

            CbTipoPecas.Items.Clear();

           
            TxPeca.Text = String.Empty;
            TxMo.Text = String.Empty;

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtNovo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            _margem = null;
            CLSWEB_Parameter.AtualizarMargem = false;
            TxPeca.Text = "0,00";
            TxMo.Text = "0,00";
            TxPeca.Focus();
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
            if(CLSWEB_Parameter.AtualizarMargem == true)
            {
                CLSWEB_Parameter.AtualizarMargem = false;

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Update_MargemPecas(decimal.Parse(TxPeca.Text), decimal.Parse(TxMo.Text), CbDefeito.Text, CbTipo.Text, Int32.Parse(CbTipoPecas.Text.Remove(2)));

                if (retorno.Equals(1))
                {
                    throw new HttpException("MARGENS ATUALIZADA COM SUCESSO");
                }
                else
                {
                    throw new HttpException("ERRO AO ATUALIZAR A MARGEM DO DEFEITO " + CbDefeito.Text);
                }
            }
            else
            {
                _margem = new Bioghet_Orcamento.Classes.Bioghet_Margens();

                _margem.TipoPecas = int.Parse(CbTipoPecas.Text.Remove(2));
                _margem.CodigoDefeito = _ConsultaSQL_DB.Consultar_CodigoDefeito(CbTipo.Text, CbDefeito.Text);
                _margem.Peca = decimal.Parse(TxPeca.Text);
                _margem.MO = decimal.Parse(TxMo.Text);

                int existe = _ConsultaSQL_DB.Consultar_CodigoMargem(int.Parse(CbTipoPecas.Text.Remove(2)), CbTipo.Text, CbDefeito.Text);

                if (existe.Equals(0))
                {
                    int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Margens(_margem);

                    if (retorno.Equals(1))
                    {
                        throw new HttpException("MARGEM CRIADO COM SUCESSO ");
                    }
                    else
                    {
                        throw new HttpException("ERRO AO CRIAR A MARGEM ");
                    }
                }
                else
                {
                    throw new HttpException("MARGEM JA CADASTRADA");
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtConsultar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            conn.Open();
            SqlCommand comando = new SqlCommand("SELECT fc_descricao_tipopeca(TIPOPECA) AS PECA, fc_codigodefeito(CODIGODEFEITO) as DEFEITO, MARGEMPECA, MARGEMMO FROM BIOGHET_MARGENS WHERE CODIGODEFEITO = fc_descricao_defeito('" + CbTipo.Text + "','" + CbDefeito.Text + "')", conn);
            SqlDataReader reader = comando.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            DgMargem.DataSource = dt;
            DgMargem.DataBind();
			conn.Close();

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtTipo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            CbTipoPecas.Items.Clear();

            List<Bioghet_TipoPecas> _TipoPecas = _ConsultaSQL_DB.Listar_TipoPeca(_ConsultaSQL_DB.Consultar_IDTipoServico(CbTipo.Text));

            for (int TipoPecas = 0; TipoPecas < _TipoPecas.Count; TipoPecas++)
            {
                CbTipoPecas.Items.Add(_TipoPecas[TipoPecas].ID.ToString() + " - " + _TipoPecas[TipoPecas].Descricao.ToUpper());
            }

            CbDefeito.Items.Clear();

            List<Defeito> _Listardef = _ConsultaSQL_DB.Listar_Defeito(CbTipo.Text);

            for (int r = 0; r < _Listardef.Count; r++)
            {
                CbDefeito.Items.Add(_Listardef[r].Descricao);
            }

            SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            conn.Open();
            SqlCommand comando = new SqlCommand("SELECT fc_descricao_tipopeca(TIPOPECA) AS PECA, fc_codigodefeito(CODIGODEFEITO) as DEFEITO, MARGEMPECA, MARGEMMO FROM BIOGHET_MARGENS WHERE CODIGODEFEITO = fc_descricao_defeito('" + CbTipo.Text + "','" + CbDefeito.Text + "')", conn);
            SqlDataReader reader = comando.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            DgMargem.DataSource = dt;
            DgMargem.DataBind();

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
            int CodigoMargem = _ConsultaSQL_DB.Consultar_ID_Margens(CLSWEB_Parameter.Defeito, CbTipo.Text, CLSWEB_Parameter.__TipoPeca__);

            if (!CodigoMargem.Equals(0))
            {
               int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_ExcluirSQL.ExcluirMargens(CodigoMargem);
                if(retorno.Equals(1))
                {
                    throw new HttpException("MARGEM DELETADO COM SUCESSO");
                }
                else
                {
                    throw new HttpException("ERRO AO DELETAR A MARGEM");
                }
            }
            else
            {
                throw new HttpException("MARGEM NÃO ENCONTRADA");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgMargem_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CLSWEB_Parameter.AtualizarMargem = true;
            TxPeca.Text = DgMargem.SelectedRow.Cells[3].Text;
            TxMo.Text = DgMargem.SelectedRow.Cells[4].Text;
            CLSWEB_Parameter.Defeito = DgMargem.SelectedRow.Cells[2].Text;
            CLSWEB_Parameter.__TipoPeca__ = DgMargem.SelectedRow.Cells[1].Text;

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtImprimir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            CLSWEB_Parameter.Margens = true;

            CLSWEB_Parameter.__Tipo__ = CbTipo.Text;

            String fullURL = "window.open('Impressao.aspx', '_blank', 'height=650,width=800');";
            ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private int Sucess;
    private Boolean FinalizarAjuste;
    protected void BtCalcular_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AplicarAjuste();

            if(FinalizarAjuste.Equals(true))
            {
                throw new HttpException("TODOS OS AJUSTES FORAM APLICADOS");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private void AplicarAjuste()
    {
        try
        {
            List<Bioghet_AplicarOrcamento> _aplOrcamento = _ConsultaSQL_DB.Listar_ValoresOrcamentoGeral(CbTipo.Text, int.Parse(CbTipoPecas.Text.Remove(2)),CbDefeito.Text);

            for (int retval = 0; retval < _aplOrcamento.Count; retval++)
            {
                Decimal CalculaValor = Decimal.Multiply(_aplOrcamento[retval].ValorUsado, Decimal.Parse(TxPeca.Text)) / 100;
                //Decimal Soma = Decimal.Add(_aplOrcamento[retval].Valor, CalculaValor);

                Decimal CalculaMO = Decimal.Multiply(_aplOrcamento[retval].ValorUsado, Decimal.Parse(TxMo.Text)) / 100;
                //Decimal SomaMO = Decimal.Add(_aplOrcamento[retval].ValorMO, CalculaMO);

                Decimal SomaTotal = Decimal.Add(CalculaValor, CalculaMO);

                Sucess = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Aplicar_ValoresOrcamento(CalculaValor, CalculaMO, SomaTotal, _aplOrcamento[retval].ID);
            }

            FinalizarAjuste = true;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}