<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="WepASPProject.Account.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-wrapper">
        <div class="procente-card" style="max-width: 450px;">
            <h2 class="form-title">Înregistrare Admin Nou</h2>
            
            <p style="text-align:center; color: #64748b; font-size: 0.9rem; margin-bottom: 25px;">
                Creați un cont de administrator pentru gestionarea sistemului de salarizare.
            </p>

            <div class="form-group">
                <label>Utilizator Admin:</label>
                <asp:TextBox ID="txtAdminUser" runat="server" CssClass="form-input" placeholder="Alegeți un username"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Parolă:</label>
                <asp:TextBox ID="txtAdminPass" runat="server" TextMode="Password" CssClass="form-input" placeholder="••••••••"></asp:TextBox>
            </div>

            <div class="form-group" style="background-color: #f1f5f9; padding: 15px; border-radius: 8px; border-left: 4px solid #f59e0b;">
                <label style="color: #92400e;">Cod Securitate Autorizare:</label>
                <asp:TextBox ID="txtAdminCode" runat="server" CssClass="form-input" placeholder="Introduceți codul de acces"></asp:TextBox>
            </div>

            <div style="margin-top: 30px; display: flex; flex-direction: column; gap: 10px;">
                <asp:Button ID="btnRegisterAdmin" runat="server" Text="Creează Admin" OnClick="btnRegisterAdmin_Click" CssClass="btn-update" />
                
                <asp:Button ID="btnBackLogin" runat="server" Text="Înapoi la Login" 
                    OnClick="btnBackLogin_Click" CausesValidation="false" 
                    style="background: transparent; border: 1px solid #cbd5e1; color: #64748b; padding: 10px; border-radius: 6px; cursor: pointer; font-size: 13px;" />
            </div>

            <div class="message-zone">
                <asp:Label ID="lblAdminMessage" runat="server" CssClass="status-label" ForeColor="Red"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>