<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TarifasOrcamento.aspx.cs" MasterPageFile="~/Site.Master" Inherits="TarifasOrcamento" %>


<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
      <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>TARIFAS ORÇAMENTO</h2>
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
                                            <asp:Label ID="Label1" Text="Tipo" runat="server"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbTipo" CssClass="form-control" Width="200px" Height="30px" runat="server"></asp:DropDownList>
                                        </td>

                                        <td>
                                            <asp:Label ID="Label2" Text="Defeito" runat="server"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="CbDefeito" CssClass="form-control" Width="250px" Height="30px" runat="server"></asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label3" Text="Porcentagem" runat="server"></asp:Label>
                                            <br />
                                            <div class="input-group">
                                                <span class="input-group-addon">$</span>
                                                <asp:TextBox ID="TxPorcentagem" CssClass="form-control" Height="30px" runat="server"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                             <asp:ImageButton ID="BtIncluir" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" runat="server" ToolTip="INCLUIR" Height="32px" Width="32px" OnClick="BtIncluir_Click" />
                                            &nbsp; <asp:ImageButton ID="BtSalvar" ImageUrl="~/arquivos/img/icone 32x32.fw.png" runat="server" ToolTip="SALVAR" Height="32px" Width="32px" OnClick="BtSalvar_Click" />
                                            <br />
                                            <asp:ImageButton ID="BtConsultar" ImageUrl="~/arquivos/img/lupa32x32.fw.png" runat="server" ToolTip="CONSULTAR" Height="32px" Width="32px" OnClick="BtConsultar_Click" />

                                        &nbsp;<asp:ImageButton ID="BtExcluir" ImageUrl="~/arquivos/img/9.png" runat="server" ToolTip="EXCLUIR" Height="32px" Width="32px" OnClick="BtExcluir_Click" />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <asp:GridView ID="DgConsulta" runat="server" AllowPaging="True" CellPadding="20" CellSpacing="7" ForeColor="#333333" GridLines="None" ShowFooter="True" Width="1119px" PageSize="50" OnSelectedIndexChanged="DgConsulta_SelectedIndexChanged">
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
                                            <!--<asp:SqlDataSource ID="Consulta" runat="server"></asp:SqlDataSource>!-->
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



