using System;
using System.Web.UI;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace WepASPProject
{
    public partial class Site : System.Web.UI.MasterPage
    {


        string[] adImages = {
            "~/images/image1.png",
            "~/images/image2.png",
            "~/images/image3.png",
            "~/images/image4.png"
        };

        private static Random rnd = new Random();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsAdmin"] == null)
            {
                Menu1.Visible = false;
                Menu2.Visible = false;
                Button3.Visible = false;
                userTitle.InnerText = "Please Login In:";
            }
            else
            {
                Menu1.Visible = true;
                Menu2.Visible = true;
                Button3.Visible = true;
                userTitle.InnerText = "Proiect ASP .NET SALARIZARE - " + Session["IsAdmin"].ToString();
            }
            if (!IsPostBack)
            {
                UpdateClock();
                ShowRandomAd();
            }
        }

        protected void TimerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        protected void TimerAds_Tick(object sender, EventArgs e)
        {
            ShowRandomAd();
        }
        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss dd-MM-yyyy");
        }

        private void ShowRandomAd()
        {

            int index = rnd.Next(adImages.Length);

            Image0.ImageUrl = adImages[index];

            int index2 = rnd.Next(adImages.Length);
            Image1.ImageUrl = adImages[index2];
        }

        protected void NavigationMenu_MenuItemClick(object sender, System.Web.UI.WebControls.MenuEventArgs e)
        {

        }

        protected void Menu1_MenuItemClick(object sender, System.Web.UI.WebControls.MenuEventArgs e)
        {

        }

        protected void Menu2_MenuItemClick(object sender, System.Web.UI.WebControls.MenuEventArgs e)
        {

        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }

        protected void DataList1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Content/Salarizare.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Content/Procente.aspx");
        }

        protected void Menu1_MenuItemClick1(object sender, System.Web.UI.WebControls.MenuEventArgs e)
        {

        }
    }
}