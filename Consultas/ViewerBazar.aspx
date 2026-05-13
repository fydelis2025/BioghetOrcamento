<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ViewerBazar.aspx.cs" MasterPageFile="~/Consultas/MasterViewer.master" Inherits="Consultas_ViewerBazar" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>VIEWER BAZAR CADASTRADOS</h2>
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
                                    <td class="auto-style1">
                                        <asp:Label ID="Label1" runat="server" Text="Digite aqui o que deseja procurar"></asp:Label>
                                        <br />
                                        <asp:TextBox CssClass="form-control" ID="TxBuscar" runat="server" Width="600px"></asp:TextBox>

                                    </td>
                                    <td>

                                        <br />
                                            <asp:ImageButton ID="BtBuscar" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtBuscar_Click" />

                                    </td>
                                    <td>
                                        <asp:CheckBox ID="ChDescricao" Text="Descrição" runat="server" />
                                        <br />
                                        <asp:CheckBox ID="ChModelo" Text="Modelo" runat="server" />
                                        &nbsp;<br />
                                        <asp:CheckBox ID="ChSerie" Text="Série" runat="server" />

                                    </td>
                                    <td>

                                        <asp:CheckBox ID="ChMarca" Text="Marca" runat="server" />
                                        <br />
                                        <asp:CheckBox ID="ChPartNumber" Text="PartNumber" runat="server" />
                                        <br />
                                        <asp:CheckBox ID="ChStatus" Text="Status" runat="server" />

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">

                                        <asp:GridView ID="DgConsulta" runat="server" CellPadding="10" ForeColor="#333333" GridLines="None" Width="963px" AllowPaging="True" PageSize="20" ShowFooter="True" CellSpacing="7">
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
                                        <!--<asp:SqlDataSource ID="ListarBazar" runat="server"></asp:SqlDataSource>!-->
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
        .auto-style1 {
            width: 527px;
        }
    </style>
</asp:Content>



