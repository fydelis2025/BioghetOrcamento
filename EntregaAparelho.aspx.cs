using Bioghet_Orcamento.Classes;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EntregaAparelho : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (IsPostBack.Equals(false))
            {

                this.RptEntrega.LocalReport.EnableExternalImages = true;
                List<Bioghet_Orcamento.Bioghet_OS> OrdemdeServico = _ConsultaSQL_DB.Listar_OrcamentoRapido(1);
                
                //List<Bioghet_Orcamento.Orcamento> OrcamentoCliente = _ConsultaMysql_DB.Relatorio_Orcamento(CLSWEB_Parameter.Campo);
                RptEntrega.ProcessingMode = ProcessingMode.Local;
                RptEntrega.LocalReport.DataSources.Clear();
                RptEntrega.LocalReport.ReportPath = Server.MapPath("Relatorios/Report9.rdlc");
                ReportDataSource _ImpressaoOrcamento = new ReportDataSource("DataSet1", OrdemdeServico);
                _ImpressaoOrcamento.Value = OrdemdeServico;
                RptEntrega.LocalReport.DataSources.Add(_ImpressaoOrcamento);
                RptEntrega.LocalReport.Refresh();
                RptEntrega.ShowPrintButton = true;
                RptEntrega.Visible = true;


                }
            
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}