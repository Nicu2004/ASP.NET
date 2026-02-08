using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WepASPProject.Content
{
    public partial class Sterge : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = TextBox1.Text.Trim();

            if (!string.IsNullOrEmpty(searchText))
            {
                GridView1.DataSourceID = "SqlDataSource2";

                GridView1.Visible = true;
                GridView1.Visible = true;

                GridView1.DataBind();

                if (GridView1.Rows.Count == 0)
                {
                    infotext.InnerText = "Nu s-au găsit rezultate pentru '" + searchText + "'.";
                    infotext.Style["color"] = "red";
                }
                else
                {
                    infotext.InnerText = "Rezultate găsite pentru: " + searchText;
                    infotext.Style["color"] = "green";
                }
            }
            else
            {
                GridView1.Visible = false;
                infotext.InnerText = "Introduceți un nume pentru căutare.";
                infotext.Style["color"] = "black";
            }
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                foreach (Control c in e.Row.Cells[0].Controls)
                {
                    if (c is LinkButton lb && lb.CommandName == "Delete")
                    {
                        lb.OnClientClick = "return confirm('Sigur dorești să ștergi acest angajat?');";
                    }
                }
            }
        }
    }
}