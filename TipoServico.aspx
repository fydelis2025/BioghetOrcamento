<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TipoServico.aspx.cs" MasterPageFile="~/Site.Master" Inherits="_TipoServico_" %>


<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
     <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>CADASTRO DE APARELHOS QUE ATENDEMOS</h2>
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
                                            <asp:Label ID="LbDescricao" runat="server" Text="Descrição"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="TxDescricao" style="text-transform:uppercase;" runat="server" CssClass="form-control" Width="600px"></asp:TextBox>
                                        </td>
                                        
                                        <td>
                                            <br />
                                            <asp:ImageButton ID="BtNovo" runat="server" ImageUrl="~/arquivos/img/INCLUIR 32X32.fw.png" OnClick="BtNovo_Click" ToolTip="Novo" Width="32px" Height="32px"></asp:ImageButton>
                                            <asp:ImageButton ID="BtSalvar" runat="server" ImageUrl="~/arquivos/img/icone 32x32.fw.png" OnClick="BtSalvar_Click" ToolTip="Salvar" Width="32px" Height="32px"></asp:ImageButton>
                                            <br />
                                            <asp:ImageButton ID="BtConsultar" runat="server" ImageUrl="~/arquivos/img/10.png" OnClick="BtConsultar_Click" ToolTip="Salvar" Width="32px" Height="32px"></asp:ImageButton>
                                            <asp:ImageButton ID="BtExcluir" runat="server" ImageUrl="~/arquivos/img/9.png" OnClick="BtExcluir_Click" ToolTip="EXCLUIR" Width="32px" Height="32px"></asp:ImageButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:GridView ID="DgTipoServico" runat="server" CellPadding="20" ForeColor="#333333" GridLines="None" Width="945px" AllowPaging="True" ShowFooter="True" OnSelectedIndexChanged="DgTipoServico_SelectedIndexChanged" PageSize="50">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <Columns>
                                                    <asp:CommandField ButtonType="Image" SelectImageUrl="~/arquivos/img/select.png" ShowSelectButton="True" />
                                                </Columns>
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" ForeColor="#333333" Font-Bold="True" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />

                                            </asp:GridView>
                                            <!--<asp:SqlDataSource ID="_TipoServico" runat="server"></asp:SqlDataSource>!-->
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



