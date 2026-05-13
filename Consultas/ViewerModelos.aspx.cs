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

public partial class Consultas_ViewerModelos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsPostBack.Equals(false))
            {
                CbTipo.Items.Clear();
                List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

                for (int servico = 0; servico < _servico.Count; servico++)
                {
                    CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtBuscar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            
            if (String.IsNullOrWhiteSpace(TxDescricao.Text))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("SELECT M.TIPO AS TIPO, M.DESCRICAO AS MARCA, MODEL.DESCRICAO AS DESCRICAO, MODEL.VALORNOVO AS VALORNOVO, MODEL.MARGEM AS MARGEM, MODEL.VALORUSADO AS VALORUSADO FROM BIOGHET_MODELO MODEL, BIOGHET_MARCA M WHERE M.CODIGO = MODEL.MARCA AND M.tipo = '" + CbTipo.Text + "' and M.DESCRICAO = '" + CbMarca.Text + "'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
				conn.Close();
            }
            else
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("SELECT M.TIPO AS TIPO, M.DESCRICAO AS MARCA, MODEL.DESCRICAO AS DESCRICAO, MODEL.VALORNOVO AS VALORNOVO, MODEL.MARGEM AS MARGEM, MODEL.VALORUSADO AS VALORUSADO FROM BIOGHET_MODELO MODEL, BIOGHET_MARCA M WHERE M.CODIGO = MODEL.MARCA AND M.tipo = '" + CbTipo.Text + "' and M.DESCRICAO = '" + CbMarca.Text + "' and descricao like '%" + TxDescricao.Text + "%'", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
				conn.Close();
            }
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
           CLSWEB_Parameter.ModeloCadastrado = true;

            CLSWEB_Parameter.MarcaRecibo = CbMarca.Text;
            CLSWEB_Parameter.__TipoPeca__ = CbTipo.Text;

            if (!String.IsNullOrWhiteSpace(TxDescricao.Text))
                CLSWEB_Parameter.Descricao = TxDescricao.Text;

            String fullURL = "window.open('../Impressao.aspx', '_blank', 'height=650,width=800');";
            ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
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
}