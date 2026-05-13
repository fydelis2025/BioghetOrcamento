<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Produto.aspx.cs" MasterPageFile="~/Site.Master" Inherits="__Produto__" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>CADASTRO DE PRODUTO</h2>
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
            <div class="form-group">
                <div class="row">
                    <div class="col-lg-4 col-md-4">
                        <table class="table">
                            <tbody>
                                <tr class="success">
                                    <td colspan="5">

                                        <asp:Label ID="Label1" runat="server" Text="Descrição"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxDescricao" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="370px"></asp:TextBox>

                                    </td>
                                    <td colspan="2">

                                        <asp:Label ID="Label2" runat="server" Text="Código"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxCodigo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>

                                    </td>
                                    <td colspan="3">

                                        <asp:Label ID="Label3" runat="server" Text="Código Barra"></asp:Label>
                                        <asp:TextBox ID="TxBarra" CssClass="form-control" runat="server" Width="120px"></asp:TextBox>

                                    </td>
                                    <td colspan="2">

                                        <br />
                            <asp:ImageButton ID="BtConsultar" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtConsultar_Click" ToolTip="CONSULTAR POR CODIGO / CODIGO BARRA" />
                                    </td>
                                    <td>

                                        <asp:Label ID="Label4" runat="server" Text="Nº Série"></asp:Label>
                                        <asp:TextBox ID="TxSerie" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <br />
                            <asp:ImageButton ID="BtConsultar0" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtConsultar0_Click" ToolTip="CONSULTAR Nº SERIE / LOTE" />
                                    </td>
                                    <td>

                                        <asp:Label ID="Label5" runat="server" Text="Lote"></asp:Label>
                                        <asp:TextBox ID="TxLote" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label6" runat="server" Text="Tipo Peça"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="CbTipoPecas" CssClass="form-control" runat="server" Width="120px" Height="30px"></asp:DropDownList>

                                    </td>
                                    <td colspan="2">

                                        <asp:Label ID="Label7" runat="server" Text="Qtde"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxQuantidade" TextMode="Number" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label8" runat="server" Text="Custo"></asp:Label>
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxPrecoCusto" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>

                                        <br />

                                    </td>
                                    <td>

                                        <asp:Label ID="Label9" runat="server" Text="Varejo"></asp:Label>
                                        <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                            <asp:TextBox ID="TxPorcVarejo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="60px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td colspan="4">

                                        <asp:Label ID="Label10" runat="server" Text="Valor Varejo"></asp:Label>
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxVendaVarejo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td colspan="2">

                                        <br />
                                        <asp:ImageButton ID="BtCalcularVarejo" runat="server" Height="32px" ImageUrl="~/arquivos/img/calcular-png-4.png" Width="32px" OnClick="BtCalcularVarejo_Click" />

                                        <br />

                                    </td>
                                    <td>

                                        <asp:Label ID="Label11" runat="server" Text="Atacado"></asp:Label>
                                        <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                            <asp:TextBox ID="TxPorcAtacado" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="60px"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>

                                        <br />
                                        <asp:ImageButton ID="BtCalcular" runat="server" Height="32px" ImageUrl="~/arquivos/img/calcular-png-4.png" Width="32px" OnClick="BtCalcular_Click" />

                                    </td>
                                    <td>

                                        <asp:Label ID="Label12" runat="server" Text="Valor Atacado"></asp:Label>
                                        <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                            <asp:TextBox ID="TxPrecoAtacado" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5">

                                        <asp:Label ID="Label13" runat="server" Text="URL Fornecedor"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxFornecedor" CssClass="form-control" runat="server" Width="370px"></asp:TextBox>

                                    </td>
                                    <td colspan="3">

                                        <asp:Label ID="Label14" runat="server" Text="CPF / CNPJ"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxCNPJ" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="140px"></asp:TextBox>

                                    </td>
                                    <td colspan="3">

                                        <asp:Label ID="Label15" runat="server" Text="Tel / Zap"></asp:Label>
                                        <asp:TextBox ID="TxTelefone" TextMode="Phone" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>

                                    </td>
                                    <td>

                                        &nbsp;</td>
                                    <td>

                                        <asp:Label ID="Label16" runat="server" Text="Contato"></asp:Label>
                                        <asp:TextBox ID="TxContato" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>

                                    </td>
                                    <td colspan="2">

                                        <asp:Label ID="Label17" runat="server" Text="Data Compra"></asp:Label>
                                        <asp:TextBox ID="DtCompra" TextMode="Date" CssClass="form-control" runat="server" Width="140px"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:CheckBox ID="ChAparelho" runat="server" Text="Aparelho" />
                                        <br />
                                        <asp:CheckBox ID="ChNovo" runat="server" Text="Novo" />
                                        <br />
                                        <asp:CheckBox ID="ChNTestada" runat="server" Text="NTestada" />

                                    </td>
                                    <td>

                                        <asp:CheckBox ID="ChPeca" runat="server" Text="Peça" />
                                        <br />
                                        <asp:CheckBox ID="ChUsado" runat="server" Text="Usado" />
                                        <br />
                                        <asp:CheckBox ID="ChDefeito" runat="server" Text="Defeito" />
                                        <br />

                                    </td>
                                    <td colspan="3">

                                        <asp:CheckBox ID="ChRetorno" runat="server" Text="Retorno" />
                                        <br />
                                        <asp:CheckBox ID="ChTestado" runat="server" Text="Testado" />
                                        <br />
                                        <br />

                                        <asp:Label ID="LbCodigoProduto" runat="server" Text="Cod" Visible="False"></asp:Label>

                                    </td>
                                    <td colspan="2">

                                        <asp:Label ID="Label18" runat="server" Text="Garantia"></asp:Label>
                                        <asp:TextBox ID="TxGarantia" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>

                                    </td>
                                    <td colspan="2">

                                        <asp:Label ID="Label19" runat="server" Text="Fim Garantia"></asp:Label>
                                        <asp:TextBox ID="DtGarantia" CssClass="form-control" runat="server" Width="90px"></asp:TextBox>

                                    </td>
                                    <td colspan="4">

                                        <asp:Label ID="Label34" runat="server" Text="Filial"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="CbFilial" CssClass="form-control" Width="180" Height="30" runat="server"></asp:DropDownList>
                                        </td>
                                    <td>

                                        &nbsp;</td>
                                    <td>

                                            <asp:ImageButton ID="BtIncluir" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" Height="32px" Width="32px" OnClick="BtIncluir_Click" />
                                            &nbsp;<asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" Height="32px" Width="32px" OnClick="BtSalvar_Click" />&nbsp;<br />
                                        <asp:ImageButton ID="BtEstoque" ImageUrl="~/arquivos/img/estoque 32x32.fw.png" runat="server" ToolTip="CONSULTAR ESTOQUE" Height="32px" Width="32px" OnClick="BtEstoque_Click" />&nbsp;<asp:ImageButton ID="BtExcluir" ImageUrl="~/arquivos/img/9.png" runat="server" ToolTip="EXCLUIR PRODUTO" Height="32px" Width="32px" OnClick="BtExcluir_Click" />
                                            <br />
                                            <asp:ImageButton ID="BtListar" ImageUrl="~/arquivos/img/10.png" runat="server" ToolTip="LISTAR PRODUTOS" Height="32px" Width="32px" OnClick="BtListar_Click" /></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="row">
                    <div class="col-lg-12">
                        <table class="table">
                            <tbody>
                                <tr class="warning">
                                    <td colspan="5" style="text-align: center;">
                                            <asp:Label ID="Label32" runat="server" Font-Bold="True" Text="LOCAL DE GUARDA"></asp:Label>
                                    </td>
                                    <td colspan="5" style="text-align: center;">
                                            <asp:Label ID="Label33"  runat="server" Font-Bold="True" Text="FRENTE DE LOJA - FILIAL"></asp:Label>
                                    </td>
                                    <td style="text-align: center;">
                                            &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label22" runat="server" Text="Pratileira"></asp:Label>
                                        <asp:TextBox ID="TxPrateleira" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>
                                        <asp:Label ID="Label23" runat="server" Text="Compart."></asp:Label>
                                        <asp:TextBox ID="TxCompartimento" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label24" runat="server" Text="Gaveta"></asp:Label>
                                        <asp:TextBox ID="TxGaveta" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label25" runat="server" Text="Caixa"></asp:Label>
                                        <asp:TextBox ID="TxCaixa" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td class="auto-style1">

                                        <asp:Label ID="Label26" runat="server" Text="Estoque"></asp:Label>
                                        <asp:TextBox ID="TxEstGeral" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label27" runat="server" Text="Lado"></asp:Label>
                                        <asp:TextBox ID="TxLado" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label28" runat="server" Text="Fileira"></asp:Label>
                                        <asp:TextBox ID="TxPrateleira_" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label29" runat="server" Text="Caixa"></asp:Label>
                                        <asp:TextBox ID="TxCaixa_" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label30" runat="server" Text="Gancho"></asp:Label>
                                        <asp:TextBox ID="TxGancho" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label31" runat="server" Text="Qtde"></asp:Label>
                                        <asp:TextBox ID="TxQtde" CssClass="form-control" runat="server" Width="70px"></asp:TextBox>

                                    </td>
                                    <td>

                                            <asp:ImageButton ID="BtIncluirEstoque" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" Height="24px" Width="24px" OnClick="BtIncluirEstoque_Click" />
                                            <br />
                                        <asp:ImageButton ID="BtSalvarEstoque" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" Height="24px" Width="24px" OnClick="BtSalvarEstoque_Click" />

                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
            <div class="form-group">
                    <div class="row">
                        <div class="col-lg-12">
                            <div>
                                <div class="alert alert-danger"><strong>ESTOQUE DAS LOJAS</strong></div>
                                <div>

                                    <asp:Label ID="LbEntrada" Text="TOTAL LOJAS:" runat="server" Font-Bold="True"></asp:Label>
                                    <asp:Label ID="LbGeral" Text="0" runat="server"></asp:Label>
                                &nbsp;<asp:Label ID="LbEntrada1" Text="PEÇA VENDA:" runat="server" Font-Bold="True"></asp:Label>
                                    <asp:Label ID="LbSaida" Text="0" runat="server"></asp:Label>

                                </div>
                            </div>
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td>

                                        <asp:Label ID="LbLoja1" runat="server" Text="1 - BIOGHET PITUBA"></asp:Label>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxPratPituba" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCompPituba" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGavetaPituba" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCaixaPituba" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxESTPituba" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td rowspan="6" class="warning">

                                            &nbsp;</td>
                                        <td>

                                        <asp:TextBox ID="TxOrigPituba" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx1Pituba" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx2Pituba" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGePituba" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxFrentQtde1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxEstTotalPituba" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSaida1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                        <asp:Label ID="LbLoja2" runat="server" Text="2 - TELECENTRO TJ"></asp:Label>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxPratTJ" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCompTJ" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGavetaTJ" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCaixaTJ" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxEstTJ" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxOrigTJ" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx1TJ" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx2TJ" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGeTJ" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxFrentQtde2" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalTJ" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSaida2" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                        <asp:Label ID="LbLoja3" runat="server" Text="3 - UNIVERSO CELULAR"></asp:Label>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxPratBrio" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCompBrio" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGavetaBrio" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCaixaBrio" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxEstBrio" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxOrigBrio" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx1Brio" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx2Brio" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGeBrio" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxFrentQtde3" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalBrio" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSaida3" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                        <asp:Label ID="LbLoja4" runat="server" Text="6 - SPTECH SP"></asp:Label>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxPratSP" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCompSP" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGavetaSP" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCaixaSP" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxEstSP" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxOrigSP" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx1SP" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx2SP" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGeSP" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxFrentQtde4" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSP" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSaida4" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                        <asp:Label ID="LbLoja5" runat="server" Text="4 - LOJA VIRTUAL 1"></asp:Label>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxPratVT" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCompVT" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGavetaVT" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCaixaVT" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxEstVT" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxOrigVT" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx1VT" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx2VT" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGeVT" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxFrentQtde5" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalVT" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSaida5" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                        <asp:Label ID="LbLoja6" runat="server" Text="5 - LOJA VIRTUAL 2"></asp:Label>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxPratVT1" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCompVT1" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGavetaVT1" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxCaixaVT1" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxEstVT1" CssClass="form-control" runat="server" Width="50px"></asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxOrigVT1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx1VT1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="Tx2VT1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxGeVT1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxFrentQtde6" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalVT1" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                        <td>

                                        <asp:TextBox ID="TxTotalSaida6" CssClass="form-control" runat="server" Width="50px">0</asp:TextBox>

                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
            </div>
        </div>
    </div>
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
        .auto-style1 {
            width: 113px;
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



