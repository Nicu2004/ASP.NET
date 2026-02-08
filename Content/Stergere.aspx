<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Stergere.aspx.cs" Inherits="WepASPProject.Content.Sterge" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-wrapper">
        <div class="procente-card" style="max-width: 900px;"> <h2 class="form-title">Gestionare și Ștergere Angajați</h2>

            <div class="search-section">
                <div class="search-box">
                    <asp:Label ID="Label1" runat="server" Text="Căutare nume:" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-input-styled" 
                        AutoPostBack="true" OnTextChanged="TextBox1_TextChanged" placeholder="Introduceți numele..."></asp:TextBox>
                </div>
                <h3 id="infotext" runat="server" class="results-count">Rezultate găsite</h3>
            </div>

            <div class="grid-container">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="ID" DataSourceID="SqlDataSource2" OnRowDataBound="GridView1_RowDataBound"
                    CssClass="royal-grid" GridLines="None">
                    <Columns>
                        <asp:CommandField ShowDeleteButton="True" DeleteText="Șterge" HeaderText="Acțiune" 
                            ControlStyle-CssClass="btn-delete" />
                        <asp:BoundField DataField="NUME" HeaderText="Nume" />
                        <asp:BoundField DataField="PRENUME" HeaderText="Prenume" />
                        <asp:BoundField DataField="FUNCTIE" HeaderText="Funcție" />
                        <asp:BoundField DataField="SALAR_BAZA" HeaderText="Salariu Bază" DataFormatString="{0:N0} RON" />
                    </Columns>
                    <HeaderStyle CssClass="grid-header" />
                    <RowStyle CssClass="grid-row" />
                    <AlternatingRowStyle CssClass="grid-row-alt" />
                </asp:GridView>
            </div>
        </div>
    </div>

    <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:ConnectionString.ProviderName %>" 
        SelectCommand="SELECT * FROM STUDENT.ANGAJATI WHERE UPPER(NUME) LIKE UPPER(:cautare) || '%'" 
        DeleteCommand="DELETE FROM STUDENT.ANGAJATI WHERE ID = :ID">
        <SelectParameters>
            <asp:ControlParameter ControlID="TextBox1" Name="cautare" PropertyName="Text" 
                Type="String" DefaultValue="%" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
