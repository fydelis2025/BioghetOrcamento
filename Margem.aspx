<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Margem.aspx.cs" MasterPageFile="~/Site.Master" Inherits="BioMargem" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>MARGENS</h2>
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
                                            <asp:Label ID="LbTipo" Text="Tipo" runat="server"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbTipo" CssClass="form-control" Width="200px" Height="30px" runat="server"></asp:DropDownList>
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtTipo" runat="server" ImageUrl="~/arquivos/img/10.png" OnClick="BtTipo_Click" ToolTip="Salvar" Width="32px" Height="32px"></asp:ImageButton>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label1" Text="Defeito" runat="server"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbDefeito" CssClass="form-control" Width="300px" Height="30px" runat="server"></asp:DropDownList>
                                        </td>
                                        <td>
                                             <asp:Label ID="Label2" Text="Tipo peças" runat="server"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbTipoPecas" CssClass="form-control" Width="300px" Height="30px" runat="server"></asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                             <asp:Label ID="Label3" Text="Peça" runat="server"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxPeca" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="200px" Height="30px" runat="server"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                             <asp:Label ID="Label4" Text="M.O" runat="server"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                            <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxMo" onkeypress="return SomenteNumeros(event);" CssClass="form-control" Width="200px" Height="30px" runat="server"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="BtNovo" runat="server" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" OnClick="BtNovo_Click" ToolTip="Novo" Width="32px" Height="32px"></asp:ImageButton>
                                            &nbsp;<asp:ImageButton ID="BtSalvar" runat="server" ImageUrl="~/arquivos/img/icone 32x32.fw.png" OnClick="BtSalvar_Click" ToolTip="Salvar" Width="32px" Height="32px"></asp:ImageButton>
                                            &nbsp;<asp:ImageButton ID="BtImprimir" runat="server" ImageUrl="~/arquivos/img/printer32.fw.png" OnClick="BtImprimir_Click" ToolTip="Imprimir" Width="32px" Height="32px"></asp:ImageButton>
                                            <br />
                                            <asp:ImageButton ID="BtConsultar" runat="server" ImageUrl="~/arquivos/img/10.png" OnClick="BtConsultar_Click" ToolTip="Buscar" Width="32px" Height="32px"></asp:ImageButton>
                                        &nbsp;<asp:ImageButton ID="BtExcluir" runat="server" ImageUrl="~/arquivos/img/delete.png" OnClick="BtExcluir_Click" ToolTip="Excluir" Width="32px" Height="32px"></asp:ImageButton>
                                        &nbsp;<asp:ImageButton ID="BtCalcular" runat="server" ImageUrl="~/arquivos/img/aplicar.png" OnClick="BtCalcular_Click" ToolTip="Aplicar Margens" Width="32px" Height="32px"></asp:ImageButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <asp:GridView ID="DgMargem" runat="server" AllowPaging="True" CellPadding="20" ForeColor="#333333" GridLines="None" ShowFooter="True" Width="1062px" CellSpacing="4" PageSize="30" OnSelectedIndexChanged="DgMargem_SelectedIndexChanged">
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
                                            <!--<asp:SqlDataSource ID="TipoMargem" runat="server"></asp:SqlDataSource>!-->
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
    <script type="text/javascript">
        function SomenteNumeros(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode > 8 && charCode > 44)
                return false;
            return true;
        }
     </script>
</asp:Content>

