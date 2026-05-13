<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Email.aspx.cs" MasterPageFile="~/Site.Master" Inherits="Email" %>
<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>EMAIL PARA O SUPORTE</h2>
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
                                            <asp:Label ID="Label1" runat="server" Text="SEU EMAIL"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxEmail" CssClass="form-control" Width="300px" runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label2" runat="server" Text="ASSUNTO"></asp:Label>
                                            <asp:TextBox ID="TxAssunto" CssClass="form-control" Width="400px" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label3" runat="server" Text="ANEXAR DOCUMENTO"></asp:Label>
                                            <br />
                                            <asp:FileUpload ID="Upload" CssClass="form-control" runat="server" Width="400px" />
                                            <br />
                                            <asp:Button ID="BtEnviar" CssClass="btn-danger" runat="server" OnClick="BtEnviar_Click" Text="Enviar" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label4" runat="server" Text="MENSAGEM"></asp:Label>
                                            <asp:TextBox ID="TxMensagem" CssClass="form-control" Width="400px" runat="server" Height="100px" TextMode="MultiLine"></asp:TextBox>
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

