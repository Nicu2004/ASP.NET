<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Procente.aspx.cs" Inherits="WepASPProject.Content.Procente" EnableEventValidation="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-wrapper">
        <div class="procente-card">
            <h2 class="form-title">Setări Procente Impozite</h2>

            <div id="passID" runat="server" class="auth-section">
                <label>Parolă Administrator:</label>
                <div class="input-group">
                    <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-input"></asp:TextBox>
                    <asp:Button ID="Button1" runat="server" OnClick="verifyPassword" Text="Verifică" CssClass="btn-verify" />
                </div>
            </div>

            <asp:Panel ID="pnlUpdate" runat="server" Visible="false" CssClass="update-section">
                <div class="form-group">
                    <label>Nou CAS (%)</label>
                    <asp:TextBox ID="txtCAS" runat="server" CssClass="form-input"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Nou CASS (%)</label>
                    <asp:TextBox ID="txtCASS" runat="server" CssClass="form-input"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Nou IMPOZIT (%)</label>
                    <asp:TextBox ID="txtImpozit" runat="server" CssClass="form-input"></asp:TextBox>
                </div>
                <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Actualizează Procente" CssClass="btn-update" />
            </asp:Panel>

            <div class="message-zone">
                <asp:Label ID="Label1" runat="server" Text="" CssClass="status-label"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>

