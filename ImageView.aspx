<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ImageView.aspx.cs" Inherits="ImageView" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table style="width:100%;">
            <tr>
                <td>&nbsp;</td>
                <td>
                    <asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" Height="32px" Width="32px" OnClick="BtSalvar_Click" />
                </td>
            </tr>
            <tr>
                <td>
    
        <asp:Image ID="PImage" runat="server" Height="1024px" Width="768px" />
    
                </td>
                <td>
                    <asp:TextBox ID="TxTexto" runat="server" Height="1024px" TextMode="MultiLine" Width="500px"></asp:TextBox>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
