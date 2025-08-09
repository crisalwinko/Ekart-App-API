using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Net;

namespace EkartAPI
{
    public class Common
    {
        SqlConnection sqlCon;
        SqlCommand sqlCmd;
        SqlDataAdapter sqlDA;
        SqlTransaction sqlTrans;

        public static string docnumber = "";
        public static string Sanctnumber = "";
        public SqlConnection con = new SqlConnection();
        public SqlCommand cmd = new SqlCommand();
        public SqlDataReader dr;
        public string qry;
        public SqlTransaction Transaction;
        string dm;
        public SqlDataAdapter ada = new SqlDataAdapter();
        public DataTable dt = new DataTable();
        public DataSet ds = new DataSet();
        public string Query, zoneId;
        DateTime result;

        public void connect()
        {
            if (con.State != ConnectionState.Closed)
            {
                con.Close();
            }
            con.ConnectionString = ConfigurationManager.ConnectionStrings["KartConnectionString"].ConnectionString;
            con.Open();
        }

        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["KartConnectionString"].ConnectionString;
            }
            set
            {
            }
        }

        public void ExeReader(string qry)
        {

            cmd = new SqlCommand(qry, con);
            dr = cmd.ExecuteReader();
        }
        public void ExecNonqry(string qry)
        {
            connect();
            cmd = new SqlCommand(qry, con);
            cmd.ExecuteNonQuery();
        }
        public string ExeScalar(string qry)
        {
            cmd = new SqlCommand(qry, con);
            dm = cmd.ExecuteScalar().ToString();
            return dm;
        }

        public DataTable DataTable(string Query)
        {
            cmd = new SqlCommand(Query, con);
            ada.SelectCommand = cmd;
            ada.Fill(dt);
            return dt;
        }

        public DataTable SelectQuery(string strQuery)
        {
            try
            {
                DataTable dt = new DataTable();
                sqlCmd = new SqlCommand(strQuery, sqlCon);
                sqlCmd.CommandType = CommandType.Text;
                sqlCon.Open();
                sqlCmd.ExecuteNonQuery();
                sqlDA = new SqlDataAdapter(sqlCmd);
                sqlDA.Fill(dt);
                return dt;
            }
            catch (SqlException exc)
            {
                return null;
            }
            finally
            {
                sqlCon.Close();
            }
        }
    }
}