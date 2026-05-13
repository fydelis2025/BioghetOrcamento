using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using IpPublicKnowledge;

public partial class _Logon_ : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
		if (Page.IsPostBack.Equals(false))
		{
        	PadraoDefault();
		}
    }

    private List<String> Lista = new List<String>();
    private BioLog _log;

    private void PadraoDefault()
    {
        try
        {          
            Lista = _ConsultaSQL_DB.Visualizar_Filiais();
            CbFilial.Items.Clear();
            for (int i = 0; i < Lista.Count; i++)
            {
                CbFilial.Items.Add(Lista[i].ToString());
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
    protected void BtLogar_Click(object sender, EventArgs e)
    {
        try
        {
            if (!String.IsNullOrWhiteSpace(TxUsername.Text) && !String.IsNullOrWhiteSpace(TxPassword.Text))
            {
                Bioghet_Orcamento.Login _logon = _ConsultaSQL_DB.Consultar_Login(TxUsername.Text, Criptografia.Encripta(TxPassword.Text));
                if (_logon != null)
                {
                    var ip = IPK.GetMyPublicIp();
                    var _ip = IPK.GetIpInfo(ip);

                    _log = new BioLog();
                    _log.Usuario = _logon.ID;
                    _log.Descricao = _logon.Usuario;
                    _log.DataCriacao = Convert.ToDateTime(DateTime.Now.ToString("dd-MM-yy"));
                    _log.IPLocal = Environment.UserName;
                    if (_ip != null)
                    {
                        _log.IP = _ip.IP.ToString();
                        _log.IPLocal = Environment.UserName;
                        _log.Cidade = _ip.city;
                        _log.UF = _ip.region;
                        _log.Pais = _ip.country;
                        _log.ISP = _ip.isp;
                        _log.Latitude = _ip.lat;
                        _log.Longetude = _ip.lon;
                        _log.Zona = _ip.timezone;
                        _log.AS = _ip.AS;
                        _log.Cep = _ip.zip;
                    }

                    Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Log(_log);
                    CLSWEB_Parameter.CodigoFilial = _ConsultaSQL_DB.Consultar_CodigoFilial(CbFilial.Text);
                    CLSWEB_Parameter.RazaoSocial = CbFilial.Text;

                    Response.Redirect("Sistema.aspx?session="+ Criptografia.Encripta(_logon.ID.ToString()));
                }
                else
                {
                    throw new HttpException("USUARIO OU SENHA INVÁLIDO");
                }
            }
            else
            {
                throw new HttpException("USUARIO OU SENHA INVÁLIDO");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}