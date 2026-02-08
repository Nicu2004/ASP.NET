<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WepASPProject.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="color: #1e293b; line-height: 1.6;">
        <h2 style="color: #1e40af; border-bottom: 2px solid #e2e8f0; padding-bottom: 10px;">Manual de Operare · Gestiune Resurse Umane
        </h2>

        <p style="margin-top: 20px; font-size: 1.1rem;">
            Vă urăm bun venit în platforma digitală de salarizare. Această soluție a fost dezvoltată pentru a eficientiza procesarea veniturilor angajaților, asigurând conformitatea deplină cu normele fiscale actuale din România.
       
        </p>

        <h3 style="color: #334155; margin-top: 30px;">Module și Facilități:</h3>
        <ul style="list-style-type: none; padding: 0;">
            <li style="margin-bottom: 15px; padding-left: 10px; border-left: 4px solid #3b82f6;">
                <strong>Management Personal:</strong> Administrarea completă a bazei de date (înregistrare, modificare sau eliminare profile angajați).
            </li>
            <li id="liProcesareFinanciara" runat="server" style="margin-bottom: 15px; padding-left: 10px; border-left: 4px solid #3b82f6;">
                <strong>Procesare Financiară:</strong> Automatizarea algoritmului de calcul pentru <em>Venitul Brut</em>, 
                    reținerile de <em>CAS (<span id="valCAS" runat="server">25</span>%)</em>, 
                        <em>CASS (<span id="valCASS" runat="server">10</span>%)</em> și 
                <em>Impozitul pe venit (<span id="valImpozit" runat="server">10</span>%)</em>.
            </li>
            <li style="margin-bottom: 15px; padding-left: 10px; border-left: 4px solid #3b82f6;">
                <strong>Documentație și Output:</strong> Generarea rapoartelor oficiale și a statelor de plată centralizate.
            </li>
        </ul>

        <div style="background-color: #eff6ff; border-radius: 8px; border: 1px solid #bfdbfe; padding: 20px; margin-top: 30px; color: #1e3a8a;">
            <h4 style="margin-top: 0;">Sinteză Calcul Salarial:</h4>
            <p style="margin-bottom: 0;">
                Algoritmul aplicat urmează structura legală:
                <br />
                <strong>Rest de plată</strong> = Venit Brut - (CAS + CASS + Impozit) - Alte Rețineri.
           
            </p>
        </div>
    </div>
</asp:Content>
