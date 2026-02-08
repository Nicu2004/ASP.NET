<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Actualizare.aspx.cs" Inherits="WepASPProject.Content.Actualizare" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-wrapper">
        <div class="procente-card" style="max-width: 1200px; width: 95%;">
            <h2 class="form-title">Actualizare Date Angajați</h2>

            <div class="search-section">
                <div class="search-box">
                    <asp:Label ID="Label1" runat="server" Text="Căutare nume:" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-input-styled"
                        AutoPostBack="true" OnTextChanged="TextBox1_TextChanged" placeholder="Căutare..."></asp:TextBox>
                </div>
                <h3 id="infotext" runat="server" class="results-count">ITEME GASITE</h3>
            </div>

            <div class="grid-container">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                    OnRowDataBound="GridView1_RowDataBound" DataKeyNames="ID" 
                    DataSourceID="SqlDataSource1" CssClass="royal-grid" GridLines="None">

                    <Columns>
                        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                            EditText="Edit" DeleteText="Șterge"
                            UpdateText="Salvează" CancelText="Anulează"
                            HeaderText="Acțiuni" ControlStyle-CssClass="grid-action-btn" />

                        <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" SortExpression="ID" />
                        <asp:BoundField DataField="NUME" HeaderText="NUME" SortExpression="NUME" />
                        <asp:BoundField DataField="PRENUME" HeaderText="PRENUME" SortExpression="PRENUME" />
                        <asp:BoundField DataField="FUNCTIE" HeaderText="FUNCTIE" SortExpression="FUNCTIE" />
                        <asp:BoundField DataField="SALAR_BAZA" HeaderText="SALAR_BAZA" SortExpression="SALAR_BAZA" />
                        <asp:BoundField DataField="SPOR" HeaderText="SPOR" SortExpression="SPOR" />
                        <asp:BoundField DataField="PREMII_BRUTE" HeaderText="PREMII_BRUTE" SortExpression="PREMII_BRUTE" />
                        <asp:BoundField DataField="RETINERI" HeaderText="RETINERI" SortExpression="RETINERI" />

                        <%-- Calculated Fields (ReadOnly) --%>
                        <asp:BoundField DataField="TOTAL_BRUT" HeaderText="TOTAL_BRUT" ReadOnly="True" />
                        <asp:BoundField DataField="CAS" HeaderText="CAS" ReadOnly="True" />
                        <asp:BoundField DataField="CASS" HeaderText="CASS" ReadOnly="True" />
                        <asp:BoundField DataField="BRUT_IMPOZITABIL" HeaderText="BRUT_IMPOZITABIL" ReadOnly="True" />
                        <asp:BoundField DataField="IMPOZIT" HeaderText="IMPOZIT" ReadOnly="True" />
                        <asp:BoundField DataField="VIRAT_CARD" HeaderText="VIRAT_CARD" ReadOnly="True" ItemStyle-CssClass="font-bold color-royal" />
                    </Columns>

                    <HeaderStyle CssClass="grid-header" />
                    <RowStyle CssClass="grid-row" />
                    <AlternatingRowStyle CssClass="grid-row-alt" />
                    <EditRowStyle CssClass="grid-edit-row" />
                </asp:GridView>
            </div>
        </div>
    </div>

    <asp:SqlDataSource ID="SqlDataSource1" runat="server"
        ConnectionString="<%$ ConnectionStrings:ConnectionString %>"
        ProviderName="<%$ ConnectionStrings:ConnectionString.ProviderName %>"
        SelectCommand="SELECT * FROM STUDENT.ANGAJATI"
        UpdateCommand="UPDATE STUDENT.ANGAJATI SET NUME = :NUME, PRENUME = :PRENUME, FUNCTIE = :FUNCTIE, SALAR_BAZA = :SALAR_BAZA, SPOR = :SPOR, PREMII_BRUTE = :PREMII_BRUTE, RETINERI = :RETINERI WHERE ID = :ID"
        DeleteCommand="DELETE FROM STUDENT.ANGAJATI WHERE ID = :ID">
        <UpdateParameters>
            <asp:Parameter Name="NUME" Type="String" />
            <asp:Parameter Name="PRENUME" Type="String" />
            <asp:Parameter Name="FUNCTIE" Type="String" />
            <asp:Parameter Name="SALAR_BAZA" Type="Decimal" />
            <asp:Parameter Name="SPOR" Type="Decimal" />
            <asp:Parameter Name="PREMII_BRUTE" Type="Decimal" />
            <asp:Parameter Name="RETINERI" Type="Decimal" />
            <asp:Parameter Name="ID" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlDataSource2" runat="server"
        ConnectionString="<%$ ConnectionStrings:ConnectionString %>"
        ProviderName="<%$ ConnectionStrings:ConnectionString.ProviderName %>"
        SelectCommand="SELECT * FROM STUDENT.ANGAJATI WHERE UPPER(NUME) LIKE UPPER(:cautare) || '%'"
        UpdateCommand="UPDATE STUDENT.ANGAJATI SET NUME = :NUME, PRENUME = :PRENUME, FUNCTIE = :FUNCTIE, SALAR_BAZA = :SALAR_BAZA, SPOR = :SPOR, PREMII_BRUTE = :PREMII_BRUTE, RETINERI = :RETINERI WHERE ID = :ID"
        DeleteCommand="DELETE FROM STUDENT.ANGAJATI WHERE ID = :ID">
        <SelectParameters>
            <asp:ControlParameter ControlID="TextBox1" Name="cautare" PropertyName="Text" Type="String" DefaultValue="%" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="NUME" Type="String" />
            <asp:Parameter Name="PRENUME" Type="String" />
            <asp:Parameter Name="FUNCTIE" Type="String" />
            <asp:Parameter Name="SALAR_BAZA" Type="Decimal" />
            <asp:Parameter Name="SPOR" Type="Decimal" />
            <asp:Parameter Name="PREMII_BRUTE" Type="Decimal" />
            <asp:Parameter Name="RETINERI" Type="Decimal" />
            <asp:Parameter Name="ID" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
</asp:Content>
