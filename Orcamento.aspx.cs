using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Bioghet_Orcamento;
using Bioghet_Orcamento.Classes;
using System.Web.Services;
using System.Web.Script.Services;
using System.Data.SqlClient;
using System.Drawing.Printing;
using Realsoft_POS58;
using System.Net;
using HtmlAgilityPack;

namespace BIOGHET
{
    public partial class _Orcamento_ : System.Web.UI.Page
    {
        private Bioghet_Orcamento.Orcamento _OrcamentoCliente = null;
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

        private void PadraoDefault()
        {
            TxPOrig.Text = "0,00";
            TxPMO.Text = "0,00";
            TxTotalO.Text = "0,00";
            TxPLinhaP.Text = "0,00";
            TxPMOP.Text = "0,00";
            TxTotalP.Text = "0,00";
            TxPSL.Text = "0,00";
            TxSLMO.Text = "0,00";
            TxTotalSL.Text = "0,00";
            TxPGenerico.Text = "0,00";
            TxMOGenerico.Text = "0,00";
            TxTotalGenerico.Text = "0,00";
            TxEntrada.Text = "0,00";
            TxValorUsado.Text = "0,00";
            TxNovo.Text = "0,00";
            TxMargemPnovo.Text = "0,00";
            TxSenha.Text = "NT";
            TxMargemIndenizacao.Text = "80";
            TxIndenizacao.Text = "0,00";
            TxCompraUsado.Text = "0,00";
            TxMargemCompra.Text = "90";
            //TxParcelas.Text = "0";
            //TxJuros.Text = "0";

            DtPrazo.Text = DateTime.Now.AddDays(3).ToString("dd-MM-yy");
            TxHora.Text = DateTime.Now.ToString("HH:mm");

            CbTipo.Items.Clear();
            List<TipoServico> _servico = _ConsultaSQL_DB.Listar_TipoServico();

            for (int servico = 0; servico < _servico.Count; servico++)
            {
                CbTipo.Items.Add(_servico[servico].Descricao.ToUpper());
            }

            TxFuncionario.Items.Clear();
            List<Funcionario> func = _ConsultaSQL_DB.Listar_Funcionario();

            for (int i = 0; i < func.Count; i++)
            {
                TxFuncionario.Items.Add(func[i].Nome);
            }

            TxParcelas.Items.Clear();

            List<Bioghet_Tarifas> Listar_Tarifas = _ConsultaSQL_DB.Listar_Parcelas();

            for (int i = 0; i < Listar_Tarifas.Count; i++)
            {
                TxParcelas.Items.Add(Listar_Tarifas[i].Parcela.ToString());
            }
        }

