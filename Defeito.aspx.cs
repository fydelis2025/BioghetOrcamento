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

public partial class __Defeito : System.Web.UI.Page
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

    private Defeito _defeito;
    private void PadraoDefault()
    {
        try
        {
            CbTipo.Text = String.Empty;
            TxDescricao.Text = String.Empty;

            CbTipo.Items.Clear();
            List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

            for (int servico = 0; servico < _servico.Count; servico++)
            {
                CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
            }

            _defeito = null;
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
				MySqlConnection conn = new MySqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select TIPO, DESCRICAO from bioghet_defeito where DESCRICAO like '%" + TxDescricao.Text + "%' AND tipo = '" + CbTipo.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgDefeito.DataSource = dt;
                DgDefeito.DataBind();
				conn.Close();
            }
            else
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select TIPO, DESCRICAO from bioghet_defeito where tipo = '" + CbTipo.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgDefeito.DataSource = dt;
                DgDefeito.DataBind();
				conn.Close();
            }

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtIncluir_Click(object sender, ImageClickEventArgs e)
    {
       
    }

    protected void BtSalvar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            if (_defeito == null)
            {
                if (!String.IsNullOrWhiteSpace(TxDescricao.Text))
                {
                    _defeito = new Defeito();
                    _defeito.Descricao = TxDescricao.Text;
                    _defeito.Tipo = CbTipo.Text;

                    int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Defeito(_defeito);

                    if (retorno.Equals(1))
                    {
                        throw new HttpException("DEFEITO CRIADO COM SUCESSO");
                    }
                    else
                    {
                        throw new HttpException("ERRO AO CADASTRAR DEFEITO");
                    }
                }
            }
            if(CLSWEB_Parameter.AtualizaDefeito.Equals(true))
            {
                CLSWEB_Parameter.AtualizaDefeito = false;

                _defeito.Descricao = TxDescricao.Text;
                _defeito.Tipo = CbTipo.Text;

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_Defeito(_defeito);
                if (retorno.Equals(1))
                {
                    new HttpException("DEFEITO ATUALIZADO COM SUCESSO");
                }
                else
                {
                    throw new HttpException("ERRO AO ATUALIZAR DEFEITO");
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
            TxDescricao.Text = String.Empty;
            _defeito = null;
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
            int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_ExcluirSQL.ExcluirDefeito(CbTipo.Text, TxDescricao.Text);
            if(retorno.Equals(1))
            {
                DgDefeito.DataSource = null;
                
                SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
                conn.Open();
                SqlCommand comando = new SqlCommand("select TIPO, DESCRICAO from bioghet_defeito where DESCRICAO like '%" + TxDescricao.Text + "%' AND tipo = '" + CbTipo.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgDefeito.DataSource = dt;
                DgDefeito.DataBind();
                conn.Close();

                throw new HttpException("DEFEITO EXCLUIDO COM SUCESSO");
            }
            else
            {
                throw new HttpException("ERRO AO EXCLUIR O DEFEITO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgDefeito_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CLSWEB_Parameter.AtualizaDefeito = true;
            TxDescricao.Text = DgDefeito.SelectedRow.Cells[2].Text;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}