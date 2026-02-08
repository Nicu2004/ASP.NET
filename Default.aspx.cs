using System;
using WepASPProject.Content;

namespace WepASPProject
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["IsAdmin"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
            }

            if (!IsPostBack)
            {
                PopulateUserData();
                valImpozit.InnerHtml = ProcenteController.Instance.GetImpozit();
                valCASS.InnerHtml = ProcenteController.Instance.GetCASS();
                valCAS.InnerHtml = ProcenteController.Instance.GetCAS();
            }
        }

        private void PopulateUserData()
        {
            if (Session["IsAddmin"] != null)
            {
                User u = (User)Session["IsAddmin"];

                var masterTitle = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("userTitle");
                if (masterTitle != null)
                {
                    masterTitle.InnerText = "PROIECT ASP.NET SALARIZARE - " + u.nume + " " + u.prenume;
                }
            }
        }
    }
}