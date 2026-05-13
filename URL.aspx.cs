using Bioghet_Orcamento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class URL : System.Web.UI.Page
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

    private Url _url = null;
    private void PadraoDefault()
    {
        try
        {
            _url = null;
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
            TxNome.Text = String.Empty;
            TxDescricao.Text = String.Empty;
            _url = null;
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
            if (!String.IsNullOrWhiteSpace(TxNome.Text) && !String.IsNullOrWhiteSpace(TxDescricao.Text))
            {
                _url = new Url();
                _url.Nome = TxNome.Text;
                _url.Descricao = TxDescricao.Text;


                Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_URL(_url);

                throw new HttpException("URL CRIADA COM SUCESSO");

                TxNome.Text = String.Empty;
                TxDescricao.Text = String.Empty;


            }
            else
            {
                throw new Exception("INFORME OS DADOS CADASTRAIS");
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
            if (!String.IsNullOrWhiteSpace(TxNome.Text))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
                SqlCommand comando = new SqlCommand("select nome, descricao from bioghet_url where nome = '" + TxNome.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgURL.DataSource = dt;
                DgURL.DataBind();
				conn.Close();
            }
            else if (!String.IsNullOrWhiteSpace(TxDescricao.Text))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
                SqlCommand comando = new SqlCommand("select nome, descricao from bioghet_url where nome = " + TxNome.Text + " and descricao like '%" + TxDescricao.Text + "%' limit 50", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgURL.DataSource = dt;
                DgURL.DataBind();
				conn.Close();
            }
            else
            {
				MySqlConnection conn = new MySqlConnection(_Conect_BD.Conexao);
            	conn.Open();
                MySqlCommand comando = new MySqlCommand("select nome, descricao from bioghet_url", conn);
                MySqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgURL.DataSource = dt;
                DgURL.DataBind();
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
            int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_Excluir.Excluir_BioghetURL(TxNome.Text, TxDescricao.Text);

            if(retorno.Equals(1))
            {
                TxDescricao.Text = String.Empty;
                TxNome.Text = String.Empty;
                throw new HttpException("URL EXCLUÍDO COM SUCESSO");
            }
            else
            {
                throw new HttpException("ERRO AO EXCLUIR O URL");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgURL_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {
            TxNome.Text = DgURL.SelectedRow.Cells[1].Text;
            TxDescricao.Text = DgURL.SelectedRow.Cells[2].Text;

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtAcessar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String fullURL = "window.open('"+TxDescricao.Text+"', '_blank');";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "OPEN_WINDOW", fullURL, true);

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}