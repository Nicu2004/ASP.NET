using System;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace WepASPProject.Account
{
    public partial class Register : System.Web.UI.Page
    {
        protected void btnRegisterAdmin_Click(object sender, EventArgs e)
        {

            string secretCode = "ADMIN2026";


            if (txtAdminCode.Text.Trim() != secretCode)
            {
                lblAdminMessage.Text = "Cod de securitate invalid!";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "INSERT INTO USERS_ADMIN (USERNAME, PASSWORD) VALUES (:u, :p)";
                OracleCommand cmd = new OracleCommand(sql, conn);

                cmd.Parameters.Add(new OracleParameter("u", txtAdminUser.Text));
                cmd.Parameters.Add(new OracleParameter("p", txtAdminPass.Text));

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Session["IsAdmin"] = txtAdminUser.Text;
                    Response.Redirect("~/Default.aspx");
                }
                catch (Exception ex)
                {
                    lblAdminMessage.Text = "Eroare: " + ex.Message;
                }
            }
        }
        protected void btnBackLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Account/Login.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}