using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class TarifasOrcamento : System.Web.UI.Page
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


    Bioghet_Porcentagem _porcentagem;
    private void PadraoDefault()
    {
        try
        {
            CbTipo.Text = String.Empty;
            CbDefeito.Text = String.Empty;

            TxPorcentagem.Text = "0,00";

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

                SqlCommand comando = new SqlCommand("SELECT DESCRICAO, TIPO, PORCENTAGEM FROM bioghet_tarifasorcamento", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
                conn.Close();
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
            if (_porcentagem == null)
            {
                _porcentagem = new Bioghet_Orcamento.Classes.Bioghet_Porcentagem();

                _porcentagem.Tipo = CbTipo.Text;
                _porcentagem.Defeito = CbDefeito.Text;
                _porcentagem.Porcentagem = TxPorcentagem.Text;

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Porcentagem(_porcentagem);

                if (retorno.Equals(1))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + "MARGEM CADASTRADO COM SUCESSO" + "')", true);
                }
                else
                {
                    throw new HttpException("ERRO AO CADASTRAR");
                }
            }
            if (CLSWEB_Parameter.AtualizarTarifasOrcamento.Equals(true))
            {
                CLSWEB_Parameter.AtualizarTarifasOrcamento = false;

                _porcentagem.Tipo = CbTipo.Text;
                _porcentagem.Defeito = CbDefeito.Text;
                _porcentagem.Porcentagem = TxPorcentagem.Text;

                Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_Porcentagem(_porcentagem.Tipo, _porcentagem.Defeito, _porcentagem.Porcentagem);

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + "MARGEM ATUALIZADO COM SUCESSO" + "')", true);
            }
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
            _porcentagem = null;
            TxPorcentagem.Text = "0";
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
            Bioghet_Orcamento.CLSWeb.CLSWeb_ExcluirSQL.ExcluirPorcentagem(CbTipo.Text, CbDefeito.Text);

            throw new HttpException("TARIFA EXCLUIDO COM SUCESSO");
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgConsulta_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CLSWEB_Parameter.AtualizarTarifasOrcamento = true;
            TxPorcentagem.Text = DgConsulta.SelectedRow.Cells[3].Text;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}