        private void LimparCampos()
        {
            try
            {
                TxCliente.Text = String.Empty;
                TxCpf.Text = String.Empty;
                TxTelefone.Text = String.Empty;
                CbMarca.Text = String.Empty;
                CbModelo.Text = String.Empty;
                CbDefeito.Text = String.Empty;
                TxOriginal.Text = String.Empty;
                TxPrimeiraL.Text = String.Empty;
                TxSegundaL.Text = String.Empty;
                TxImei.Text = String.Empty;
                TxObs.Text = String.Empty;
                TxBateria.Text = String.Empty;
                TxSenha.Text = "NT";
                TxGenerico.Text = String.Empty;
                //TxPOrig.ResetText();
                //TxPMO.ResetText();
                //TxTotalO.ResetText();
                CbFornecedorO.Text = String.Empty;
                //TxPLinhaP.ResetText();
                //TxPMOP.ResetText();
                //TxTotalP.ResetText();
                CbPrimeiraL.Text = String.Empty;
                //TxPSL.ResetText();
                //TxSLMO.ResetText();
                //TxTotalSL.ResetText();
                CbSegundaL.Text = String.Empty;
                //TxPGenerico.ResetText();
                //TxMOGenerico.ResetText();
                //TxTotalGenerico.ResetText();
                TxPOrig.Text = "0,00";
                TxPMO.Text = "0,00";
                TxTotalO.Text = "0,00";
                TxPLinhaP.Text = "0,00";
                TxPMOP.Text = "0,00";
                TxTotalP.Text = "0,00";
                TxPSL.Text = "0,00";
                TxSLMO.Text = "0,00";
                TxTotalSL.Text = "0,00";
                TxPGenerico.Text = "0,00";
                TxMOGenerico.Text = "0,00";
                TxTotalGenerico.Text = "0,00";
                TxEntrada.Text = "0,00";
                TxValorUsado.Text = "0,00";
                TxNovo.Text = "0,00";
                TxMargemPnovo.Text = "0,00";
                TxSenha.Text = "NT";
                TxMargemIndenizacao.Text = "80";
                TxIndenizacao.Text = "0,00";
                TxCompraUsado.Text = "0,00";
                TxMargemCompra.Text = "90";
                TxParcelas.Text = "0";
                //TxJuros.Text = "0";
                CbFornecedorGenerico.Text = String.Empty;
                TxFuncionario.Text = String.Empty;
                Bioghet_Configuracao.Foto1 = string.Empty;
                Bioghet_Configuracao.Foto2 = string.Empty;
                Bioghet_Configuracao.Foto3 = string.Empty;
                DtPrazo.Text = DateTime.Now.AddDays(3).ToString("dd-MM-yy");
                TxHora.Text = DateTime.Now.ToString("HH:mm");
                CbPagamento.SelectedIndex = 1;
                //listView1.Visible = false;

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
                _OrcamentoCliente = null;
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
                if ((!String.IsNullOrWhiteSpace(CbMarca.Text) && (!String.IsNullOrWhiteSpace(CbModelo.Text) && (!String.IsNullOrWhiteSpace(CbTipo.Text)) && (!String.IsNullOrWhiteSpace(TxImei.Text)))))
                {
                    if (_OrcamentoCliente == null)
                    {
                        _OrcamentoCliente = new Bioghet_Orcamento.Orcamento();
                        _OrcamentoCliente.Nome = TxCliente.Text;
                        _OrcamentoCliente.CPF = TxCpf.Text;
                        _OrcamentoCliente.Telefone = TxTelefone.Text;
                        _OrcamentoCliente.Tipo = CbTipo.Text;
                        _OrcamentoCliente.Marca = CbMarca.Text;
                        _OrcamentoCliente.Modelo = CbModelo.Text;
                        _OrcamentoCliente.Imei = TxImei.Text;
                        _OrcamentoCliente.BAteria = TxBateria.Text;
                        _OrcamentoCliente.Senha = TxSenha.Text;
                        _OrcamentoCliente.Defeito = CbDefeito.Text;
                        _OrcamentoCliente.Original = TxOriginal.Text;
                        _OrcamentoCliente.PrecoOriginal = decimal.Parse(TxPOrig.Text);
                        _OrcamentoCliente.MOOriginal = decimal.Parse(TxPMO.Text);
                        _OrcamentoCliente.TotalOriginal = decimal.Parse(TxTotalO.Text);
                        _OrcamentoCliente.FornecedorOriginal = CbFornecedorO.Text;
                        _OrcamentoCliente.PrimeiraL = TxPrimeiraL.Text;
                        _OrcamentoCliente.PrecoPrimeiraL = decimal.Parse(TxPLinhaP.Text);
                        _OrcamentoCliente.MOPrimeiraL = decimal.Parse(TxPMOP.Text);
                        _OrcamentoCliente.TotalPrimeiraL = decimal.Parse(TxTotalP.Text);
                        _OrcamentoCliente.FornecedorPrimeiraL = CbPrimeiraL.Text;
                        _OrcamentoCliente.SegundaL = TxSegundaL.Text;
                        _OrcamentoCliente.PrecoSegundaL = decimal.Parse(TxPSL.Text);
                        _OrcamentoCliente.MOSegundaL = decimal.Parse(TxSLMO.Text);
                        _OrcamentoCliente.TotalSegundaL = decimal.Parse(TxTotalSL.Text);
                        _OrcamentoCliente.FornecedorSegundaL = CbSegundaL.Text;
                        _OrcamentoCliente.Generica = TxGenerico.Text;
                        _OrcamentoCliente.PrecoGenerica = decimal.Parse(TxPGenerico.Text);
                        _OrcamentoCliente.MOGenerica = decimal.Parse(TxMOGenerico.Text);
                        _OrcamentoCliente.TotalGenerica = decimal.Parse(TxTotalGenerico.Text);
                        _OrcamentoCliente.FornecedorGenerica = CbFornecedorGenerico.Text;
                        _OrcamentoCliente.OBS = TxObs.Text;
                        _OrcamentoCliente.Foto = String.Empty;
                        _OrcamentoCliente.Foto1 = String.Empty;
                        _OrcamentoCliente.Foto2 = String.Empty;
                        _OrcamentoCliente.AtivoOriginal = ChPrintOrig.Checked;
                        _OrcamentoCliente.AtivoPrimeiraL = ChPrintLinha1.Checked;
                        _OrcamentoCliente.AtivoSegundaL = ChPrintLinha2.Checked;
                        _OrcamentoCliente.AtivoGenerico = ChPrintGenerico.Checked;
                        _OrcamentoCliente.Prazo = DateTime.Parse(DtPrazo.Text);
                        _OrcamentoCliente.Hora = TxHora.Text;
                        _OrcamentoCliente.ValorEntrada = decimal.Parse(TxEntrada.Text);
                        _OrcamentoCliente.ValorUsado = decimal.Parse(TxValorUsado.Text);
                        _OrcamentoCliente.Funcionario = TxFuncionario.Text;
                        _OrcamentoCliente.ValorNovo = decimal.Parse(TxNovo.Text);
                        _OrcamentoCliente.ValorIndenizacao = decimal.Parse(TxIndenizacao.Text);
                        _OrcamentoCliente.ValorCompra = decimal.Parse(TxCompraUsado.Text);
                        _OrcamentoCliente.Status = LbStatus.Text;

                        if (ChPrintOrig.Checked.Equals(true))
                        {
                            _OrcamentoCliente.OriginalX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.OriginalX = "";
                        }

                        if (ChPrintLinha1.Checked.Equals(true))
                        {
                            _OrcamentoCliente.PrimeiraLX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.PrimeiraLX = "";
                        }

                        if (ChPrintLinha2.Checked.Equals(true))
                        {
                            _OrcamentoCliente.SegundaLX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.SegundaLX = "";
                        }

                        if (ChPrintGenerico.Checked.Equals(true))
                        {
                            _OrcamentoCliente.GenericoX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.GenericoX = "";
                        }

                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQLSQL.criar_orcamento(_OrcamentoCliente);

                        throw new HttpException("ORÇAMENTO GERADO COM SUCESSO");
                    }
                    else
                    {
                        _OrcamentoCliente.Nome = TxCliente.Text;
                        _OrcamentoCliente.CPF = TxCpf.Text;
                        _OrcamentoCliente.Telefone = TxTelefone.Text;
                        _OrcamentoCliente.Tipo = CbTipo.Text;
                        _OrcamentoCliente.Marca = CbMarca.Text;
                        _OrcamentoCliente.Modelo = CbModelo.Text;
                        _OrcamentoCliente.Imei = TxImei.Text;
                        _OrcamentoCliente.BAteria = TxBateria.Text;
                        _OrcamentoCliente.Senha = TxSenha.Text;
                        _OrcamentoCliente.Defeito = CbDefeito.Text;
                        _OrcamentoCliente.Original = TxOriginal.Text;
                        _OrcamentoCliente.PrecoOriginal = decimal.Parse(TxPOrig.Text);
                        _OrcamentoCliente.MOOriginal = decimal.Parse(TxPMO.Text);
                        _OrcamentoCliente.TotalOriginal = decimal.Parse(TxTotalO.Text);
                        _OrcamentoCliente.FornecedorOriginal = CbFornecedorO.Text;
                        _OrcamentoCliente.PrimeiraL = TxPrimeiraL.Text;
                        _OrcamentoCliente.PrecoPrimeiraL = decimal.Parse(TxPLinhaP.Text);
                        _OrcamentoCliente.MOPrimeiraL = decimal.Parse(TxPMOP.Text);
                        _OrcamentoCliente.TotalPrimeiraL = decimal.Parse(TxTotalP.Text);
                        _OrcamentoCliente.FornecedorPrimeiraL = CbPrimeiraL.Text;
                        _OrcamentoCliente.SegundaL = TxSegundaL.Text;
                        _OrcamentoCliente.PrecoSegundaL = decimal.Parse(TxPSL.Text);
                        _OrcamentoCliente.MOSegundaL = decimal.Parse(TxSLMO.Text);
                        _OrcamentoCliente.TotalSegundaL = decimal.Parse(TxTotalSL.Text);
                        _OrcamentoCliente.FornecedorSegundaL = CbSegundaL.Text;
                        _OrcamentoCliente.Generica = TxGenerico.Text;
                        _OrcamentoCliente.PrecoGenerica = decimal.Parse(TxPGenerico.Text);
                        _OrcamentoCliente.MOGenerica = decimal.Parse(TxMOGenerico.Text);
                        _OrcamentoCliente.TotalGenerica = decimal.Parse(TxTotalGenerico.Text);
                        _OrcamentoCliente.FornecedorGenerica = CbFornecedorGenerico.Text;
                        _OrcamentoCliente.OBS = TxObs.Text;
                        _OrcamentoCliente.Foto = String.Empty;
                        _OrcamentoCliente.Foto1 = String.Empty;
                        _OrcamentoCliente.Foto2 = String.Empty;
                        _OrcamentoCliente.AtivoOriginal = ChPrintOrig.Checked;
                        _OrcamentoCliente.AtivoPrimeiraL = ChPrintLinha1.Checked;
                        _OrcamentoCliente.AtivoSegundaL = ChPrintLinha2.Checked;
                        _OrcamentoCliente.AtivoGenerico = ChPrintGenerico.Checked;
                        _OrcamentoCliente.Prazo = DateTime.Parse(DtPrazo.Text);
                        _OrcamentoCliente.Hora = TxHora.Text;
                        _OrcamentoCliente.ValorEntrada = decimal.Parse(TxEntrada.Text);
                        _OrcamentoCliente.ValorUsado = decimal.Parse(TxValorUsado.Text);
                        _OrcamentoCliente.Funcionario = TxFuncionario.Text;
                        _OrcamentoCliente.ValorNovo = decimal.Parse(TxNovo.Text);
                        _OrcamentoCliente.ValorIndenizacao = decimal.Parse(TxIndenizacao.Text);
                        _OrcamentoCliente.ValorCompra = decimal.Parse(TxCompraUsado.Text);
                        _OrcamentoCliente.Status = LbStatus.Text;

                        if (ChPrintOrig.Checked.Equals(true))
                        {
                            _OrcamentoCliente.OriginalX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.OriginalX = "";
                        }

                        if (ChPrintLinha1.Checked.Equals(true))
                        {
                            _OrcamentoCliente.PrimeiraLX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.PrimeiraLX = "";
                        }

                        if (ChPrintLinha2.Checked.Equals(true))
                        {
                            _OrcamentoCliente.SegundaLX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.SegundaLX = "";
                        }

                        if (ChPrintGenerico.Checked.Equals(true))
                        {
                            _OrcamentoCliente.GenericoX = "X";
                        }
                        else
                        {
                            _OrcamentoCliente.GenericoX = "";
                        }

                        Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_orcamento(_OrcamentoCliente);

                        throw new HttpException("ORÇAMENTO ATUALIZADO COM SUCESSO");
                    }
                }
                else
                {
                    throw new HttpException("EXISTEM CAMPOS NULOS FAVOR VERIFICAR");
                }
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtConsultar_Click(object sender, ImageClickEventArgs e)
        {
            
        }

        protected void BtImprimir_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(TxImei.Text))
                {
                    CLSWEB_Parameter.RptOrcamento = true;
                    CLSWEB_Parameter.Campo = TxImei.Text;
                    Bioghet_Orcamento.CLSWeb.CLSWEB_UpdateSQL.Atualizar_Status(LbStatus.Text, TxImei.Text);
                    LbStatus.Text = Bioghet_Configuracao.Status.IMPRESSO.ToString();
                    //Bioghet_Orcamento.Classes. Bioghet_Configuracao.campo = TxImei.Text;
                    String fullURL = "window.open('Impressao.aspx', '_blank', 'height=650,width=800');";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);
                }
                else
                {
                    throw new HttpException("O CAMPO IMEI NÃO PODE SER NULO");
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

                CbDefeito.Items.Clear();

                List<Defeito> _Listardef = _ConsultaSQL_DB.Listar_Defeito(CbTipo.Text);

                for (int r = 0; r < _Listardef.Count; r++)
                {
                    CbDefeito.Items.Add(_Listardef[r].Descricao);
                }
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        public static Int32 codigoMarca = 0;
        protected void BtMarca_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                CbModelo.Text = String.Empty;

                codigoMarca = _ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text);
                List<Modelo> _modelo = _ConsultaSQL_DB.Listar_Modelo(_ConsultaSQL_DB.Consultar_IdMarca(CbMarca.Text, CbTipo.Text));

