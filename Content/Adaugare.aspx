<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Adaugare.aspx.cs" Inherits="WepASPProject.Content.Adaugare" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-wrapper">
        <div class="procente-card" style="max-width: 550px;">
            <h2 class="form-title">Adăugare Angajat Nou</h2>

            <div class="form-group-inline">
                <asp:Label ID="Label1" runat="server" Text="Nume" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-group-inline">
                <asp:Label ID="Label2" runat="server" Text="Prenume" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-group-inline">
                <asp:Label ID="Label3" runat="server" Text="Funcție" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-group-inline">
                <asp:Label ID="Label4" runat="server" Text="Salariu de bază" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox4" runat="server" TextMode="Number" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-group-inline">
                <asp:Label ID="Label5" runat="server" Text="Spor (%)" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox5" runat="server" TextMode="Number" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-group-inline">
                <asp:Label ID="Label6" runat="server" Text="Premii Brute" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox6" runat="server" TextMode="Number" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-group-inline">
                <asp:Label ID="Label7" runat="server" Text="Rețineri" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox7" runat="server" TextMode="Number" CssClass="form-input-styled"></asp:TextBox>
            </div>

            <div class="form-action-area">
                <asp:Label ID="Label8" runat="server" Text="" CssClass="status-message"></asp:Label>
                <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Adaugă Angajat" CssClass="btn-update" />
            </div>
        </div>
    </div>
</asp:Content>
