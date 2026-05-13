using Bioghet_Orcamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using Bioghet_Orcamento;

public partial class Orcamento_Impressao : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (IsPostBack.Equals(false))
            {
                if (CLSWEB_Parameter.RptOrcamento.Equals(true))
                {
                    CLSWEB_Parameter.RptOrcamento = false;

                    this.RptImpressao.LocalReport.EnableExternalImages = true;
                    List<Bioghet_Orcamento.Orcamento> OrcamentoCliente = _ConsultaSQL_DB.Relatorio_Orcamento(CLSWEB_Parameter.Campo);
                    RptImpressao.ProcessingMode = ProcessingMode.Local;
                    RptImpressao.LocalReport.DataSources.Clear();
                    RptImpressao.LocalReport.ReportPath = Server.MapPath("~/Relatorios/Report2.rdlc");
                    ReportDataSource _ImpressaoOrcamento = new ReportDataSource("DataSet1", OrcamentoCliente);
                    _ImpressaoOrcamento.Value = OrcamentoCliente;
                    RptImpressao.LocalReport.DataSources.Add(_ImpressaoOrcamento);
                    RptImpressao.LocalReport.Refresh();
                    RptImpressao.ShowPrintButton = true;
                    RptImpressao.Visible = true;
                    RptImpressao.ShowToolBar = true;

                }
                else if (CLSWEB_Parameter.ImprimirRecibo.Equals(true))
                {
                    CLSWEB_Parameter.ImprimirRecibo = false;
                    Bioghet_Empresa _empresa = _ConsultaSQL_DB.Consultar_Filial(CLSWEB_Parameter.Codigo);


                    this.RptImpressao.LocalReport.ReportPath = Server.MapPath("~/Relatorios/ReciboOrcamento.rdlc");
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("RazaoSocial", _empresa.RazaoSocial));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("CNPJ", _empresa.CNPJ));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Telefone", _empresa.Telefone));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Endereco", _empresa.Endereco));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Valor", CLSWEB_Parameter.ValorRecibo.ToString()));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Nome", CLSWEB_Parameter.NomeRecibo));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("CPF", CLSWEB_Parameter.CPFRecibo));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("ValorExtenso", CLSWEB_Parameter.EscreverExtenso(CLSWEB_Parameter.ValorRecibo)));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Tipo", CLSWEB_Parameter.TipoRecibo));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Marca", CLSWEB_Parameter.MarcaRecibo));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Modelo", CLSWEB_Parameter.ModeloRecibo));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Defeito", CLSWEB_Parameter.DefeitoRecibo));
                    this.RptImpressao.LocalReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter("Garantia", CLSWEB_Parameter.GarantiaRecibo.ToString()));
                }
                else if (CLSWEB_Parameter.ModeloCadastrado.Equals(true))
                {
                    CLSWEB_Parameter.ModeloCadastrado = false;

                    List<Modelo> _Aparelho = _ConsultaSQL_DB.Listar_ModeloImpressao(CLSWEB_Parameter.__TipoPeca__, CLSWEB_Parameter.MarcaRecibo, CLSWEB_Parameter.Descricao);

                    this.RptImpressao.LocalReport.EnableExternalImages = true;

                    RptImpressao.ProcessingMode = ProcessingMode.Local;
                    RptImpressao.LocalReport.DataSources.Clear();
                    RptImpressao.LocalReport.ReportPath = Server.MapPath("~/Relatorios/RptAparelho.rdlc");
                    ReportDataSource _ImpressaoOrcamento = new ReportDataSource("DataSet1", _Aparelho);
                    _ImpressaoOrcamento.Value = _Aparelho;
                    RptImpressao.LocalReport.DataSources.Add(_ImpressaoOrcamento);
                    RptImpressao.LocalReport.Refresh();
                    RptImpressao.ShowPrintButton = true;
                    RptImpressao.Visible = true;
                    RptImpressao.ShowToolBar = true;

                }
                else if (CLSWEB_Parameter.Margens.Equals(true))
                {
                    CLSWEB_Parameter.Margens = false;

                    List<Bioghet_Margens> _Aparelho = _ConsultaSQL_DB.Listar_Margens(CLSWEB_Parameter.__Tipo__);
                    this.RptImpressao.LocalReport.EnableExternalImages = true;

                    RptImpressao.ProcessingMode = ProcessingMode.Local;
                    RptImpressao.LocalReport.DataSources.Clear();
                    RptImpressao.LocalReport.ReportPath = Server.MapPath("~/Relatorios/RptMargens.rdlc");
                    ReportDataSource _ImpressaoOrcamento = new ReportDataSource("DataSet1", _Aparelho);
                    _ImpressaoOrcamento.Value = _Aparelho;
                    RptImpressao.LocalReport.DataSources.Add(_ImpressaoOrcamento);
                    RptImpressao.LocalReport.Refresh();
                    RptImpressao.ShowPrintButton = true;
                    RptImpressao.Visible = true;
                    RptImpressao.ShowToolBar = true;
                }
                else if (CLSWEB_Parameter.RelatorioOrcamento.Equals(true))
                {
                    CLSWEB_Parameter.RelatorioOrcamento = false;
                    List<MaoObra> _Aparelho = _ConsultaSQL_DB.Listar_MaoObraDigitado(CLSWEB_Parameter.TipoRecibo, CLSWEB_Parameter.MarcaRecibo, CLSWEB_Parameter.ModeloRecibo);
                    this.RptImpressao.LocalReport.EnableExternalImages = true;

                    RptImpressao.ProcessingMode = ProcessingMode.Local;
                    RptImpressao.LocalReport.DataSources.Clear();
                    RptImpressao.LocalReport.ReportPath = Server.MapPath("~/Relatorios/RptCadOrcamento.rdlc");
                    ReportDataSource _ImpressaoOrcamento = new ReportDataSource("DataSet1", _Aparelho);
                    _ImpressaoOrcamento.Value = _Aparelho;
                    RptImpressao.LocalReport.DataSources.Add(_ImpressaoOrcamento);
                    RptImpressao.LocalReport.Refresh();
                    RptImpressao.ShowPrintButton = true;
                    RptImpressao.Visible = true;
                    RptImpressao.ShowToolBar = true;
                }
                else
                {
                    throw new HttpException("NÃO FOI POSSÍVEL GERAR O RELATÓRIO");
                }
            }
        }
        catch(HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}