                //CbModelo.Items.Clear();

                //for (int i = 0; i < _modelo.Count; i++)
                //{
                //    CbModelo.Items.Add(_modelo[i].Descricao.ToUpper());
                //}
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtModelo_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtDefeito_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                P1.ImageUrl = "";
                P2.ImageUrl = "";
                P3.ImageUrl = "";
                P4.ImageUrl = "";

                List<MaoObra> obra = _ConsultaSQL_DB.Listar_MaoObraOrcamento(CbTipo.Text, CbMarca.Text, CbModelo.Text, CbDefeito.Text);

                if (obra != null)
                {
                    for (int i = 0; i < obra.Count; i++)
                    {
                        if (obra[i].TipoPecas.Equals(1))
                        {
                            TxOriginal.Text = obra[i].Peca;
                            TxPOrig.Text = obra[i].Valor.ToString("#####0.00");
                            TxPMO.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalO.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P1.Visible = true;
                                P1.ImageUrl = "~/arquivos/img/online32.png"; 
                            }
                            else
                            {
                                P1.ImageUrl = "~/arquivos/img/offline32.png";
                            }

                        }

                        else if (obra[i].TipoPecas.Equals(2))
                        {
                            TxPrimeiraL.Text = obra[i].Peca;
                            TxPLinhaP.Text = obra[i].Valor.ToString("#####0.00");
                            TxPMOP.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalP.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P2.Visible = true;
                                P2.ImageUrl = "~/arquivos/img/online32.png";
                            }
                            else
                            {
                                P2.ImageUrl = "~/arquivos/img/offline32.png";
                            }

                        }

