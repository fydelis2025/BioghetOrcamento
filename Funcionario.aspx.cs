using Bioghet_Orcamento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class __Funcionario__ : System.Web.UI.Page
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
    private void PadraoDefault()
    {
        try
        {
            _func = null;
            TxNome.Text = String.Empty;
            TxTelefone.Text = String.Empty;
            TxEmail.Text = String.Empty;
            TxCPF.Text = String.Empty;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }


    private Funcionario _func = null;
    protected void BtNovo_Click(object sender, ImageClickEventArgs e)
    {
        _func = null;
        TxNome.Text = String.Empty;
        TxTelefone.Text = String.Empty;
        TxEmail.Text = String.Empty;
        TxCPF.Text = String.Empty;
    }

    protected void BtConsultar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            if (!String.IsNullOrWhiteSpace(TxCPF.Text))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select NOME, CPF, TELEFONE, EMAIL from bioghet_funcionario where cpf = '" + TxCPF.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgFuncionario.DataSource = dt;
                DgFuncionario.DataBind();
				conn.Close();
            }
            else
            {
			    SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select NOME, CPF, TELEFONE, EMAIL from bioghet_funcionario", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgFuncionario.DataSource = dt;
                DgFuncionario.DataBind();
				conn.Close();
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
            if (_func == null)
            {
                _func = new Funcionario();

                _func.Nome = TxNome.Text;
                _func.Cpf = TxCPF.Text;
                _func.Telefone = TxTelefone.Text;
                _func.Email = TxEmail.Text;

                Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Funcionario(_func);

                throw new HttpException("FUNCIONARIO CRIADO COM SUCESSO");
            }
            else
            {
                _func.Nome = TxNome.Text;
                _func.Cpf = TxCPF.Text;
                _func.Telefone = TxTelefone.Text;
                _func.Email = TxEmail.Text;


                Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_Funcionario(_func);

                throw new HttpException("FUNCIONARIO ATUALIZADO COM SUCESSO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}