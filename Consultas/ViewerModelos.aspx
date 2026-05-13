<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ViewerModelos.aspx.cs" MasterPageFile="~/Consultas/MasterViewer.master" Inherits="Consultas_ViewerModelos" %>


<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>APARELHOS CADASTRADOS</h2>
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
                                <tr class="success">
                                    <td class="auto-style4">
                                        <asp:Label ID="Label1" runat="server" Text="Tipo"></asp:Label>
                                        <asp:DropDownList ID="CbTipo" CssClass="form-control"  runat="server" Height="30px" Width="120px">
                                        </asp:DropDownList>

                                    </td>
                                    <td class="auto-style3">
                                        <br />
                                            <asp:ImageButton ID="BtTipo" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtTipo_Click" />

                                    </td>
                                    <td class="auto-style2">
                                            <asp:Label ID="Label2" runat="server" Text="Marca"></asp:Label>
                                            <asp:DropDownList ID="CbMarca" CssClass="form-control" runat="server" Height="30px" Width="220px">
                                            </asp:DropDownList>

                                    </td>
                                    <td class="auto-style2">
                                            <asp:Label ID="Label3" runat="server" Text="Descrição"></asp:Label>
                                            <br />
                                            <asp:TextBox CssClass="form-control" ID="TxDescricao" runat="server" Width="393px"></asp:TextBox>

                                    </td>
                                    <td>
                                            <asp:ImageButton ID="BtBuscar" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtBuscar_Click" />
                                    &nbsp;<asp:ImageButton ID="BtImprimir" runat="server" Height="32px" ImageUrl="~/arquivos/img/printer32.fw.png" Width="32px" OnClick="BtImprimir_Click" />
                                    </td>
                                    <td>
                                        <br />
                                        &nbsp;<br />
                                        <br />
                                        <br />

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="6">

                                        <asp:GridView ID="DgConsulta" runat="server" CellPadding="10" ForeColor="#333333" GridLines="None" Width="963px" AllowPaging="True" PageSize="70" ShowFooter="True" CellSpacing="7">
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
                                        <!--<asp:SqlDataSource ID="ListarModelo" runat="server"></asp:SqlDataSource>!-->
                                    </td>
                                </tr>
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
        .auto-style2 {
            width: 477px;
        }
        .auto-style3 {
            width: 39px;
        }
        .auto-style4 {
            width: 168px;
        }
    </style>
</asp:Content>



