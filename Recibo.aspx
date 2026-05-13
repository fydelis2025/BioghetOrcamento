<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Recibo.aspx.cs" MasterPageFile="~/Site.Master" Inherits="Recibo" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>RECIBO AVULSO&nbsp;</h2>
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

                                            <asp:Label ID="Label1" runat="server">Nome</asp:Label>
                                            <asp:TextBox ID="TxNome" style="text-transform:uppercase;" CssClass="form-control" runat="server" Height="30px" Width="171px"></asp:TextBox>

                                            <br />

                                        </td>
                                        <td>

                                            <asp:Label ID="Label5" runat="server">Descrição</asp:Label>
                                            <asp:TextBox ID="TxDescricao" style="text-transform:uppercase;" CssClass="form-control" runat="server" Height="30px" Width="171px"></asp:TextBox>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label3" runat="server">CPF</asp:Label>
                                            <asp:TextBox ID="TxCPF" CssClass="form-control"  runat="server" Width="150px"></asp:TextBox>

                                        </td>
                                         <td>

                                            <asp:Label ID="Label2" runat="server">VALOR</asp:Label>
                                             <div class="input-group">
                                                <span class="input-group-addon">$</span>
                                                    <asp:TextBox ID="TxValor" onkeypress="return SomenteNumeros(event);" CssClass="form-control"  runat="server" Width="80px"></asp:TextBox>
                                            </div>
                                        </td>
                                         <td>

                                            <asp:Label ID="Label4" runat="server">NATUREZA</asp:Label>
                                            <asp:DropDownList ID="CbNatureza" CssClass="form-control"  runat="server" Width="150px">
                                                <asp:ListItem>FISICA</asp:ListItem>
                                                <asp:ListItem>JURIDICA</asp:ListItem>
                                             </asp:DropDownList>

                                        </td>
                                        <td>

                                            <br />

                                            <asp:ImageButton ID="BtNovo" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" OnClick="BtNovo_Click" Height="32px" Width="32px" />
                                            &nbsp;<br />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <asp:ScriptManager ID="Manager" runat="server"></asp:ScriptManager>
                                            <rsweb:ReportViewer ID="RptRecibo" runat="server" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="923px">
                                                <LocalReport ReportPath="Relatorios\Recibo.rdlc">
                                                </LocalReport>
                                            </rsweb:ReportViewer>
                                        </td>
                                        <td>

                                            &nbsp;</td>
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
