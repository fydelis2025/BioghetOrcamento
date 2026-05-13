<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Bazar.aspx.cs" MasterPageFile="~/Site.Master" Inherits="__Bazar__" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
    <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>CADASTRO DE BAZAR</h2>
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
                        <div class="col-lg-4 col-md-4">
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label1" runat="server">Tipo</asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbTipo" CssClass="form-control" runat="server" Height="30px" Width="120px"></asp:DropDownList>
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtTipo" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtTipo_Click" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label2" runat="server">Marca</asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbMarca" CssClass="form-control" runat="server" Height="30px" Width="130px"></asp:DropDownList>
                                        </td>
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtModelo" runat="server" Height="32px" ImageUrl="~/arquivos/img/10.png" Width="32px" OnClick="BtModelo_Click" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label3" runat="server">Modelo</asp:Label>
                                            <br />
                                            <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server"></asp:ScriptManager>
                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="CbModelo" 
                                                ServiceMethod="GetCompletionList" EnableCaching="true" 
                                                MinimumPrefixLength="1" CompletionSetCount="1" CompletionInterval="10" 
                                                runat="server" FirstRowSelected="false"></ajaxToolkit:AutoCompleteExtender>
                                            <asp:TextBox ID="CbModelo" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="300px"></asp:TextBox>
                                        </td>
                                        <td>

                                            <asp:Label ID="Label4" runat="server">Descrição peça</asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxDescricao" style="text-transform:uppercase;" CssClass="form-control" runat="server" Width="300px"></asp:TextBox>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table class="table">
                                <tbody>
                                    <tr>
                                        <td class="auto-style1">
                                            <asp:Label ID="Label5" runat="server">Part Number</asp:Label>
                                            <br />
                                            
                                            <asp:TextBox ID="TxPartNumber" CssClass="form-control" runat="server" Width="120px"></asp:TextBox>
                                            
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            <asp:Label ID="Label6" runat="server">N° Série</asp:Label>
                                            <asp:TextBox ID="TxSerie" CssClass="form-control" runat="server" Height="30px" Width="130px"></asp:TextBox>
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            <asp:Label ID="Label7" runat="server">Status</asp:Label>
                                            <asp:DropDownList ID="CbStatus" CssClass="form-control" runat="server" Width="200px">
                                                <asp:ListItem>NOVA TESTADA</asp:ListItem>
                                                <asp:ListItem>SEMI NOVA TESTADA</asp:ListItem>
                                                <asp:ListItem>VELHA TESTADA</asp:ListItem>
                                                <asp:ListItem>RUIM TIRAR PEÇA</asp:ListItem>
                                                <asp:ListItem>OUTROS</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>

                                            <asp:Label ID="Label8" runat="server">Valor</asp:Label>
                                            <asp:TextBox ID="TxValor" CssClass="form-control" runat="server" Height="30px" Width="80px"></asp:TextBox>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label9" runat="server">Prateleira</asp:Label>
                                            <asp:TextBox ID="TxPrateleira" CssClass="form-control" runat="server" Height="30px" Width="80px"></asp:TextBox>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label10" runat="server">Caixa</asp:Label>
                                            <asp:TextBox ID="TxCaixa" CssClass="form-control" runat="server" Height="30px" Width="80px"></asp:TextBox>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label11" runat="server">Compart.</asp:Label>
                                            <asp:TextBox ID="TxCompartimento" CssClass="form-control" runat="server" Height="30px" Width="80px"></asp:TextBox>

                                        </td>
                                        <td>

                                            <asp:Label ID="Label12" runat="server">Quantidade</asp:Label>
                                            <asp:TextBox ID="TxQuantidade" CssClass="form-control" runat="server" Height="30px" Width="80px"></asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <asp:Label ID="Label13" runat="server">Observação</asp:Label>
                                            
                                            <asp:TextBox ID="TxObs" CssClass="form-control" runat="server" Width="500px" Height="100px" TextMode="MultiLine"></asp:TextBox>
                                            
                                        </td>
                                        <td>

                                            <asp:ImageButton ID="BtIncluir" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" OnClick="BtIncluir_Click" Height="32px" Width="32px" />
                                            <br />
                                            <br />
                                            <asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" OnClick="BtSalvar_Click" Height="32px" Width="32px" /></td>
                                        <td>

                                            &nbsp;</td>
                                        <td>

                                            &nbsp;</td>
                                        <td>

                                            &nbsp;</td>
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
    <style type="text/css">
        .auto-style1 {
            width: 146px;
        }
    </style>
</asp:Content>



