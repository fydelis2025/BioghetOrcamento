using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Documentos_Documentos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
		if (Page.IsPostBack.Equals(false))
        {
            
        }
    }

    protected void Docs_SelectedNodeChanged(object sender, EventArgs e)
    {
        try
        {
           /* var _No_ = Docs.SelectedNode.Value;

            if (_No_.Equals("BIOGHET ORDEM-SERVICO"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/BIOGHET ORDEM-SERVICO.doc");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch(HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("DECLARAÇÃO DE VENDA DE APARELHO Notebook"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/DECLARAÇÃO DE VENDA DE APARELHO Notebook.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("DECLARAÇÃO DE VENDA DE APARELHO celular"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/DECLARAÇÃO DE VENDA DE APARELHO celular.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("DECLARAÇÃO DE VENDA DE AP-ELETRONICO"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/DECLARAÇÃO DE VENDA DE AP-ELETRONICO.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("DECLARAÇÃO DE VENDA DE COMPUTADOR"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/DECLARAÇÃO DE VENDA DE COMPUTADOR.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("DECLARAÇÃO DE VENDA DE TELEVISAO"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/DECLARAÇÃO DE VENDA DE TELEVISAO.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("ORCAMENTO TELECENTRO-2233"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/ORCAMENTO TELECENTRO-2233.doc");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("ORCAMENTO TELECENTRO-22333"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/ORCAMENTO TELECENTRO-22333.doc");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("ORCAMENTO TELECENTRO-JAPONES"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/ORCAMENTO TELECENTRO-JAPONES.doc");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("ORCAMENTO TELECENTRO-JAPONES1"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/ORCAMENTO TELECENTRO-JAPONES1.doc");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("ORCAMENTO-ANALISE-ELETRONICA"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/ORCAMENTO-ANALISE-ELETRONICA.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if (_No_.Equals("ORCAMENTO-TJ-EMPRESA"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/ORCAMENTO-TJ-EMPRESA.docx");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else if(_No_.Equals("EMPRESTIMO DE CELULAR"))
            {
                try
                {
                    String path = Server.MapPath("~/Documentos/EMPRESTIMO DE CELULAR.rtf");

                    Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.ApplicationClass();
                    object missing = System.Reflection.Missing.Value;
                    object p = path;
                    wordApp.Visible = true;
                    Microsoft.Office.Interop.Word.Document open = wordApp.Documents.Open(ref p, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                    open.Activate();
                    open.PrintPreview();
                }
                catch (HttpException ex)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
                }
            }
            else
            {
                throw new HttpException("ARQUIVO NÃO ENCONTRADO OU É INVÁLIDO");
            }*/
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}