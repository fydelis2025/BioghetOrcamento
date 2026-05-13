<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Consultas.aspx.cs" Inherits="BIOGHET.Consultas" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="OPCAO">
        <div id="page-wrapper">
        <div id="page-inner">
            <div class="row">
                <div class="col-lg-12">
                    <h2>CONSULTAS</h2>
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
                        <a href="Consultas/ViwerProdutos.aspx" >
                            <i class="fa fa-circle-o-notch fa-5x"></i>
                            <h4>PRODUTOS</h4>
                        </a>
                    </div>
            </div>
            <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                <div class="div-square">
                    <a href="Consultas/ViewerOrcamento.aspx" >
                        <i class="fa fa-circle-o-notch fa-5x"></i>
                        <h4>ORÇAMENTO</h4>
                    </a>
                </div>
            </div> 
            <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                <div class="div-square">
                    <a href="Consultas/ViewerModelos.aspx" >
                        <i class="fa fa-circle-o-notch fa-5x"></i>
                        <h4>APARELHOS</h4>
                    </a>
                </div>
            </div>
            <div class="col-lg-2 col-md-2 col-sm-2 col-xs-6">
                <div class="div-square">
                    <a href="Consultas/ViewerBazar.aspx" >
                        <i class="fa fa-circle-o-notch fa-5x"></i>
                        <h4>BAZAR</h4>
                    </a>
                </div>
            </div> 
        </div>
    </div>
</asp:Content>


