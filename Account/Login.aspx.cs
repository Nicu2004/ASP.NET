using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WepASPProject.Account
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT COUNT(*) FROM USERS_ADMIN WHERE USERNAME = :usr AND PASSWORD = :pass";
                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.Parameters.Add("user", txtUser.Text);
                cmd.Parameters.Add("pass", txtPass.Text);

                try
                {
                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        Session["IsAdmin"] = txtUser.Text;
                        Response.Redirect("~/Default.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "Utilizator sau parola incorecta!";
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Eroare la conectare: " + ex.Message;
                }
            }
        }

        protected void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnNoAccount_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Account/Register.aspx");
        }
    }
}