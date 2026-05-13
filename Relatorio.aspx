<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Relatorio.aspx.cs" Inherits="BIOGHET.Relatorio" MasterPageFile="~/Site.Master" %>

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
            <div class="row text-center pad-top">
                  <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                      <div class="div-square">
                           <a href="Recibo.aspx" >
                                <i class="fa fa-circle-o-notch fa-5x"></i>
                                <h4>RECIBO</h4>
                            </a>
                      </div>
                      </div>
                <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                       <div class="div-square">
                           <a href="#" >
                                <i class="fa fa-circle-o-notch fa-5x"></i>
                                <h4>Declaração AP</h4>
                            </a>
                      </div>
                    </div>
                <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                       <div class="div-square">
                           <a href="#" >
                                <i class="fa fa-circle-o-notch fa-5x"></i>
                                <h4>Laudo Técnico</h4>
                            </a>
                      </div> 
                    </div>
                <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                      <div class="div-square">
                           <a href="RelatorioVendas.aspx" >
                                <i class="fa fa-circle-o-notch fa-5x"></i>
                                <h4>Vendas</h4>
                            </a>
                      </div>
                    </div>
                <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                      <div class="div-square">
                           <a href="#" >
                                <i class="fa fa-circle-o-notch fa-5x"></i>
                                <h4>Orcamento</h4>
                            </a>
                      </div>
                    </div>
                <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                      <div class="div-square">
                           <a href="EntregaAparelho.aspx" >
                                <i class="fa fa-circle-o-notch fa-5x"></i>
                                <h4>Entrega AP</h4>
                            </a>
                      </div>
                    </div>
                  </div> 
        </div>
    </div>
</asp:Content>


