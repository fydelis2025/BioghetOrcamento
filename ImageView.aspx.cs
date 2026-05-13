using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;

public partial class ImageView : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack.Equals(false))
        {
            if (!String.IsNullOrWhiteSpace(CLSWEB_Parameter.URLImage))
            {
                PImage.ImageUrl = CLSWEB_Parameter.URLImage;
                TxTexto.Text = _ConsultaSQL_DB.Consultar_Memo_Modelo(CLSWEB_Parameter.Descricao);
            }
            else
            {
                PImage.ImageUrl = "~/arquivos/img/sem-imagem.gif";
            }
        }
    }

    protected void BtSalvar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Update_Memo_Modelo(CLSWEB_Parameter.Descricao, TxTexto.Text);

            if (retorno.Equals(1))
            {
                throw new HttpException("TEXTO ATUALIZADO COM SUCESSO");
            }
            else
            {
                throw new HttpException("ERRO AO ATUALIZAR O CAMPO MEMO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}