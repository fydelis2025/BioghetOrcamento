using Bioghet_Orcamento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class _TipoServico_ : System.Web.UI.Page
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

    TipoServico servico = null;
    private void PadraoDefault()
    {
        try
        {           
            TxDescricao.Text = String.Empty;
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
            if (!String.IsNullOrWhiteSpace(TxDescricao.Text))
            {
                if (servico == null)
                {
                    servico = new TipoServico();
                    servico.Descricao = TxDescricao.Text;

                    Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_TipoServico(servico);

                    SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
                	conn.Open();

					SqlCommand comando = new SqlCommand("select descricao from bioghet_tiposervico", conn);
					SqlDataReader reader = comando.ExecuteReader();
					DataTable dt = new DataTable();
					dt.Load(reader);
					DgTipoServico.DataSource = dt;
					DgTipoServico.DataBind();
					conn.Close();

					throw new HttpException("SERVIÇO CRIADO COM SUCESSO");

                }
                if(CLSWEB_Parameter.AtualizarTipoServico.Equals(true))
                {
                    CLSWEB_Parameter.AtualizarTipoServico = false;
                    servico.Descricao = TxDescricao.Text;

                    Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_TipoServico(TxDescricao.Text);

                    throw new HttpException("SERVIÇO ATUALIZADO COM SUCESSO");
                }
            }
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
            PadraoDefault();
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
            if (!String.IsNullOrWhiteSpace(TxDescricao.Text))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
                conn.Open();

                SqlCommand comando = new SqlCommand("select descricao from bioghet_tiposervico where descricao like '" + TxDescricao.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgTipoServico.DataSource = dt;
                DgTipoServico.DataBind();
                conn.Close();
            }
            else
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
                conn.Open();

                SqlCommand comando = new SqlCommand("select descricao from bioghet_tiposervico", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgTipoServico.DataSource = dt;
                DgTipoServico.DataBind();
                conn.Close();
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
            int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_Excluir.ExcluirTipoServico(TxDescricao.Text);

            if(retorno.Equals(1))
            {
                throw new HttpException("SERVIÇO EXCLUIDO COM SUCESSO");
            }
            else
            {
                throw new HttpException("ERRO AO EXCLUIR O SERVIÇO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgTipoServico_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CLSWEB_Parameter.AtualizarTipoServico = true;
            TxDescricao.Text = DgTipoServico.SelectedRow.Cells[1].Text;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}