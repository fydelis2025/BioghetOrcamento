<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" MasterPageFile="~/Logon.master" Inherits="_Logon_" %>

<asp:Content ID="Content1" runat="server" contentplaceholderid="ContentPlaceHolder1">
    <div class="limiter">
		<div class="container-login100" style="background-image: url('arqlogon/images/bioghet.jpg');">
			<div class="wrap-login100">
				<span class="login100-form-logo">
					<i class="zmdi zmdi-landscape"></i>
				</span>

				<span class="login100-form-title p-b-34 p-t-27">
					Log in
				</span>

				<div class="wrap-input100 validate-input" data-validate = "Enter Usuario">
					<asp:TextBox ID="TxUsername" style="text-transform:uppercase;" runat="server" class="input100" type="text" name="username" placeholder="Username"></asp:TextBox>
					<span class="focus-input100" data-placeholder="&#xf207;"></span>
				</div>

                <div class="wrap-input100 validate-input" data-validate = "Enter Filial">
					<asp:DropDownList ID="CbFilial" runat="server" CssClass="form-control"></asp:DropDownList>
					<span class="focus-input100" data-placeholder="&#xf207;"></span>
				</div>

				<div class="wrap-input100 validate-input" data-validate="Enter Senha">
					<asp:TextBox ID="TxPassword" runat="server" class="input100" type="password" name="pass" placeholder="Password"></asp:TextBox>
					<span class="focus-input100" data-placeholder="&#xf191;"></span>
				</div>

				<div class="contact100-form-checkbox">
					<input class="input-checkbox100" id="ckb1" type="checkbox" name="remember-me">
					<label class="label-checkbox100" for="ckb1">
						Lembrar-me
					</label>
				</div>

				<div class="container-login100-form-btn">
					<asp:Button ID="BtLogar" Text="Logar" runat="server" class="login100-form-btn" OnClick="BtLogar_Click"> </asp:Button>
				</div>

				<div class="text-center p-t-90">
					<a class="txt1" href="#">
						Esqueceu sua senha?
					</a>
				</div>
			</div>
		</div>
	</div>
</asp:Content>


