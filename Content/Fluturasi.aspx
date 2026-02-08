<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Fluturasi.aspx.cs" Inherits="WepASPProject.Content.Fluturasi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

    <div style="padding: 20px; border-bottom: 1px solid #ccc; margin-bottom: 20px;">
        <h3>Cautare Fluturaș Angajat</h3>
        Nume Angajat: <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Introduceți numele..."></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Caută și Afișează" OnClick="btnSearch_Click" />
    </div>

    <div>
        <CR:CrystalReportViewer 
            ID="CrystalReportViewer1" 
            runat="server" 
            AutoDataBind="true" 
            ToolPanelView="None" 
            HasCrystalLogo="False" 
            Width="100%" />
    </div>
</asp:Content>
