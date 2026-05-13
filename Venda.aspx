<%@ Page Language="C#" AutoEventWireup="true" CodeFile="~/Venda.aspx.cs" MasterPageFile="~/Site.Master" Inherits="_Venda_" %>


<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
        <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>VENDAS - NFC-e</h2>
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
                        <div class="col-lg-12">
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label1" runat="server" Text="CODIGO"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxCodigo" CssClass="form-control" Width="150px" runat="server"></asp:TextBox>
                                        </td>
                                         <td colspan="2">
                                            <asp:Label ID="Label2" runat="server" Text="Código de Barra"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxNumero" CssClass="form-control" Width="150px" runat="server"></asp:TextBox>
                                        </td>
                                         <td>
                                            <asp:Label ID="Label3" runat="server" Text="N Série"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxSerie" CssClass="form-control" Width="150px" runat="server"></asp:TextBox>
                                        </td>
                                         <td>
                                              <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server"></asp:ScriptManager>
                                              <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="TxDescricao" 
                                                    ServiceMethod="GetCompletionList" EnableCaching="true" 
                                                    MinimumPrefixLength="1" CompletionSetCount="1" CompletionInterval="10" 
                                                    runat="server" FirstRowSelected="false"></ajaxToolkit:AutoCompleteExtender>
                                            <asp:Label ID="Label4" runat="server" Text="Descrição"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxDescricao" style="text-transform:uppercase;" CssClass="form-control" Width="350px" runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton runat="server" ID="BtConsultar" Width="32px" Height="32px" ImageUrl="~/arquivos/img/10.png" OnClick="BtConsultar_Click" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label5" runat="server" Text="Estoque"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxQuant" TextMode="Number" CssClass="form-control" Width="90px" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                         <td>
                                            <asp:Label ID="Label6" runat="server" Text="Preço Venda"></asp:Label>
                                            <br />
                                             <div class="input-group">
                                                <span class="input-group-addon">$</span>
                                                    <asp:TextBox ID="TxPreco" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="90px" runat="server"></asp:TextBox>
                                                </div>
                                        </td>
                                         <td>
                                            <asp:Label ID="Label7" runat="server" Text="Quantidade"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxQuantidade" TextMode="Number" CssClass="form-control" Width="90px" runat="server"></asp:TextBox>
                                        </td>
                                         <td>
                                             <br />
                                            <asp:ImageButton runat="server" ID="BtCalcular" Width="32px" Height="32px" ImageUrl="~/arquivos/img/calcular-png-4.png" OnClick="BtCalcular_Click" />
                                        </td>
                                         <td>
                                            <asp:Label ID="Label8" runat="server" Text="Total"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxTotal" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="90px" runat="server"></asp:TextBox>
                                        </td>
                                         <td>
                                             <br />
                                            <asp:ImageButton ID="BtIncluir" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" OnClick="BtIncluir_Click" ToolTip="INCLUIR" Height="32px" Width="32px" />
                                            &nbsp;<asp:ImageButton ID="BtLimpar" ImageUrl="~/arquivos/img/8.png" runat="server" ToolTip="LIMPAR CAMPOS" Height="32px" Width="32px" OnClick="BtLimpar_Click" />
                                             &nbsp;<asp:ImageButton ID="BtCancelarVenda" ImageUrl="~/arquivos/img/9.png" runat="server" OnClick="BtCancelarVenda_Click" ToolTip="CANCELAR VENDA" Height="32px" Width="32px" />&nbsp;
                                             <asp:ImageButton ID="BtEstoqueMercadoria" ImageUrl="~/arquivos/img/estoque 32x32.fw.png" runat="server" ToolTip="ESTOQUE" Height="32px" Width="32px" />
                                             &nbsp;<asp:ImageButton ID="BtConsultarProduto" ImageUrl="~/arquivos/img/10.png" runat="server" ToolTip="CONSULTAR PRODUTO" Height="32px" Width="32px" OnClick="BtConsultarProduto_Click" />
                                             <br />
                                        </td>
                                         <td>
                                            <br />
                                        </td>
                                         <td>
                                            <br />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:GridView ID="DgVenda" runat="server" CellPadding="10" ForeColor="#333333" GridLines="None" Width="994px" Caption="ITEMS" OnDataBound="DgVenda_DataBound" OnRowDataBound="DgVenda_RowDataBound" CellSpacing="7" OnRowCommand="DgVenda_RowCommand" OnSelectedIndexChanged="DgVenda_SelectedIndexChanged">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <Columns>
                                                    <asp:CommandField ButtonType="Image" SelectImageUrl="~/arquivos/img/delete.png" ShowSelectButton="True" />
                                                </Columns>
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                            </asp:GridView>
                                            <!--<asp:SqlDataSource ID="Vendas" runat="server"></asp:SqlDataSource>!-->
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td style="width:100px">
                                             <asp:Label ID="Label13" runat="server" Text="Desconto"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">%</span>
                                                <asp:TextBox ID="TxDesconto" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="70px" runat="server"></asp:TextBox>
                                            </div>
                                            
                                        </td>
                                        <td style="width:100px">
                                            <br />
                                             <asp:ImageButton ID="BtDesconto" ImageUrl="~/arquivos/img/calcular-png-4.png" OnClick="BtDesconto_Click" runat="server" ToolTip="CALCULAR DESCONTO" Height="24px" Width="24px" />

                                        </td>
                                        <td style="width:100px">
                                             <asp:Label ID="Label14" runat="server" Text="SubTotal"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxSubTotal" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="70px" runat="server"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td style="width:100px">
                                              <asp:Label ID="Label12" runat="server" Text="Total Geral"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxTotalGeral" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="70px" runat="server"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td style="width:100px">
                                          <asp:Label ID="Label11" runat="server" Text="Valor Pagar"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxValorPagar" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="70px" runat="server"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td style="width:100px">
                                            <asp:Label ID="Label10" runat="server" Text="Forma PGTO"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbFormaPagamento" CssClass="form-control" Width="115px" runat="server" OnSelectedIndexChanged="CbFormaPagamento_SelectedIndexChanged" OnTextChanged="CbFormaPagamento_TextChanged"></asp:DropDownList>
                                        </td>
                                        <td style="width:100px">
                                            <br />
                                             <asp:ImageButton ID="BtParcelas" ImageUrl="~/arquivos/img/select.png" OnClick="BtParcelas_Click" runat="server" ToolTip="GERAR PARCELAS" Height="24px" Width="24px" />

                                        </td>
                                        <td style="width:100px">
                                            <asp:Label ID="Label9" runat="server" Text="Parcelas"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbParcelas" CssClass="form-control" Width="70px" runat="server" Enabled="False"></asp:DropDownList>
                                        </td>
                                        <td style="width=100px">
                                            <asp:Label ID="Label15" runat="server" Text="Vendedor"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbVendedor" CssClass="form-control" Width="150px" runat="server"></asp:DropDownList>
                                        </td>
                                        <td style="width:100px">
                                            <br />
                                            <asp:ImageButton ID="BtImprimir" ImageUrl="~/arquivos/img/printer32.fw.png" runat="server" OnClick="BtImprimir_Click" ToolTip="IMPRESSÃO PAPEL A4" Height="32px" Width="32px" />
                                        </td>
                                        <td style="width:100px">

                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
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
    </style>
    <script type = "text/javascript">
        function Confirm() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("DESEJA REALMENTE EXCLUIR O ITEM?")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>
    <script type = "text/javascript">
        function Confirmcancel() {
            var confirm_value = document.createElement("INPUT");
            confirm_value.type = "hidden";
            confirm_value.name = "confirm_value";
            if (confirm("DESEJA REALMENTE CANCELAR A VENDA?")) {
                confirm_value.value = "Yes";
            } else {
                confirm_value.value = "No";
            }
            document.forms[0].appendChild(confirm_value);
        }
    </script>
    <script type="text/javascript">
        function SomenteNumeros(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode > 8 && charCode > 44)
                return false;
            return true;
        }
     </script>
</asp:Content>