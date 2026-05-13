<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Modelo.aspx.cs" MasterPageFile="~/Site.Master" Inherits="__Modelo__" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
    <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>CADASTRO DE APARELHO</h2>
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
                        <div class="col-lg-4 col-md-4">
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td class="auto-style1">
                                            <asp:Label ID="Label1" runat="server">Tipo</asp:Label><br />
                                            <asp:DropDownList ID="CbTipo" CssClass="form-control" runat="server" Height="30px" Width="150px"></asp:DropDownList>
                                        </td>
                                        <td class="auto-style1" colspan="2">
                                            <br />
                                            <asp:ImageButton ID="BtTipo" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtTipo_Click" />
                                        </td>
                                        <td class="auto-style1" colspan="2">
                                            <asp:Label ID="Label13" runat="server">Marca</asp:Label>
                                            <asp:DropDownList ID="CbMarca" CssClass="form-control" runat="server" Height="30px" Width="150px"></asp:DropDownList>
                                        </td>
                                        <td class="auto-style1" colspan="6">
                                            <asp:Label ID="Label3" runat="server">Descrição Modelo</asp:Label><br />
                                            <asp:TextBox ID="CbModelo" CssClass="form-control" style="text-transform:uppercase;" runat="server" Width="400px"></asp:TextBox>
                                        </td>
                                        <td>

                                            <br />
                                            <asp:ImageButton ID="BtConsultar" ImageUrl="~/arquivos/img/10.png" runat="server" ToolTip="CONSULTAR" Height="32px" Width="32px" OnClick="BtConsultar_Click" />

                                        </td>
                                        <td rowspan="2" class="active">
                                            <asp:ImageButton ID="PImage" runat="server" Height="141px" Width="140px" ImageUrl="~/arquivos/img/sem-imagem.gif" OnClick="PImage_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style3">
                                            <asp:Label ID="Label5" runat="server">BR</asp:Label><br />
                                            <asp:TextBox ID="TxBR" CssClass="form-control" runat="server" Width="80px"></asp:TextBox>
                                        </td>
                                        <td colspan="6" class="auto-style2">
                                            <asp:Label ID="Label6" runat="server">URL do aparelho</asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxURL" TextMode="Url" CssClass="form-control" runat="server" Width="270px" ToolTip="URL FOTO"></asp:TextBox>
                                            <br />
                                        </td>
                                        <td class="auto-style2">
                                            <br />
                                            <asp:ImageButton ID="BtLink" runat="server" Height="32px" ImageUrl="~/arquivos/img/navegador.fw.png" Width="32px" OnClick="BtLink_Click" ToolTip="ACESSAR URL" />
                                            <asp:ImageButton ID="BtURL" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtURL_Click" />
                                        </td>
                                        <td colspan="2" class="auto-style2">
                                            <asp:Label ID="Label7" runat="server">URL da peça</asp:Label>
                                            <asp:TextBox ID="TxURL1" CssClass="form-control" runat="server" Width="250px" ToolTip="URL PECA"></asp:TextBox>
                                        </td>
                                        <td class="auto-style2">
                                            <br />
                                            <asp:ImageButton ID="BtURL1" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" />
                                        </td>
                                        <td>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Label ID="Label8" runat="server">Valor AP.Novo</asp:Label>
                                            <br />
                                            <div class="input-group">
                                                <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxNovo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="100px"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td colspan="2">
                                            <asp:Label ID="Label9" runat="server">Depreciação</asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-addon">%</span>
                                                <asp:TextBox ID="TxMargem" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="80px"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td class="auto-style4">
                                            <asp:Label ID="Label10" runat="server">Valor AP.Usado</asp:Label>
                                             <br />
                                            <div class="input-group">
                                                <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxAparelho" onkeypress="return SomenteNumeros(event);" CssClass="form-control" runat="server" Width="80px"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            
                                            <br />
                                            <asp:ImageButton ID="BtCalcular" ImageUrl="~/arquivos/img/calcular-png-4.png" runat="server" ToolTip="INCLUIR" Height="24px" Width="24px" OnClick="BtCalcular_Click" />
                                            
                                        </td>
                                        <td colspan="2">
                                            
                                            <asp:Label ID="Label11" runat="server">Mês</asp:Label>
                                            <asp:TextBox ID="TxMesAno" TextMode="DateTime" CssClass="form-control" runat="server" Width="40px">1</asp:TextBox>
                                            
                                        </td>
                                        <td>
                                            <asp:Label ID="Label12" runat="server">Ano</asp:Label>
                                            <asp:TextBox ID="TxAno" TextMode="DateTime" CssClass="form-control" runat="server" Width="60px">2017</asp:TextBox>
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtIncluir" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" Height="32px" Width="32px" OnClick="BtIncluir_Click" />
                                            &nbsp; <asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" Height="32px" Width="32px" OnClick="BtSalvar_Click" />&nbsp;<asp:ImageButton ID="BtExcluir" ImageUrl="~/arquivos/img/delete.png" runat="server" ToolTip="EXCLUIR" Height="32px" Width="32px" OnClick="BtExcluir_Click" />
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtOrcamento" ImageUrl="~/arquivos/img/orcamentoicon.fw.png" runat="server" ToolTip="CADASTRAR ORCAMENTO" Height="32px" Width="32px" OnClick="BtOrcamento_Click" />
                                        </td>
                                        <td>

                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-lg-12">
                    <div class="alert alert-info">
                        <strong>LISTA DE MODELOS CADASTRADOS ! </strong> BIOGHET - SISTEMAS
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="row">
                    <div class="col-lg-4 col-md-4">
                      <asp:GridView ID="DgModelo" runat="server" AllowPaging="True" CellPadding="20" CellSpacing="7" ForeColor="#333333" GridLines="None" PageSize="20" ShowFooter="True" Width="1157px" Caption="MODELOS CADASTRADOS" OnRowDeleting="DgModelo_RowDeleting" OnSelectedIndexChanged="DgModelo_SelectedIndexChanged">
                          <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                          <Columns>
                              <asp:CommandField ButtonType="Image" SelectImageUrl="~/arquivos/img/select.png" ShowSelectButton="True" />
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
                        <!--<asp:SqlDataSource ID="ListarModelosCadastrados" runat="server"></asp:SqlDataSource>!-->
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
            height: 86px;
        }
        .auto-style2 {
            height: 69px;
        }
        .auto-style3 {
            height: 69px;
            width: 84px;
        }
        .auto-style4 {
            width: 110px;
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
</asp:Content>



