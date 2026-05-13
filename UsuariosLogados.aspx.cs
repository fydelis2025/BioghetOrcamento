using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class UsuariosLogados : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            conn.Open();
            SqlCommand comando = new SqlCommand("select PC, IP, ATIVO, LATITUDE, LONGITUDE from bioghet_log", conn);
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

    protected void BtBuscar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            conn.Open();
            SqlCommand comando = new SqlCommand("select PC, IP, ATIVO, LATITUDE, LONGITUDE from bioghet_log", conn);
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
}