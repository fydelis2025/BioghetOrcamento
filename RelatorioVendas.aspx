<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeFile="RelatorioVendas.aspx.cs" Inherits="RelatorioVendas" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
 <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>RELATÓRIO DE VENDAS</h2>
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
                                        <asp:TextBox CssClass="form-control" ID="TxBuscar" runat="server" Width="250px"></asp:TextBox>

                                    </td>
                                    <td class="auto-style1">
                                        <asp:Label ID="Label2" runat="server" Text="Período Inicial"></asp:Label>
                                        <asp:TextBox ID="TxPeriodoInicial" CssClass="form-control" TextMode="Date" runat="server" Width="150px"></asp:TextBox>

                                    </td>
                                    <td class="auto-style1">
                                        <asp:Label ID="Label3" runat="server" Text="Período Final"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxPeriodoFinal" CssClass="form-control" TextMode="Date" runat="server" Width="150px"></asp:TextBox>
                                    </td>
                                    <td class="auto-style1">
                                        <br />
                                            <asp:ImageButton ID="BtBuscar" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtBuscar_Click" />

                                    &nbsp;<asp:ImageButton ID="BtImprimir" runat="server" Height="32px" ImageUrl="~/arquivos/img/printer32.fw.png" Width="32px" OnClick="BtImprimir_Click" />

                                    </td>
                                    <td>

                                        <asp:Label ID="Label4" runat="server" Text="Total Geral"></asp:Label>
                                        <asp:TextBox ID="TxTotal" CssClass="form-control" runat="server" Width="100px" ForeColor="Red"></asp:TextBox>

                                    </td>
                                    <td>
                                        <asp:CheckBox ID="ChCupom" Text="Cupom" runat="server" />
                                        <br />
                                        <asp:CheckBox ID="ChPeriodo" Text="Período" runat="server" />
                                        <br />
                                        <asp:CheckBox ID="ChTudo" Text="Tudo" runat="server" />
                                        &nbsp;<br />

                                    </td>
                                    <td>

                                        <br />
                                        <br />

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="7">

                                        <asp:GridView ID="DgConsulta" runat="server" CellPadding="10" ForeColor="#333333" GridLines="None" Width="963px" AllowPaging="True" PageSize="20" ShowFooter="True" OnRowDataBound="DgConsulta_RowDataBound" CellSpacing="7">
                                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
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
                                        <!--<asp:SqlDataSource ID="ListarVendas" runat="server"></asp:SqlDataSource>!-->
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
</asp:Content>
