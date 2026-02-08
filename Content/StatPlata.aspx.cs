using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Web.UI.WebControls;

namespace WepASPProject.Content
{
    public partial class StatPlata : System.Web.UI.Page
    {
        ReportDocument rd = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                rd.Load(Server.MapPath("~/StatPlata.rpt"));
                rd.SetDatabaseLogon("student", "student", "Nicu_VM", "");

                CrystalReportViewer1.ReportSource = rd;
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + ex.Message);
            }
        }

        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                string luna = DateTime.Now.ToString("MMMM_yyyy");
                string infoUser = TextBox1.Text.Replace(" ", "_");
                string fileName = $"Stat_Plata_{luna}_{infoUser}.pdf";

                rd.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, fileName);
            }
            catch (Exception ex)
            {
                Response.Write("Export Error: " + ex.Message);
            }
        }
    }
}