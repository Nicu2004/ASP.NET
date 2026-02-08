<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WepASPProject.Account.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-wrapper">
        <div class="procente-card" style="max-width: 400px;">
            <h2 class="form-title">Autentificare</h2>
            
            <div class="form-group">
                <label>Utilizator:</label>
                <asp:TextBox ID="txtUser" runat="server" CssClass="form-input" placeholder="Introduceți user-ul"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Parolă:</label>
                <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-input" placeholder="••••••••"></asp:TextBox>
            </div>

            <div style="margin-top: 30px; display: flex; flex-direction: column; gap: 10px;">
                <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" CssClass="btn-update" />
                
                <asp:Button ID="btnNoAccount" runat="server" Text="Nu ai cont? Înregistrează-te" 
                    OnClick="btnNoAccount_Click" CausesValidation="false" 
                    style="background: transparent; border: 1px solid #cbd5e1; color: #64748b; padding: 10px; border-radius: 6px; cursor: pointer; font-size: 13px;" />
            </div>

            <div class="message-zone">
                <asp:Label ID="lblMessage" runat="server" CssClass="status-label" ForeColor="Red"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>