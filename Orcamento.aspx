<%@ Page Language="C#" Title="ORÇAMENTO PARA O CLIENTE" AutoEventWireup="true" CodeFile="~/Orcamento.aspx.cs" Inherits="BIOGHET._Orcamento_" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
        <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>ORÇAMENTO PARA O CLIENTE</h2>
                </div>
            </div>
            <hr />
             <div class="row">
                <div class="col-lg-12">
                    <div class="alert alert-info">
                        <strong>SEJA BEM VINDO AO SISTEMA ! </strong> BIOGHET - SISTEMAS
                    </div>
                </div>
            </div>
            <div class="auto-style7">
                <div class="form-group">
                    <div class="row">
                        <div class="col-lg-3">
                        <table class="table">
                        <tbody>
                        <tr class="success">
                            <td class="auto-style3">
                                <asp:Label ID="Label1" runat="server" Text="Tipo"></asp:Label>
                                <br />
                                <asp:DropDownList ID="CbTipo" CssClass="form-control"  runat="server" Height="30px" Width="120px">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <br />
                                <asp:ImageButton ID="BtTipo" runat="server" OnClick="BtTipo_Click" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" />
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label2" runat="server" Text="Marca"></asp:Label>
                                <br />
                                <asp:DropDownList ID="CbMarca" CssClass="form-control" runat="server" Height="30px" Width="220px">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <br />
                                <asp:ImageButton ID="BtMarca" runat="server" OnClick="BtMarca_Click" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" />
                                <br />
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label4" runat="server" Text="Modelo"></asp:Label>
                                <br />
                                <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server"></asp:ScriptManager>
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="CbModelo" 
                                    ServiceMethod="GetCompletionList" EnableCaching="true" 
                                    MinimumPrefixLength="1" CompletionSetCount="1" CompletionInterval="10" 
                                    runat="server" FirstRowSelected="false"></ajaxToolkit:AutoCompleteExtender>
                                <asp:TextBox ID="CbModelo" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="220px"></asp:TextBox>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label5" runat="server" Text="Defeito"></asp:Label>
                                <asp:DropDownList ID="CbDefeito" CssClass="form-control" runat="server" Width="150px" Height="30px">
                                </asp:DropDownList>
                            </td>
                            <td colspan="2">
                                <br />
                                <asp:ImageButton ID="BtDefeito" runat="server" OnClick="BtDefeito_Click" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" />
                            </td>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                        <td class="auto-style3">
                            <asp:Label ID="Label53" runat="server" Text="Imei / Serial"></asp:Label>
                            &nbsp;<asp:CheckBox ID="ChGerarImei" runat="server" OnCheckedChanged="ChGerarImei_CheckedChanged" />
                            <br />
                            <asp:TextBox ID="TxImei" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td>
                            <br />
                                <asp:ImageButton ID="BtConsultarImei" runat="server" OnClick="BtConsultarImei_Click" Height="32px" ImageUrl="~/arquivos/img/navegador.fw.png" Width="32px" />
                        </td>
                        <td>
                            <asp:Label ID="Label55" runat="server" Text="N° bateria"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxBateria" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                        &nbsp;</td>
                        <td class="auto-style1">
                            <asp:Label ID="Label64" runat="server" Text="Senha"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxSenha" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td>
                            <br />
                        </td>
                        <td>
                            <asp:Label ID="Label56" runat="server" Text="Entrega AP"></asp:Label>
                            <asp:TextBox ID="DtPrazo" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>
                        </td>
                        <td colspan="2">
                            <asp:Label ID="Label57" runat="server" Text="Hora AP"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxHora" TextMode="DateTime" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>
                        </td>
                        <td class="auto-style2">
                            <asp:Label ID="Label58" runat="server" Text="R$ AP.N."></asp:Label>
                            <asp:TextBox ID="TxNovo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="60px" ToolTip="Valor do aparelho novo"></asp:TextBox>
                        </td>
                        <td>
                            <br />
                            <br />
                        </td>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label59" runat="server" Text="(%) - Dep."></asp:Label>
                            <br />
                            <asp:TextBox ID="TxMargemPnovo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="60px" ToolTip="Depreciação"></asp:TextBox>
                        </td>
                        <td colspan="2">
                            <asp:Label ID="Label60" runat="server" Text="R$ AP.U."></asp:Label>
                            <br />
                            <asp:TextBox ID="TxValorUsado" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="60px" ToolTip="Valor do aparelho usado"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label61" runat="server" Text="Funcionario"></asp:Label>
                            <asp:DropDownList ID="TxFuncionario" CssClass="form-control" runat="server" Width="125px"></asp:DropDownList>
                        </td>
                        <td>&nbsp;</td>
                        <td>
                            <asp:Label ID="Label65" runat="server" Text="Cliente"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxCliente" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                        </td>
                        <td colspan="2">
                            <asp:Label ID="Label62" runat="server" Text="CPF do cliente"></asp:Label>
                            <asp:TextBox ID="TxCpf" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label63" runat="server" Text="Telefone / Zap"></asp:Label>
                            <asp:TextBox ID="TxTelefone" TextMode="Phone" CssClass="form-control" runat="server" Width="93px"></asp:TextBox>
                        </td>
                        <td colspan="2">
                            <br />
                        </td>
                         <td>
                            <br />
                        </td>
                    </tr>
                    </tbody>
                    </table>
                    </div>
                    </div>
                </div>
           </div>
            <div>
                <div class="alert alert-danger"><strong>DADOS DO ORÇAMENTO</strong></div>
            </div>
           <div class="auto-style7">
               <div class="form-group">
                   <div class="row">
                       <div class="col-lg-3">
                           <table class="table">
                                <tr class="success">
                                    <td>
                                        <asp:Label ID="Label13" runat="server" Text="ORIGINAL"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxOriginal" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="330px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label14" runat="server" Text="R$"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxPOrig"  onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label15" runat="server" Text="M.O (%)"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                            <asp:TextBox ID="TxPMO" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label16" runat="server" Text="Tot. Orça."></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxTotalO" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" Text="Fornecedor"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="CbFornecedorO" CssClass="form-control" runat="server" Width="80px">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>ML</asp:ListItem>
                                            <asp:ListItem>PY</asp:ListItem>
                                            <asp:ListItem>GE</asp:ListItem>
                                            <asp:ListItem>DV</asp:ListItem>
                                            <asp:ListItem>DF</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label39" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:Image ID="P1" ImageUrl="~/arquivos/img/offline32.png" runat="server" Height="32px" Width="32px" />
                                    </td>
                                    <td>
                                        <asp:Label ID="Label40" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:CheckBox ID="ChPrintOrig" CssClass="form-control" runat="server" />
                                    </td>
                                </tr>
                                <tr class="info">
                                    <td>
                                        <asp:Label ID="Label18" runat="server" Text="PRIMEIRA LINHA"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxPrimeiraL" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="330px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label19" runat="server" Text="R$"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxPLinhaP" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label20" runat="server" Text="M.O (%)"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                            <asp:TextBox ID="TxPMOP" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label21" runat="server" Text="Tot. Orça."></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxTotalP" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label22" runat="server" Text="Fornecedor"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="CbPrimeiraL" CssClass="form-control" runat="server" Width="80px">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>ML</asp:ListItem>
                                            <asp:ListItem>PY</asp:ListItem>
                                            <asp:ListItem>GE</asp:ListItem>
                                            <asp:ListItem>DV</asp:ListItem>
                                            <asp:ListItem>DF</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label41" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:Image ID="P2" ImageUrl="~/arquivos/img/offline32.png" runat="server" Height="32px" Width="32px" />
                                    </td>
                                    <td >
                                        <asp:Label ID="Label42" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:CheckBox ID="ChPrintLinha1" CssClass="form-control" runat="server" />
                                    </td>
                                </tr>
                                <tr class="warning">
                                    <td>
                                        <asp:Label ID="Label23" runat="server" Text="SEGUNDA LINHA"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxSegundaL" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="330px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label24" runat="server" Text="R$"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxPSL" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label25" runat="server" Text="M.O (%)"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                            <asp:TextBox ID="TxSLMO" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label26" runat="server" Text="Tot. Orça."></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxTotalSL" onkeypress="return SomenteNumeros(event);" CssClass="form-control"  runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label27" runat="server" Text="Fornecedor"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="CbSegundaL" CssClass="form-control" runat="server" Width="80px">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>ML</asp:ListItem>
                                            <asp:ListItem>PY</asp:ListItem>
                                            <asp:ListItem>GE</asp:ListItem>
                                            <asp:ListItem>DV</asp:ListItem>
                                            <asp:ListItem>DF</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label43" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:Image ID="P3" ImageUrl="~/arquivos/img/offline32.png" runat="server" Height="32px" Width="32px" />
                                    </td>
                                    <td >
                                        <asp:Label ID="Label44" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:CheckBox ID="ChPrintLinha2" CssClass="form-control" runat="server" />
                                    </td>
                                </tr>
                                <tr class="danger">
                                    <td >
                                        <asp:Label ID="Label28" runat="server" Text="GENERICO"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxGenerico" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="330px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label35" runat="server" Text="R$"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxPGenerico" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label36" runat="server" Text="M.O (%)"></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                            <asp:TextBox ID="TxMOGenerico" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label37" runat="server" Text="Tot. Orça."></asp:Label>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxTotalGenerico" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label38" runat="server" Text="Fornecedor"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="CbFornecedorGenerico" CssClass="form-control" runat="server" Width="80px">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>ML</asp:ListItem>
                                            <asp:ListItem>PY</asp:ListItem>
                                            <asp:ListItem>GE</asp:ListItem>
                                            <asp:ListItem>DV</asp:ListItem>
                                            <asp:ListItem>DF</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label45" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:Image ID="P4" ImageUrl="~/arquivos/img/offline32.png" runat="server" Height="32px" Width="32px" />
                                    </td>
                                    <td>
                                        <asp:Label ID="Label46" runat="server" Text=""></asp:Label>
                                        <br />
                                        <asp:CheckBox ID="ChPrintGenerico" CssClass="form-control" runat="server" />
                                    </td>
                                </tr>
                        </table>
                       </div>
                   </div>
                </div>
               </div>
             <div>
                <div class="alert alert-danger"><strong>DADOS PARA PAGAMENTO</strong></div>
            </div>
                <div class="auto-style7">
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-3">
                                <table class="table">
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label29" runat="server" Text="R$ V.Ent."></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxEntrada" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label30" runat="server" Text="(%) - Depreciação"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                                <asp:TextBox ID="TxMargemCompra" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>
                                                <asp:ImageButton ID="BtMargemCompra" ImageUrl="~/arquivos/img/calcular-png-4.png" runat="server" OnClick="BtMargemCompra_Click" ToolTip="CALCULAR" Height="24px" Width="24px" />
                                            </div>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label31" runat="server" Text="R$ Comp Usado"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxCompraUsado" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="80px"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label32" runat="server" Text="(%) -"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                                <asp:TextBox ID="TxMargemIndenizacao" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="60px"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <br />
                                                <asp:ImageButton ID="BtMargemIndenizacao" ImageUrl="~/arquivos/img/calcular-png-4.png" runat="server" OnClick="BtMargemIndenizacao_Click" ToolTip="CALCULAR" Height="24px" Width="24px" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label33" runat="server" Text="R$ Indenização"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxIndenizacao" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="80px"></asp:TextBox>
                                            </div>
                                            <br />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label34"  runat="server" Text="PGTO"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbPagamento" CssClass="form-control" runat="server" Width="120px">
                                                <asp:ListItem>DINHEIRO</asp:ListItem>
                                                <asp:ListItem>DEBITO</asp:ListItem>
                                                <asp:ListItem>CREDITO</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label47" runat="server" Text="Parcelas"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="TxParcelas" CssClass="form-control" runat="server" AutoPostBack="false" Width="60px"></asp:DropDownList>                                            
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtCalcular" ImageUrl="~/arquivos/img/calcular-png-4.png" runat="server" OnClick="BtCalcular_Click" ToolTip="CALCULAR" Height="24px" Width="24px" />
                                        </td>
                                    </tr>
                                   <tr>
                                        <td colspan="3">
                                            <asp:Label ID="Label48" runat="server" Text="Observação"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxObs" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="435px" Height="52px" TextMode="MultiLine"></asp:TextBox>
                                            <br />
                                        </td>
                                        <td colspan="4">
                                            <asp:Label ID="Label49" runat="server" Text="Parcelas"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="DgParcela" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="317px" Height="52px" TextMode="MultiLine"></asp:TextBox>
                                            <br />
                                        </td>
                                        <td colspan="2">
                                            <asp:ImageButton ID="BtIncluir" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" OnClick="BtIncluir_Click" ToolTip="INCLUIR" Height="32px" Width="32px" />
                                            <asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" OnClick="BtSalvar_Click" ToolTip="SALVAR" Height="32px" Width="32px" />&nbsp;<asp:ImageButton ID="BtPrintRecibo" ImageUrl="~/arquivos/img/recibo.png" runat="server" ToolTip="IMPRIMIR RECIBO" Height="32px" Width="32px" OnClick="BtPrintRecibo_Click" />
                                            <br />
                                            <asp:ImageButton ID="BtImprimir" ImageUrl="~/arquivos/img/printer32.fw.png" runat="server" OnClick="BtImprimir_Click" ToolTip="IMPRESSÃO PAPEL A4" Height="32px" Width="32px" />&nbsp;<asp:ImageButton ID="BtImprimirRede" ImageUrl="~/arquivos/img/icone_servicos3.png" runat="server" OnClick="BtImprimirRede_Click" ToolTip="IMPRESSÃO REDE" Height="32px" Width="32px" />&nbsp;
                                            <br />
