using Oracle.ManagedDataAccess.Client;
using System;
using System.Drawing;
using System.Globalization;
using System.Web.UI;

namespace WepASPProject.Content
{
    public partial class Procente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label1.Text = "Introdu parola pentru acces";
                pnlUpdate.Visible = false;
                passID.Visible = true;
                IncarcaTaxeActuale();
            }
        }

        private void IncarcaTaxeActuale()
        {
            try
            {
                string connStr = "User Id=student;Password=student;Data Source=localhost;";
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    // Citire valorile direct din tabela TAXE 
                    string sql = "SELECT NUME, VALOARE FROM TAXE";
                    OracleCommand cmd = new OracleCommand(sql, conn);
                    OracleDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string numeTaxa = reader["NUME"].ToString();
                        string valoare = reader["VALOARE"].ToString();

                        if (numeTaxa == "CAS") txtCAS.Text = valoare;
                        else if (numeTaxa == "CASS") txtCASS.Text = valoare;
                        else if (numeTaxa == "IMPOZIT") txtImpozit.Text = valoare;
                    }
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "Eroare la încarcarea taxelor: " + ex.Message;
                Label1.ForeColor = Color.Red;
                Label1.Visible = true;
            }
        }

        protected void verifyPassword(object sender, EventArgs e)
        {
            string password = "admin123";
            if (txtPass.Text == password)
            {
                Label1.Text = "Parola este corecta";
                Label1.ForeColor = Color.Green;
                passID.Visible = false;
                pnlUpdate.Visible = true;
            }
            else
            {
                Label1.Text = "Parola Incorecta!";
                Label1.ForeColor = Color.Red;
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            //conversie din numere cu , in numere cu . sql nu accepta virgula
            bool isCasValid = decimal.TryParse(txtCAS.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cas);
            bool isCassValid = decimal.TryParse(txtCASS.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cass);
            bool isImpValid = decimal.TryParse(txtImpozit.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal impozit);

            if (!isCasValid || !isCassValid || !isImpValid)
            {
                Label1.Text = "Te rog introdu valori numerice valide.";
                Label1.ForeColor = Color.Red;
                Label1.Visible = true;
                return;
            }

            // 2. numere negative
            if (cas < 0 || cass < 0 || impozit < 0)
            {
                Label1.Text = "Valorile nu pot fi negative!";
                Label1.ForeColor = Color.Red;
                Label1.Visible = true;
                return;
            }

            // suma la toate 3 sa nu fie mai mare de 100%
            if ((cas + cass + impozit) > 100)
            {
                Label1.Text = "Suma taxelor nu poate depași 100%!";
                Label1.ForeColor = Color.Red;
                Label1.Visible = true;
                return;
            }
            try
            {

                string pCAS = cas.ToString(CultureInfo.InvariantCulture);
                string pCASS = cass.ToString(CultureInfo.InvariantCulture);
                string pImp = impozit.ToString(CultureInfo.InvariantCulture);

                string connStr = "User Id=student;Password=student;Data Source=Nicu_VM;";
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = conn.CreateCommand();

                    cmd.CommandText = $@"
                BEGIN 
                    UPDATE TAXE SET VALOARE = {pCAS} WHERE NUME = 'CAS';
                    UPDATE TAXE SET VALOARE = {pCASS} WHERE NUME = 'CASS';
                    UPDATE TAXE SET VALOARE = {pImp} WHERE NUME = 'IMPOZIT';

                    UPDATE ANGAJATI SET SALAR_BAZA = SALAR_BAZA; 
                    
                    COMMIT; 
                END;";

                    cmd.ExecuteNonQuery();

                    Label1.Text = "Recalculare terminata!";
                    Label1.ForeColor = Color.Green;
                    Label1.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "Eroare la recalculare: " + ex.Message;
                Label1.ForeColor = Color.Red;
                Label1.Visible = true;
            }
        }
    }
}