using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bioghet_Orcamento;
using Bioghet_Orcamento.CLSWeb;

public partial class Email : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
    
    }

    protected void BtEnviar_Click(object sender, EventArgs e)
    {
        try
        {
            if(!String.IsNullOrWhiteSpace(TxEmail.Text))
            {
                EnviarEmail _email = new EnviarEmail();
                _email.EmailEnviado(TxEmail.Text, TxAssunto.Text, TxMensagem.Text, Upload.FileName);
            }
            else
            {
                throw new HttpException("FAVOR INFORMAR SEU EMAIL");
            }

        }
        catch(HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}