&nbsp;<br />
                                            <asp:Label ID="LbStatus" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td colspan="2">
                                            &nbsp;</td>
                                        
                                    </tr>
                                </table>
                            </div>
                        </div>
                </div>
           </div>
        </div>
       </div>
&nbsp;
</asp:Content>


<asp:Content ID="Content2" runat="server" contentplaceholderid="head">
    <link href="arquivos/css/bootstrap.css" rel="stylesheet" />
     <!-- FONTAWESOME STYLES-->
    <link href="arquivos/css/font-awesome.css" rel="stylesheet" />
        <!-- CUSTOM STYLES-->
    <link href="arquivos/css/custom.css" rel="stylesheet" />
     <!-- GOOGLE FONTS-->
    <link href='http://fonts.googleapis.com/css?family=Open+Sans' rel='stylesheet' type='text/css' />
    
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
        }
        .modalBackground
        {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }
        .modalPopup
        {
            background-color: #fff;
            border: 3px solid #ccc;
            padding: 10px;
            width: 600px;
        }
        .auto-style1 {
            width: 37px;
        }
        .auto-style2 {
            width: 79px;
        }
        .auto-style3 {
            width: 163px;
        }
    </style>
    <script type="text/javascript">
        function SomenteNumeros(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode > 8 && charCode > 44)
                return false;
            return true;
        }
     </script>
</asp:Content>



