using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bioghet_Orcamento.Classes;

public partial class Recibo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsPostBack.Equals(false))
            {
                //PadraoDefault();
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
           // RptRecibo.Visible = false;
            TxNome.Text = String.Empty;
            TxCPF.Text = String.Empty;
            TxValor.Text = "0,00";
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
           // RptRecibo.Visible = true;

            Bioghet_Empresa _empresa = _ConsultaMysql_DB.Consultar_Filial(CLSWEB_Parameter.CodigoFilial);

            if (_empresa != null)
            {
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("RazaoSocial", _empresa.RazaoSocial));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Telefone", _empresa.Telefone));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Endereco", _empresa.Endereco));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Valor", TxValor.Text));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Nome", TxNome.Text));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Cpf", TxCPF.Text));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("ValorExtenso", CLSWEB_Parameter.EscreverExtenso (Decimal.Parse(TxValor.Text))));
                this.RptRecibo.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Descricao", TxDescricao.Text));
            }

            //PadraoDefault();
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}