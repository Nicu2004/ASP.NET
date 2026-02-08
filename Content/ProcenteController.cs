using System;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace WepASPProject.Content
{
    public sealed class ProcenteController
    {
        private static readonly ProcenteController instance = new ProcenteController();
        public static ProcenteController Instance => instance;

        private readonly string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        private ProcenteController() { }

        public string GetCAS() => GetTax("CAS");

        public string GetCASS() => GetTax("CASS");

        public string GetImpozit() => GetTax("IMPOZIT");

        private string GetTax(string name)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT VALOARE FROM TAXE WHERE NUME = :name";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add("name", name);
                    object res = cmd.ExecuteScalar();
                    return res != null ? res.ToString() : "0";
                }
            }
        }
    }
}