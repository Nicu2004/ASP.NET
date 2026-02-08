using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WepASPProject.Content
{
    public partial class Actualizare : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            // 1. daca exista text de la user
            if (!string.IsNullOrEmpty(TextBox1.Text))
            {
                // 2. se foloseste LIKE statement pentru sql ca sa fie gasite date care contin ce introduce userul
                GridView1.DataSourceID = "SqlDataSource2";

                // 3. refresh the data show
                GridView1.DataBind();

                // 4. verify if data is been found by the user
                // 4. verify if data is been found by the users
                if (GridView1.Rows.Count == 0)
                {
                    infotext.InnerText = "Nu s-au gasit rezultate pentru '" + TextBox1.Text + "'.";
                    infotext.Style["color"] = "red";
                }
                else
                {
                    infotext.InnerText = "Au fost gasite " + GridView1.Rows.Count + " inregistrari.";
                    infotext.Style["color"] = "green";
                }
            }
            else //daca nu, se merge pe lista completa
            {
                GridView1.DataSourceID = "SqlDataSource1";
                infotext.InnerText = "Toate inregistrarile";
                infotext.Style["color"] = "green";
                GridView1.DataBind();
            }
        }
        public void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //daca este rand de date
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                int id = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ID"));
                string nume = DataBinder.Eval(e.Row.DataItem, "NUME").ToString();
                string prenume = DataBinder.Eval(e.Row.DataItem, "PRENUME").ToString();
                string functie = DataBinder.Eval(e.Row.DataItem, "FUNCTIE").ToString();
                int salarBaza = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "SALAR_BAZA"));
                int spor = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "SPOR"));
                int premii = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PREMII_BRUTE"));
                int retineri = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RETINERI"));

                User u = new User(id, nume, prenume, functie, salarBaza, spor, premii, retineri);

                e.Row.Cells[9].Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "TOTAL_BRUT")).ToString("N0");
                e.Row.Cells[10].Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CAS")).ToString("N0");
                e.Row.Cells[11].Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CASS")).ToString("N0");
                e.Row.Cells[12].Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "BRUT_IMPOZITABIL")).ToString("N0");
                e.Row.Cells[13].Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IMPOZIT")).ToString("N0");
                e.Row.Cells[14].Text = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "VIRAT_CARD")).ToString("N0");     
            }
        }
    }
}