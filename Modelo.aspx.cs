using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System.Data;
using System.Data.SqlClient;

public partial class __Modelo__ : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsPostBack.Equals(false))
            {
                PadraoDefault();
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtURL_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (!String.IsNullOrWhiteSpace(TxURL.Text))
            {
                PImage.ImageUrl = TxURL.Text;
            }
            else
            {
                throw new HttpException("CAMPO URL NÃO PODE SER NULO");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private System.Drawing.Image ConvertByteToImage(byte[] __bp)
    {
        if (__bp != null)
        {
            try
            {
                MemoryStream Stream = new MemoryStream();
                Stream.Write(__bp, 0, __bp.Length);
                Stream.Position = 0;
                __bp = System.Text.UnicodeEncoding.Convert(Encoding.Unicode, Encoding.Default, __bp);
                System.Drawing.Image img = System.Drawing.Image.FromStream(Stream);
                return img;
            }
            catch
            {
                return null;
            }

        }
        else return null;
    }
    private void PadraoDefault()
    {
        try
        {
            TxBR.Text = "BR";
            TxURL.Text = String.Empty;
            TxAno.Text = DateTime.Now.Year.ToString();
            TxNovo.Text = "0,00";
            TxAparelho.Text = "0,00";
            TxMargem.Text = "10";
            TxURL1.Text = String.Empty;
            CLSWEB_Parameter.AtualizarModelo = false;

            PImage.ImageUrl = "/arquivos/img/sem - imagem.gif";

            CbTipo.Items.Clear();
            List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

            for (int servico = 0; servico < _servico.Count; servico++)
            {
                CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
            }

           
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtTipo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            List<Marca> _marca = _ConsultaSQL_DB.Listar_Marca(CbTipo.Text);

            CbMarca.Items.Clear();
            for (int m = 0; m < _marca.Count; m++)
            {
                CbMarca.Items.Add(_marca[m].Descricao.ToUpper());
            }

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtConsultar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int CodigoMarca = _ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text);

            if (!String.IsNullOrWhiteSpace(CbModelo.Text))
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select DESCRICAO, PAIS, URL, VALORNOVO, MARGEM, VALORUSADO from bioghet_modelo where marca = " + CodigoMarca + " and descricao like '%" + CbModelo.Text + "%' limit 50", conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgModelo.DataSource = dt;
                DgModelo.DataBind();
				conn.Close();
            }
            else
            {
				SqlConnection conn = new SqlConnection(_Conect_BD.Conexao);
            	conn.Open();
				
                SqlCommand comando = new SqlCommand("select descricao, pais, url, valornovo, margem, valorusado, mes from bioghet_modelo where marca = " + CodigoMarca, conn);
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                DgModelo.DataSource = dt;
                DgModelo.DataBind();
				conn.Close();
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    private Modelo _modelo;
    private static Int32 codigoMarca = 0;
    private Boolean retorno;
    private int ret;
    internal void Criar_Modelo()
    {
        try
        {
            if (CLSWEB_Parameter.AtualizarModelo.Equals(true))
            {
                CLSWEB_Parameter.AtualizarModelo = false;

                _modelo = new Modelo();
                codigoMarca = _ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text);
                _modelo.ID = _ConsultaSQL_DB.Consultar_IdModelo(CbModelo.Text);
                _modelo.Marca = codigoMarca;
                _modelo.Descricao = CbModelo.Text;
                _modelo.URL = TxURL.Text;
                _modelo.Pais = TxBR.Text;
                _modelo.Ano = int.Parse(TxAno.Text);
                _modelo.Novo = decimal.Parse(TxNovo.Text);
                _modelo.Usado = decimal.Parse(TxAparelho.Text);
                _modelo.Margem = decimal.Parse(TxMargem.Text);
                _modelo.URl1 = TxURL1.Text;
                _modelo.Mes = int.Parse(TxMesAno.Text);
                _modelo.Foto = null;

                PImage.ImageUrl = TxURL.Text;

                int retorno = Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.UpdateModelo(_modelo);

                if (retorno.Equals(1))
                {
                    PadraoDefault();
                    _modelo = null;
                    throw new HttpException("MODELO ATUALIZADO COM SUCESSO");
                }
                else
                {
                    throw new HttpException("Erro ao tentar atualizar a tabela");
                }

            }
            else
            {

                codigoMarca = _ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text);
                retorno = _ConsultaSQL_DB.get_modelo_Dpl(CbModelo.Text);

                if (_modelo == null)
                {
                    _modelo = new Modelo();

                    _modelo.Marca = codigoMarca;
                    _modelo.Descricao = CbModelo.Text;
                    _modelo.URL = TxURL.Text;
                    _modelo.Pais = TxBR.Text;
                    _modelo.Ano = int.Parse(TxAno.Text);
                    _modelo.Novo = decimal.Parse(TxNovo.Text);
                    _modelo.Usado = decimal.Parse(TxAparelho.Text);
                    _modelo.Margem = decimal.Parse(TxMargem.Text);
                    _modelo.URl1 = TxURL1.Text;
                    _modelo.Mes = int.Parse(TxMesAno.Text);
                    _modelo.Foto = null;


                    PImage.ImageUrl = TxURL.Text;

                    //Classes.Bioghet_Configuracao.retorno = Classes.Bioghet_Consultas.Consultar_DescricaoMarcas(Classes.Bioghet_Configuracao.CodigoMarca);

                    if (retorno.Equals(false))
                    {

                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Modelo(_modelo);
                        throw new HttpException("MODELO CRIADO COM SUCESSO");
                    }
                    else
                    {
                        throw new HttpException("MODELO JA CADASTRADO");
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtSalvar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (!String.IsNullOrWhiteSpace(CbTipo.Text) && (!String.IsNullOrWhiteSpace(CbMarca.Text) && (!String.IsNullOrWhiteSpace(CbModelo.Text))))
            {
                Criar_Modelo();
            }
            else
            {
                throw new HttpException("EXISTEM CAMPOS OBRIGATÓRIOS SEM SER PREENXIDOS FAVOR VERIFIQUE");
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtIncluir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            PadraoDefault();
            _modelo = null;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgModelo_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtCalcular_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            decimal novo = decimal.Parse(TxNovo.Text);
            decimal velho = decimal.Parse(TxAparelho.Text);

            decimal soma = decimal.Multiply(novo, decimal.Parse(TxMargem.Text)) / 100;

            decimal subtract = decimal.Subtract(novo, soma);

            TxAparelho.Text = subtract.ToString("#####0.00");

            TxMesAno.Focus();
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void DgModelo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //Page.Controls.Add(new LiteralControl("Confirm()"));

            CLSWEB_Parameter.AtualizarModelo = true;
            CLSWEB_Parameter.CodigoMarca = _ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text);

            _modelo = _ConsultaSQL_DB.Consultar_Modelo(DgModelo.SelectedRow.Cells[1].Text, CLSWEB_Parameter.CodigoMarca);

            if (_modelo != null)
            {
                CbMarca.Text = _ConsultaSQL_DB.Consultar_DescricaoMarca(CLSWEB_Parameter.CodigoMarca);
                CbModelo.Text = _modelo.Descricao;
                TxBR.Text = _modelo.Pais;
                TxURL.Text = _modelo.URL;
                TxAno.Text = _modelo.Ano.ToString();
                TxNovo.Text = _modelo.Novo.ToString();
                TxAparelho.Text = _modelo.Usado.ToString();
                TxMargem.Text = _modelo.Margem.ToString();
                TxURL1.Text = _modelo.URl1;
                PImage.ImageUrl = TxURL.Text;
            }

        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }

    protected void BtExcluir_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            
            int retorno = _ConsultaSQL_DB.Consultar_IdModelo(CbModelo.Text);
            Bioghet_Orcamento.CLSWeb.CLSWeb_ExcluirSQL.ExcluirModelo(retorno);

            throw new HttpException("MODELO EXCLUIDO COM SUCESSO");
            
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
        finally
        {
            PadraoDefault();

            DgModelo.DataSource = null;
        }
    }

    protected void BtOrcamento_Click(object sender, ImageClickEventArgs e)
    {
        String fullURL = "window.open('CadOarcamento.aspx', '_blank');";
        ScriptManager.RegisterStartupScript(this, typeof(Page), "OPEN_WINDOW", fullURL, true);

    }

    protected void PImage_Click(object sender, ImageClickEventArgs e)
    {
        CLSWEB_Parameter.URLImage = TxURL.Text;
        CLSWEB_Parameter.Descricao = CbModelo.Text;
        
        String fullURL = "window.open('ImageView.aspx', '_blank', 'height=1024,width=1024');";
        ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
    }

    protected void BtLink_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String fullURL = "window.open('"+TxURL.Text+"', '_blank', 'height=1024,width=768');";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "OPEN_WINDOW", fullURL, true);
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
        }
    }
}