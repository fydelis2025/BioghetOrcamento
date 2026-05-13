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

public partial class Usuario : System.Web.UI.Page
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

    private Bioghet_Orcamento.Login _logon;
    private void PadraoDefault()
    {
        try
        {
            TxNome.Text = String.Empty;
            TxUsuario.Text = String.Empty;
            TxSenha.Text = String.Empty;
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

    private String RazaoSocial;
    protected void BtSalvar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (_logon == null)
            {
                _logon = new Bioghet_Orcamento.Login();
                _logon.Nome = TxNome.Text;
                _logon.Usuario = TxUsuario.Text;
                _logon.Senha = Criptografia.Encripta(TxSenha.Text);
                _logon.Adm = ChAdministrador.Checked;
                _logon.Ativo = true;
                _logon.Bloqueado = ChBloqueado.Checked;
                _logon.Tentativa = 0;
                _logon.Filial = _ConsultaMysql_DB.Consultar_CodigoFilial(CbFilial.Text);


                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Usuario(_logon);

                if (retorno.Equals(1))
                {
                    throw new HttpException("USUARIO CRIADO COM SUCESSO");
                }
                else
                {
                    throw new HttpException("FALHA AO CRIAR O USUÁRIO");
                }
            }
            if(CLSWEB_Parameter.AtualizarUsuario.Equals(true))
            {
                CLSWEB_Parameter.AtualizarUsuario = false;

                _logon = new Bioghet_Orcamento.Login();
                _logon.Nome = TxNome.Text;
                _logon.Usuario = TxUsuario.Text;
                _logon.Senha = Criptografia.Encripta(TxSenha.Text);
                _logon.Adm = ChAdministrador.Checked;
                _logon.Ativo = true;
                _logon.Bloqueado = ChBloqueado.Checked;
                _logon.Tentativa = 0;
                _logon.Filial = _ConsultaSQL_DB.Consultar_CodigoFilial(RazaoSocial);

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_Usuario(_logon);

                if (retorno.Equals(1))
                {
                    throw new HttpException("USUARIO ATUALIZADO COM SUCESSO");
                }
                else
                {
                    throw new HttpException("FALHA AO ATUALIZAR O USUÁRIO");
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

            SqlCommand comando = new SqlCommand("SELECT NOME, USUARIO, SENHA, fc_filial_razaosocial(FILIAL) AS FILIAL, ATIVO from bioghet_login where ativo = true", conn);
            SqlDataReader reader = comando.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            DgUsuario.DataSource = dt;
            DgUsuario.DataBind();
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgUsuario_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            TxNome.Text = DgUsuario.SelectedRow.Cells[1].Text;
            TxUsuario.Text = DgUsuario.SelectedRow.Cells[2].Text;
            TxSenha.Text =  Criptografia.Descripto(DgUsuario.SelectedRow.Cells[3].Text);
            RazaoSocial = DgUsuario.SelectedRow.Cells[4].Text;
            ChAtivo.Checked = Boolean.Parse(DgUsuario.SelectedRow.Cells[5].Text);

            CLSWEB_Parameter.AtualizarUsuario = true;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}