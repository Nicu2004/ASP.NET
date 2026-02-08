using System;
using CrystalDecisions.CrystalReports.Engine;

namespace WepASPProject.Content
{
    public partial class Fluturasi : System.Web.UI.Page
    {
        ReportDocument rd = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsAdmin"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
            }
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                rd.Load(Server.MapPath("~/Fluturasi.rpt"));
                rd.SetDatabaseLogon("student", "student", "Nicu_VM", "");
                CrystalReportViewer1.ReportSource = rd;
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
          
            string searchName = txtSearch.Text.Trim();

            if (!string.IsNullOrEmpty(searchName))
            {
                rd.RecordSelectionFormula = "{ANGAJATI.NUME} = '" + searchName + "'";
            }

            CrystalReportViewer1.ReportSource = rd;
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            if (rd != null)
            {
                rd.Close();
                rd.Dispose();
            }
        }
    }
}