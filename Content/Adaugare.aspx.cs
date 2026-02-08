using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WepASPProject.Content
{
    public partial class Adaugare : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsAdmin"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
            }
        }
        protected void Button4_Click(object sender, EventArgs e)
        {

            string nume = TextBox1.Text.Trim();
            string prenume = TextBox2.Text.Trim();
            string functie = TextBox3.Text.Trim();

            if (string.IsNullOrEmpty(nume) || string.IsNullOrEmpty(prenume) || string.IsNullOrEmpty(functie))
            {
                Label8.Text = "Exista campuri goale";
                return;
            }

            int.TryParse(TextBox4.Text, out int salar_baza);
            if (salar_baza < 0) salar_baza = 0;

            int.TryParse(TextBox5.Text, out int spor);
            if (spor < 0) spor = 0;

            int.TryParse(TextBox6.Text, out int premii_brute);
            if (premii_brute < 0) premii_brute = 0;

            int.TryParse(TextBox7.Text, out int retineri);
            if (retineri < 0) retineri = 0;

            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connStr))
            {

                string sql = "INSERT INTO STUDENT.ANGAJATI (NUME, PRENUME, FUNCTIE, SALAR_BAZA, SPOR, PREMII_BRUTE, RETINERI) " +
                             "VALUES (:nume, :prenume, :functie, :salar, :spor, :premii, :retineri)";

                OracleCommand cmd = new OracleCommand(sql, conn);

                cmd.Parameters.Add("nume", nume);
                cmd.Parameters.Add("prenume", prenume);
                cmd.Parameters.Add("functie", functie);
                cmd.Parameters.Add("salar", salar_baza);
                cmd.Parameters.Add("spor", spor);
                cmd.Parameters.Add("premii", premii_brute);
                cmd.Parameters.Add("retineri", retineri);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Label8.Text = "Succes";
                        TextBox1.Text = "";
                        TextBox2.Text = "";
                        TextBox3.Text = "";
                        TextBox4.Text = "";
                        TextBox5.Text = "";
                        TextBox6.Text = "";
                        TextBox7.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    Label8.Text = ex.Message;
                }
            }
        }

    }
}