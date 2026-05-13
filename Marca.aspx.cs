using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class __Marca__ : System.Web.UI.Page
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
            CbTipo.Text = String.Empty;
            TxDescricao.Text = String.Empty;

            CbTipo.Items.Clear();
            List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

            for (int servico = 0; servico < _servico.Count; servico++)
            {
                CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
            }

            _marca = null;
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
				
                SqlCommand comando = new SqlCommand("select TIPO, DESCRICAO from bioghet_marca where DESCRICAO like '%" + TxDescricao.Text + "%' AND tipo = '" + CbTipo.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgMarca.DataSource = dt;
                DgMarca.DataBind();
				conn.Close();
            }
            else
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select TIPO, DESCRICAO from bioghet_marca where tipo = '" + CbTipo.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgMarca.DataSource = dt;
                DgMarca.DataBind();
				conn.Close();
            }

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private Marca _marca;

    protected void BtIncluir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            TxDescricao.Text = String.Empty;

            _marca = null;

            Marca.SelectCommand = "";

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
            CLSWEB_Parameter.Retorno = _ConsultaSQL_DB.get_MARCA_Dpl(TxDescricao.Text, CbTipo.Text);

            if (_marca == null)
            {
                _marca = new Marca();

                _marca.Descricao = TxDescricao.Text;
                _marca.Tipo = CbTipo.Text;

                if (CLSWEB_Parameter.Retorno.Equals(false))
                {

                    Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Marca(_marca);

                    throw new HttpException("MODELO CRIADO COM SUCESSO");
                }
                else
                {
                    throw new HttpException("MODELO JA CADASTRADO");
                }
            }
            if(CLSWEB_Parameter.AtualizarMarca.Equals(true))
            {
                CLSWEB_Parameter.AtualizarMarca = false;

                _marca.ID = _ConsultaSQL_DB.Consultar_IdMarca(TxDescricao.Text, CbTipo.Text);

                _marca.Descricao = TxDescricao.Text;

                Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_Marca(_marca);

                throw new HttpException("MARCA ATUALIZADA COM SUCESSO");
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
            int codigo = _ConsultaSQL_DB.Consultar_IdMarca(TxDescricao.Text, CbTipo.Text);

            int retorno = Bioghet_Orcamento.CLSWeb.CLSWeb_ExcluirSQL.ExcluirMarca(codigo);

            if(retorno.Equals(1))
            {
                throw new HttpException("MARCA FOI DELETADO COM SUCESSO");
            }
            else
            {
                throw new HttpException("ERRO AO EXCLUIR A MARCA");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgMarca_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CLSWEB_Parameter.AtualizarMarca = true;
            TxDescricao.Text = DgMarca.SelectedRow.Cells[2].Text;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}