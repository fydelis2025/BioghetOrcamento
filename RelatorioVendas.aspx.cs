using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class RelatorioVendas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void BtBuscar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
             SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            conn.Open();

            if (ChCupom.Checked.Equals(true))
            {
                if (!String.IsNullOrWhiteSpace(TxBuscar.Text))
                {
                    SqlCommand comando = new SqlCommand("select p.DESCRICAO, p.CODIGOINTERNO AS CODIGO, p.CODIGOBARRA, p.SERIAL AS SERIE, p.LOTE, V.CUPOM, v.QUANTIDADE AS QUANT, p.PRECOVAREJO AS PRECO, v.TOTAL  from bioghet_produto p, bioghet_venda v where v.produto = p.codigointerno and v.cupom = " + TxBuscar.Text, conn);
                    SqlDataReader reader = comando.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    DgConsulta.DataSource = dt;
                    DgConsulta.DataBind();
                }
            }
            else if(ChPeriodo.Checked.Equals(true))
            {
                if (!String.IsNullOrWhiteSpace(TxPeriodoInicial.Text) && !String.IsNullOrWhiteSpace(TxPeriodoFinal.Text))
                {
                    SqlCommand comando = new SqlCommand("select p.DESCRICAO, p.CODIGOINTERNO AS CODIGO, p.CODIGOBARRA, p.SERIAL AS SERIE, p.LOTE, V.CUPOM, v.QUANTIDADE AS QUANT, p.PRECOVAREJO AS PRECO, v.TOTAL  from bioghet_produto p, bioghet_venda v where v.produto = p.codigointerno and v.datavenda between " + TxPeriodoInicial.Text + " AND " + TxPeriodoFinal.Text + "", conn);
                    SqlDataReader reader = comando.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    DgConsulta.DataSource = dt;
                    DgConsulta.DataBind();
                }
            }
            else
            {
                SqlCommand comando = new SqlCommand("select p.DESCRICAO, p.CODIGOINTERNO AS CODIGO, p.CODIGOBARRA, p.SERIAL AS SERIE, p.LOTE, V.CUPOM, v.QUANTIDADE AS QUANT, p.PRECOVAREJO AS PRECO, v.TOTAL  from bioghet_produto p, bioghet_venda v where v.produto = p.codigointerno", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgConsulta.DataSource = dt;
                DgConsulta.DataBind();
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

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private Decimal Total;
    protected void DgConsulta_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Total = Total + Decimal.Parse(DataBinder.Eval(e.Row.DataItem, "Total").ToString());
                TxTotal.Text = Total.ToString("#####0.00");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}