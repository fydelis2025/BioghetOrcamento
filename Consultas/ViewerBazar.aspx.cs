using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class Consultas_ViewerBazar : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void BtBuscar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
			  

            if (ChDescricao.Checked.Equals(true))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
                SqlCommand comando = new SqlCommand("select modelo, partnumber, nserial, status, valor, prateleira, caixa, compartimento, descricao, quantidade from bioghet_bazar where descricao like '%" + TxBuscar.Text + "%' limit 50", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
				conn.Close();
            }
            else if (ChMarca.Checked.Equals(true))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
                SqlCommand comando = new SqlCommand("SELECT MODELO, DESCRICAO, PARTNUMBER AS NUMBER, NSERIAL AS SERIE, STATUS, VALOR, PRATELEIRA AS PRAT  , CAIXA, COMPARTIMENTO AS COMPART, QUANTIDADE AS QUANT FROM bioghet_bazar where marca = " + TxBuscar.Text, conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
				conn.Close();
            }
            else if (ChModelo.Checked.Equals(true))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("SELECT MODELO, DESCRICAO, PARTNUMBER AS NUMBER, NSERIAL AS SERIE, STATUS, VALOR, PRATELEIRA AS PRAT  , CAIXA, COMPARTIMENTO AS COMPART, QUANTIDADE AS QUANT FROM bioghet_bazar where modelo = " + TxBuscar.Text, conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
				conn.Close();
            }
            else if (ChPartNumber.Checked.Equals(true))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("SELECT MODELO, DESCRICAO, PARTNUMBER AS NUMBER, NSERIAL AS SERIE, STATUS, VALOR, PRATELEIRA AS PRAT  , CAIXA, COMPARTIMENTO AS COMPART, QUANTIDADE AS QUANT FROM bioghet_bazar where partnumber = " + TxBuscar.Text, conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
				conn.Close();
            }
            else if (ChSerie.Checked.Equals(true))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("SELECT MODELO, DESCRICAO, PARTNUMBER AS NUMBER, NSERIAL AS SERIE, STATUS, VALOR, PRATELEIRA AS PRAT  , CAIXA, COMPARTIMENTO AS COMPART, QUANTIDADE AS QUANT FROM bioghet_bazar where nserial = " + TxBuscar.Text, conn);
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
				
                SqlCommand comando = new SqlCommand("SELECT MODELO, DESCRICAO, PARTNUMBER AS NUMBER, NSERIAL AS SERIE, STATUS, VALOR, PRATELEIRA AS PRAT  , CAIXA, COMPARTIMENTO AS COMPART, QUANTIDADE AS QUANT FROM bioghet_bazar", conn);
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
}