                        else if (obra[i].TipoPecas.Equals(3))
                        {
                            TxSegundaL.Text = obra[i].Peca;
                            TxPSL.Text = obra[i].Valor.ToString("#####0.00");
                            TxSLMO.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalSL.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P3.Visible = true;
                                P3.ImageUrl = "~/arquivos/img/online32.png";
                            }
                            else
                            {
                                P3.ImageUrl = "~/arquivos/img/offline32.png";
                            }

                        }

                        else if (obra[i].TipoPecas.Equals(4))
                        {
                            TxGenerico.Text = obra[i].Peca;
                            TxPGenerico.Text = obra[i].Valor.ToString("#####0.00");
                            TxMOGenerico.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalGenerico.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P4.Visible = true;
                                P4.ImageUrl = "~/arquivos/img/online32.png";
                            }
                            else
                            {
                                P4.ImageUrl = "~/arquivos/img/offline32.png";
                            }

                        }
                        else if (obra[i].TipoPecas.Equals(5))
                        {
                            TxOriginal.Text = obra[i].Peca;
                            TxPOrig.Text = obra[i].Valor.ToString("#####0.00");
                            TxPMO.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalO.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P1.Visible = true;
                                P1.ImageUrl = "~/arquivos/img/online32.png";
                            }

                        }
                        else if (obra[i].TipoPecas.Equals(7))
                        {
                            TxPrimeiraL.Text = obra[i].Peca;
                            TxPLinhaP.Text = obra[i].Valor.ToString("#####0.00");
                            TxPMOP.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalP.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P2.Visible = true;
                                P2.ImageUrl = "~/arquivos/img/online32.png";
                            }
                            else
                            {
                                P2.ImageUrl = "~/arquivos/img/offline32.png";
                            }

                        }
                        else if (obra[i].TipoPecas.Equals(8))
                        {
                            TxSegundaL.Text = obra[i].Peca;
                            TxPSL.Text = obra[i].Valor.ToString("#####0.00");
                            TxSLMO.Text = obra[i].ValorMO.ToString("#####0.00");
                            TxTotalSL.Text = obra[i].Total.ToString("#####0.00");
                            TxNovo.Text = obra[i].PrecoNovo.ToString("#####0.00");
                            TxMargemPnovo.Text = obra[i].MargemPrecoNovo.ToString();
                            TxValorUsado.Text = obra[i].ValorAparelho.ToString("#####0.00");
                            if (obra[i].Opcao.Equals(true))
                            {
                                P3.Visible = true;
                                P3.ImageUrl = Server.MapPath("~/arquivos/img/online32.png");
                            }
                            else
                            {
                                P3.ImageUrl = "~/arquivos/img/offline32.png";
                            }

                        }
                        else
                        {
                            throw new Exception("DEFEITO NÃO ENCONTRADO OU NÃO CADASTRADO");
                        }
                    }

                    TxImei.Focus();
                }
                else
                {
                    throw new HttpException("ORÇAMENTO NÃO ENCONTRADO");
                }

            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        [ScriptMethod]
        [WebMethod]
        public static List<String> GetCompletionList(String prefixText, int count)
        {
            
            return _ConsultaSQL_DB.Listar_StringDescricao(codigoMarca, prefixText);
        }

     
        protected void CbModelo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //GetCompletionList(CbModelo.Text);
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
                if (CbPagamento.Text.Equals(CLSWEB_Parameter.FormaPagamento.DINHEIRO.ToString()))
                {

                    Parcelas _parcela = null;

                    DgParcela.Text = String.Empty;

                    if (ChPrintOrig.Checked.Equals(true))
                    {
                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 1);
                        var valorTotal = Convert.ToDecimal(TxTotalO.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = Decimal.Subtract(valorTotal, Valorjuros);
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "Original " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 1;

                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintLinha1.Checked.Equals(true))
                    {

                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 1);
                        var valorTotal = Convert.ToDecimal(TxTotalP.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = Decimal.Subtract(valorTotal, Valorjuros);
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "1ª Linha " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");

                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 2;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintLinha2.Checked.Equals(true))
                    {
                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 1);
                        var valorTotal = Convert.ToDecimal(TxTotalSL.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = Decimal.Subtract(valorTotal, Valorjuros);
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "2ª Linha " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 3;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintGenerico.Checked.Equals(true))
                    {
                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 1);
                        var valorTotal = Convert.ToDecimal(TxTotalSL.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = Decimal.Subtract(valorTotal, Valorjuros);
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "Generico " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 4;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    //BtGerar.Enabled = false;
                }
                else if (CbPagamento.Text.Equals(CLSWEB_Parameter.FormaPagamento.DEBITO.ToString()))
                {

                    Parcelas _parcela = null;

                    DgParcela.Text = String.Empty;

                    if (ChPrintOrig.Checked.Equals(true))
                    {
                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(1, 3);
                        var valorTotal = Convert.ToDecimal(TxTotalO.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "Original " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 1;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintLinha1.Checked.Equals(true))
                    {

                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(1, 3);
                        var valorTotal = Convert.ToDecimal(TxTotalP.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "1ª Linha " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");

                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 2;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintLinha2.Checked.Equals(true))
                    {
                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(1, 3);
                        var valorTotal = Convert.ToDecimal(TxTotalSL.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "2ª Linha " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 3;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }
                    if (ChPrintGenerico.Checked.Equals(true))
                    {
                        var parcela = 1;
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(1, 3);
                        var valorTotal = Convert.ToDecimal(TxTotalSL.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        parcela = 1;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "Generico " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = Decimal.Parse(TxParcelas.Text);
                        _parcela.Parcela = 1;
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 4;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    //BtGerar.Enabled = false;
                }
                else if(CbPagamento.Text.Equals(CLSWEB_Parameter.FormaPagamento.CREDITO.ToString()))
                {
                    Parcelas _parcela = null;

                    if (ChPrintOrig.Checked.Equals(true))
                    {
                        var parcela = Convert.ToInt32(TxParcelas.Text);
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 2);
                        var valorTotal = Convert.ToDecimal(TxTotalO.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "Original " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = juros;
                        _parcela.Parcela = int.Parse(TxParcelas.Text);
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 1;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintLinha1.Checked.Equals(true))
                    {

                        var parcela = Convert.ToInt32(TxParcelas.Text);
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 2);
                        var valorTotal = Convert.ToDecimal(TxTotalP.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "1ª Linha " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = juros;
                        _parcela.Parcela = int.Parse(TxParcelas.Text);
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 2;


                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }

                    if (ChPrintLinha2.Checked.Equals(true))
                    {
                        var parcela = Convert.ToInt32(TxParcelas.Text);
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 2);
                        var valorTotal = Convert.ToDecimal(TxTotalSL.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "2ª Linha " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = juros;
                        _parcela.Parcela = int.Parse(TxParcelas.Text);
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 3;

                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }
                    if (ChPrintGenerico.Checked.Equals(true))
                    {
                        var parcela = Convert.ToInt32(TxParcelas.Text);
                        var juros = _ConsultaSQL_DB.Consultar_TarifaPagamento(int.Parse(TxParcelas.Text), 2);
                        var valorTotal = Convert.ToDecimal(TxTotalSL.Text);
                        var vencimento = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                        var Valorjuros = valorTotal * juros / 100;
                        var Soma = valorTotal + Valorjuros;
                        var resultado = Soma / parcela;

                        for (var i = 0; i < 1; i++)
                        {
                            DgParcela.Text = "Generico " + parcela + " - " + vencimento.AddMonths(i + 1).ToString("dd/MM/yy") + " - " + resultado.ToString("#####0.00");
                        }

                        _parcela = new Parcelas();
                        _parcela.Imei = TxImei.Text;
                        _parcela.Juros = juros;
                        _parcela.Parcela = int.Parse(TxParcelas.Text);
                        _parcela.Valor = resultado;
                        _parcela.TipoPeca = 4;

                        Bioghet_Orcamento.CLSWeb.CLSWEB_InserirSQL.Criar_Parcelas(_parcela);

                    }
                }
                else
                {
                    TxParcelas.Focus();
                }
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtMargemCompra_Click(object sender, ImageClickEventArgs e)
        {
            try
            {

                decimal Usado = decimal.Parse(TxValorUsado.Text);

                decimal soma = decimal.Multiply(Usado, decimal.Parse(TxMargemCompra.Text)) / 100;

                decimal subtract = decimal.Subtract(Usado, soma);

                TxCompraUsado.Text = subtract.ToString("#####0.00");

                TxMargemIndenizacao.Focus();
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtMargemIndenizacao_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                decimal Usado = decimal.Parse(TxValorUsado.Text);

                decimal soma = decimal.Multiply(Usado, decimal.Parse(TxMargemIndenizacao.Text)) / 100;

                decimal subtract = decimal.Subtract(Usado, soma);

                TxIndenizacao.Text = subtract.ToString("#####0.00");

                CbPagamento.Focus();
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtConsultarImei_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                _OrcamentoCliente = _ConsultaSQL_DB.consultar_BioghetOS(TxImei.Text);

                if (_OrcamentoCliente != null)
                {
                    CbTipo.Text = _OrcamentoCliente.Tipo;
                    CbMarca.Text = _OrcamentoCliente.Marca;
                    CbModelo.Text = _OrcamentoCliente.Modelo;
                    TxBateria.Text = _OrcamentoCliente.BAteria;
                    TxSenha.Text = _OrcamentoCliente.Senha;
                    TxCliente.Text = _OrcamentoCliente.Nome;
                    TxCpf.Text = _OrcamentoCliente.CPF;
                    TxTelefone.Text = _OrcamentoCliente.Telefone;
                    TxEntrada.Text = _OrcamentoCliente.ValorEntrada.ToString("#####0.00");
                    CbDefeito.Text = _OrcamentoCliente.Defeito;
                    TxOriginal.Text = _OrcamentoCliente.Original;
                    TxPOrig.Text = _OrcamentoCliente.PrecoOriginal.ToString("#####0.00");
                    TxPMO.Text = _OrcamentoCliente.MOOriginal.ToString("#####0.00");
                    TxTotalO.Text = _OrcamentoCliente.TotalOriginal.ToString("#####0.00");
                    CbFornecedorO.Text = _OrcamentoCliente.FornecedorOriginal;
                    ChPrintOrig.Checked = _OrcamentoCliente.AtivoOriginal;
                    if (_OrcamentoCliente.AtivoOriginal.Equals(true))
                    {
                        P1.ImageUrl = "~/arquivos/img/online32.png";
                    }
                    TxPrimeiraL.Text = _OrcamentoCliente.PrimeiraL;
                    TxPLinhaP.Text = _OrcamentoCliente.PrecoPrimeiraL.ToString("#####0.00");
                    TxPMOP.Text = _OrcamentoCliente.MOPrimeiraL.ToString("#####0.00");
                    TxTotalP.Text = _OrcamentoCliente.TotalPrimeiraL.ToString("#####0.00");
                    CbPrimeiraL.Text = _OrcamentoCliente.FornecedorPrimeiraL;
                    ChPrintLinha1.Checked = _OrcamentoCliente.AtivoPrimeiraL;
                    if (_OrcamentoCliente.AtivoPrimeiraL.Equals(true))
                    {
                        P2.ImageUrl = "~/arquivos/img/online32.png";
                    }
                    TxSegundaL.Text = _OrcamentoCliente.SegundaL;
                    TxPSL.Text = _OrcamentoCliente.PrecoSegundaL.ToString("#####0.00");
                    TxSLMO.Text = _OrcamentoCliente.MOSegundaL.ToString("#####0.00");
                    TxTotalSL.Text = _OrcamentoCliente.TotalSegundaL.ToString("#####0.00");
                    CbSegundaL.Text = _OrcamentoCliente.FornecedorSegundaL;
                    ChPrintLinha2.Checked = _OrcamentoCliente.AtivoSegundaL;
                    if (_OrcamentoCliente.AtivoSegundaL.Equals(true))
                    {
                        P3.ImageUrl = "~/arquivos/img/online32.png";
                    }
                    TxGenerico.Text = _OrcamentoCliente.Generica;
                    TxPGenerico.Text = _OrcamentoCliente.PrecoGenerica.ToString("#####0.00");
                    TxMOGenerico.Text = _OrcamentoCliente.MOGenerica.ToString("#####0.00");
                    TxTotalGenerico.Text = _OrcamentoCliente.TotalGenerica.ToString("#####0.00");
                    CbFornecedorGenerico.Text = _OrcamentoCliente.FornecedorGenerica;
                    ChPrintGenerico.Checked = _OrcamentoCliente.AtivoGenerico;
                    if (_OrcamentoCliente.AtivoGenerico.Equals(true))
                    {
                        P4.ImageUrl = "~/arquivos/img/online32.png";
                    }
                    TxObs.Text = _OrcamentoCliente.OBS;
                    DtPrazo.Text = _OrcamentoCliente.Prazo.ToString();
                    TxHora.Text = _OrcamentoCliente.Hora;
                    TxValorUsado.Text = _OrcamentoCliente.ValorUsado.ToString("#####0.00");
                    TxFuncionario.Text = _OrcamentoCliente.Funcionario.ToUpper();
                    TxNovo.Text = _OrcamentoCliente.ValorNovo.ToString("#####0.00");
                    TxIndenizacao.Text = _OrcamentoCliente.ValorIndenizacao.ToString("#####0.00");
                    LbStatus.Text = _OrcamentoCliente.Status;

                    TxBateria.Focus();

                }
                else
                {
                    if (ChGerarImei.Checked.Equals(true))
                    {
                        Random gerarimei = new Random();
                        TxImei.Text = gerarimei.Next(999999999).ToString();
                        String texto = "OBSERVAÇÃO: NÃO TIVEMOS ACESSO AO IMEI DO APARELHO," + Environment.NewLine;
                        texto += "EM RAZÃO DISSO GERAMOS O IMEI FICTÍCIO PARA CADASTRAR O APARELHO." + Environment.NewLine;
                        texto += "INFORMAMOS QUE A DIFICULDADE DE ACESSO AO IMEI É DE RESPONSÁBILIDADE DO CLIENTE" + Environment.NewLine;

                        //PWebcam.SizeMode = PictureBoxSizeMode.Normal;

                        //PWebcam.Image = ConverterTexto.CriarImagemBitMap(texto, "Arial", 10);
                    }
                    else
                    {
                        String fullURL = "window.open('https://consultaaparelhoimpedido.com.br/public-web/home?cid=109057', '_blank', 'height=800,width=600');";
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "OPEN_WINDOW", fullURL, true);
                    }

                    TxBateria.Focus();
                }
                
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
            
        }

        protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
        {

        }

       
        protected void BtImprimirRede_Click(object sender, ImageClickEventArgs e)
        {
            try
            {

                CLSWEB_Parameter.Campo = TxImei.Text;

                if (CLSWEB_Parameter.Campo.Equals(String.Empty))
                {
                    throw new Exception("NÃO FOI POSSIVEL CARREGAR O RELATÓRIO FAVOR VERIFIQUE SE O ORÇAMENTO FOI GERADO");
                }
                else
                {

                   Realsoft_POS58.Printer_Pos58e pos = new Realsoft_POS58.Printer_Pos58e();

                    String Parametro = String.Empty;

                    Bioghet_Empresa _empresa = _ConsultaSQL_DB.Consultar_DadosFilial(1);

                    Parametro += "LOJA: ".PadLeft(15) + _empresa.RazaoSocial.PadLeft(5, ' ') + Environment.NewLine;
                    Parametro += "CNPJ: ".PadLeft(15, ' ') + _empresa.CNPJ.PadLeft(5, ' ') + Environment.NewLine;
                    Parametro += "TELEFONE: ".PadLeft(15) + _empresa.Telefone.PadLeft(5, ' ') + " / " + _empresa.Celular.PadLeft(5, ' ') + Environment.NewLine;
                    Parametro += "-------------------------------------" + Environment.NewLine;
                    Parametro += "Comprovante de entrega de aparelho " + Environment.NewLine;
                    Parametro += "Recibo de Comprovante".PadLeft(25, ' ') + Environment.NewLine;
                    Parametro += "------------------------------------------" + Environment.NewLine;
                    Parametro += "Dados do Cliente".PadLeft(25, ' ') + Environment.NewLine;
                    Parametro += "------------------------------------------" + Environment.NewLine;
                    Parametro += "Nome:" + TxCliente.Text + Environment.NewLine;
                    Parametro += "CPF" + TxCpf.Text + Environment.NewLine;
                    Parametro += "Telefone" + TxTelefone.Text + Environment.NewLine;
                    Parametro += "------------------------------------------" + Environment.NewLine;
                    Parametro += "Dados do Aparelho".PadLeft(25, ' ') + Environment.NewLine;
                    Parametro += "------------------------------------------" + Environment.NewLine;
                    Parametro += "Marca:" + CbMarca.Text + Environment.NewLine;
                    Parametro += "Modelo:" + CbModelo.Text + Environment.NewLine;
                    Parametro += "Nº Série:" + TxBateria.Text + Environment.NewLine;
                    Parametro += "Nº Imei:" + TxImei.Text + Environment.NewLine;
                    Parametro += "------------------------------------------" + Environment.NewLine;
                    Parametro += "Autorizo consertar o AP. por: " + TxEntrada.Text + Environment.NewLine;
                    Parametro += Environment.NewLine;
                    Parametro += "Salvador, Ba" + DateTime.Now.ToString("dd-MM-yy");
                    Parametro += Environment.NewLine;
                    Parametro += Environment.NewLine;
                    Parametro += Environment.NewLine;
                    Parametro += "------------------------------------------" + Environment.NewLine;

                    pos.charFontBText(CLSWEB_Parameter.NamePrinter);
                    pos.printText(CLSWEB_Parameter.NamePrinter, Parametro);
                }
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtConsultaParaguai_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                
                
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtConsultaMercadoLivre_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }


        protected void BtApagarOrcamento_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                int excluir = Bioghet_Orcamento.CLSWeb.CLSWeb_ExcluirSQL.Excluir_MaodeObra(CbTipo.Text, CbMarca.Text, CbModelo.Text);

                if (excluir.Equals(1))
                {
                    throw new HttpException("ERRO AO EXCLUIR TODOS OS REGISTROS");
                }
                else
                {
                    throw new HttpException("TODOS OS REGISTROS DO ORÇAMENTO FORAM EXCLUIDOS COM SUCESSO");
                }
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }



        protected void ChGerarImei_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }

        protected void BtPrintRecibo_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                CLSWEB_Parameter.ImprimirRecibo = true;

                CLSWEB_Parameter.TipoRecibo = CbTipo.Text;
                CLSWEB_Parameter.MarcaRecibo = CbMarca.Text;
                CLSWEB_Parameter.ModeloRecibo = CbModelo.Text;
                CLSWEB_Parameter.DefeitoRecibo = CbDefeito.Text;
                CLSWEB_Parameter.ValorRecibo = Decimal.Parse(TxEntrada.Text);
                CLSWEB_Parameter.NomeRecibo = TxCliente.Text;
                CLSWEB_Parameter.CPFRecibo = TxCpf.Text;
                CLSWEB_Parameter.GarantiaRecibo = 30;

                String fullURL = "window.open('Impressao.aspx', '_blank', 'height=650,width=800');";
                ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", fullURL, true);

            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Aviso", "alert('" + ex.Message + "')", true);
            }
        }
    }
}