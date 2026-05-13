<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntregaAparelho.aspx.cs" MasterPageFile="~/Site.Master" Inherits="EntregaAparelho" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
       <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>RELATÓRIOS</h2>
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
            <table class="table">
                <tbody>
                    <tr>
                        <td>
                            <asp:ScriptManager ID="Manager" runat="server"></asp:ScriptManager>
                            <rsweb:ReportViewer ID="RptEntrega" runat="server" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="1034px">
                                
                            </rsweb:ReportViewer>

                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>


