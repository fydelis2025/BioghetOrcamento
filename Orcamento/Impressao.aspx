<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Impressao.aspx.cs" Inherits="Orcamento_Impressao" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="Impresao" runat="server"></asp:ScriptManager>
        <rsweb:ReportViewer ID="RptImpressao" runat="server" Height="650px" Width="800px">
        </rsweb:ReportViewer>
        <br />
    
    </div>
    </form>
</body>
</html>
