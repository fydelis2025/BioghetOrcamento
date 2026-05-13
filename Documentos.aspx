<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Documentos.aspx.cs" MasterPageFile="~/Site.Master" Inherits="Documentos_Documentos" %>


<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
 <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>VISUALIZAR / BAIXAR DOCUMENTOS E APLICATIVOS</h2>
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
            <div class="form-group">
                    <div class="row">
                        <div class="col-lg-4 col-md-4">
                            <table class="table">
                                <tr class="success">
                                    <td>
                                        <asp:Label ID="Label1" Text="Visualizar Documentos" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label2" Text="Baixar Documetnos" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label3" Text="Baixar Aplicativos" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="warning">
                                    <td>
                                        <asp:TreeView ID="Docs" CssClass="form-control" runat="server" ImageSet="XPFileExplorer" NodeIndent="15" OnSelectedNodeChanged="Docs_SelectedNodeChanged">
                                        <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" />
                                        <Nodes>
                                            <asp:TreeNode Text="WORD" Value="WORD">
                                                <asp:TreeNode Text="BIOGHET ORDEM-SERVICO" Value="BIOGHET ORDEM-SERVICO"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE APARELHO Notebook" Value="DECLARAÇÃO DE VENDA DE APARELHO Notebook"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE APARELHO celular" Value="DECLARAÇÃO DE VENDA DE APARELHO celular"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE AP-ELETRONICO" Value="DECLARAÇÃO DE VENDA DE AP-ELETRONICO"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE COMPUTADOR" Value="DECLARAÇÃO DE VENDA DE COMPUTADOR"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE TELEVISAO" Value="DECLARAÇÃO DE VENDA DE TELEVISAO"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-2233" Value="ORCAMENTO TELECENTRO-2233"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-22333" Value="ORCAMENTO TELECENTRO-22333"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-JAPONES" Value="ORCAMENTO TELECENTRO-JAPONES"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-JAPONES1" Value="ORCAMENTO TELECENTRO-JAPONES1"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO-ANALISE-ELETRONICA" Value="ORCAMENTO-ANALISE-ELETRONICA"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO-TJ-EMPRESA" Value="ORCAMENTO-TJ-EMPRESA"></asp:TreeNode>
                                                <asp:TreeNode Text="EMPRESTIMO DE CELULAR" Value="EMPRESTIMO DE CELULAR"></asp:TreeNode>
                                            </asp:TreeNode>
                                            <asp:TreeNode Text="EXCEL" Value="EXCEL">
                                                <asp:TreeNode Text="PAGAMENTO" Value="PAGAMENTO"></asp:TreeNode>
                                                <asp:TreeNode Text="RECIBOS" Value="RECIBOS"></asp:TreeNode>
                                            </asp:TreeNode>
                                        </Nodes>
                                        <NodeStyle Font-Names="Tahoma" Font-Size="8pt" ForeColor="Black" HorizontalPadding="2px" NodeSpacing="0px" VerticalPadding="2px" />
                                        <ParentNodeStyle Font-Bold="False" />
                                        <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px" VerticalPadding="0px" />
                                    </asp:TreeView>    
                                    </td>
                                    <td>
                                        <asp:TreeView ID="Docs0" CssClass="form-control" runat="server" ImageSet="XPFileExplorer" NodeIndent="15">
                                        <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" />
                                        <Nodes>
                                            <asp:TreeNode Text="WORD" Value="WORD">
                                                <asp:TreeNode Text="BIOGHET ORDEM-SERVICO" Value="BIOGHET ORDEM-SERVICO" NavigateUrl="~/Documentos/BIOGHET ORDEM-SERVICO.doc"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE APARELHO Notebook" Value="DECLARAÇÃO DE VENDA DE APARELHO Notebook" NavigateUrl="~/Documentos/DECLARAÇÃO DE VENDA DE APARELHO Notebook.docx"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE APARELHO celular" Value="DECLARAÇÃO DE VENDA DE APARELHO celular" NavigateUrl="~/Documentos/DECLARAÇÃO DE VENDA DE APARELHO celular.docx"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE AP-ELETRONICO" Value="DECLARAÇÃO DE VENDA DE AP-ELETRONICO" NavigateUrl="~/Documentos/DECLARAÇÃO DE VENDA DE AP-ELETRONICO.docx"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE COMPUTADOR" Value="DECLARAÇÃO DE VENDA DE COMPUTADOR" NavigateUrl="~/Documentos/DECLARAÇÃO DE VENDA DE COMPUTADOR.docx"></asp:TreeNode>
                                                <asp:TreeNode Text="DECLARAÇÃO DE VENDA DE TELEVISAO" Value="DECLARAÇÃO DE VENDA DE TELEVISAO" NavigateUrl="~/Documentos/DECLARAÇÃO DE VENDA DE TELEVISAO.docx"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-2233" Value="ORCAMENTO TELECENTRO-2233" NavigateUrl="~/Documentos/ORCAMENTO TELECENTRO-2233.doc"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-22333" Value="ORCAMENTO TELECENTRO-22333" NavigateUrl="~/Documentos/ORCAMENTO TELECENTRO-22333.doc"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-JAPONES" Value="ORCAMENTO TELECENTRO-JAPONES" NavigateUrl="~/Documentos/ORCAMENTO TELECENTRO-JAPONES.doc"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO TELECENTRO-JAPONES1" Value="ORCAMENTO TELECENTRO-JAPONES1" NavigateUrl="~/Documentos/ORCAMENTO TELECENTRO-JAPONES1.doc"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO-ANALISE-ELETRONICA" Value="ORCAMENTO-ANALISE-ELETRONICA" NavigateUrl="~/Documentos/ORCAMENTO-ANALISE-ELETRONICA.docx"></asp:TreeNode>
                                                <asp:TreeNode Text="ORCAMENTO-TJ-EMPRESA" Value="ORCAMENTO-TJ-EMPRESA" NavigateUrl="~/Documentos/ORCAMENTO-TJ-EMPRESA.docx"></asp:TreeNode>
                                                <asp:TreeNode NavigateUrl="~/Documentos/EMPRESTIMO DE CELULAR.rtf" Text="EMPRESTIMO DE CELULAR" Value="EMPRESTIMO DE CELULAR"></asp:TreeNode>
                                            </asp:TreeNode>
                                            <asp:TreeNode Text="EXCEL" Value="EXCEL">
                                                <asp:TreeNode Text="PAGAMENTO" Value="PAGAMENTO"></asp:TreeNode>
                                                <asp:TreeNode Text="RECIBOS" Value="RECIBOS"></asp:TreeNode>
                                            </asp:TreeNode>
                                        </Nodes>
                                        <NodeStyle Font-Names="Tahoma" Font-Size="8pt" ForeColor="Black" HorizontalPadding="2px" NodeSpacing="0px" VerticalPadding="2px" />
                                        <ParentNodeStyle Font-Bold="False" />
                                        <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px" VerticalPadding="0px" />
                                    </asp:TreeView>    
                                    </td>
                                    <td>
                                        <asp:TreeView ID="Docs1" CssClass="form-control" runat="server" ImageSet="XPFileExplorer" NodeIndent="15">
                                        <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" />
                                        <Nodes>
                                            <asp:TreeNode Text="APLICATIVOS" Value="WORD">
                                                <asp:TreeNode Text="WINRAR 32bit" Value="WINRAR 32bit" NavigateUrl="https://www.rarlab.com/rar/wrar571br.exe"></asp:TreeNode>
                                                <asp:TreeNode Text="WINRAR 64bit" Value="WINRAR 64bit" NavigateUrl="https://www.rarlab.com/rar/winrar-x64-571br.exe"></asp:TreeNode>
                                                <asp:TreeNode Text="NETFRAMEWORK 4.7" Value="NETFRAMEWORK 4.7" NavigateUrl="https://www.microsoft.com/pt-br/download/confirmation.aspx?id=56116"></asp:TreeNode>
                                                <asp:TreeNode Text="CLR TIPES 12" Value="CLR TIPES 12" NavigateUrl="https://www.microsoft.com/pt-br/download/details.aspx?id=35580"></asp:TreeNode>
                                                <asp:TreeNode Text="REPORT VIEWER 12" Value="REPORT VIEWER 12" NavigateUrl="https://www.microsoft.com/pt-br/download/confirmation.aspx?id=35747"></asp:TreeNode>
                                            </asp:TreeNode>
                                        </Nodes>
                                        <NodeStyle Font-Names="Tahoma" Font-Size="8pt" ForeColor="Black" HorizontalPadding="2px" NodeSpacing="0px" VerticalPadding="2px" />
                                        <ParentNodeStyle Font-Bold="False" />
                                        <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px" VerticalPadding="0px" />
                                    </asp:TreeView>    
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                            </table>
                            
                        </div>
                    </div>
            </div>
        </div>
    </div>
</asp:Content>



