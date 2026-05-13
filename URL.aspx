<%@ Page Language="C#" AutoEventWireup="true" CodeFile="URL.aspx.cs" MasterPageFile="~/Site.Master" Inherits="URL" %>


<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>CADASTRO DE URL</h2>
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
                                            <asp:Label ID="Label1" runat="server">Titulo</asp:Label>
                                            <asp:TextBox ID="TxNome" style="text-transform:uppercase;" CssClass="form-control" runat="server" Height="30px" Width="250px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label3" runat="server">URL</asp:Label>
                                            <asp:TextBox ID="TxDescricao" style="text-transform:uppercase;" CssClass="form-control"  runat="server" Width="400px"></asp:TextBox>
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtAcessar" runat="server" Height="32px" OnClick="BtAcessar_Click" ImageUrl="~/arquivos/img/navegador.fw.png" Width="32px" />

                                        </td>
                                        <td>
                                            <asp:ImageButton ID="BtNovo" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" OnClick="BtNovo_Click" Height="32px" Width="32px" />
                                            &nbsp;<asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" OnClick="BtSalvar_Click" Height="32px" Width="32px" />
                                            <br />
                                            <asp:ImageButton ID="BtConsultar" runat="server" Height="32px" OnClick="BtConsultar_Click" ImageUrl="~/arquivos/img/10.png" Width="32px" />

                                        &nbsp;<asp:ImageButton ID="BtExcluir" ImageUrl="~/arquivos/img/delete.png" runat="server" ToolTip="EXCLUIR" OnClick="BtExcluir_Click" Height="32px" Width="32px" />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">

                                            <asp:GridView ID="DgURL" runat="server" CellPadding="20" ForeColor="#333333" GridLines="None" Width="907px" AllowPaging="True" AllowSorting="True" CellSpacing="5" ShowFooter="True" OnSelectedIndexChanged="DgURL_SelectedIndexChanged1">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <Columns>
                                                    <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/arquivos/img/select.png" />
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
                                            <!--<asp:SqlDataSource ID="IDURL" runat="server"></asp:SqlDataSource>!-->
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
</asp:Content>

