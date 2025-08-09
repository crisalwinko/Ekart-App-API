using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http.Cors;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using Newtonsoft;

namespace EkartAPI.Controllers
{
    [EnableCors(origins: "https://localhost:44324/", headers: "*", methods: "*")]
    public class SignupController : ApiController
    {
        [Route("api/saveuserdata")]
        [HttpPost]
        public string saveuserData(HttpRequestMessage Request)
        {
            try
            {
                string datas = Request.Content.ReadAsStringAsync().Result;
                Models.Usersignup obj_signup= JsonConvert.DeserializeObject<Models.Usersignup>(datas);
                using (SqlConnection cn = new SqlConnection(Common.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Kart_insert_userdata", cn))
                    {
                        cn.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@key", 1);
                        cmd.Parameters.AddWithValue("@Name", obj_signup.username);
                        cmd.Parameters.AddWithValue("@password", obj_signup.password);
                        cmd.Parameters.AddWithValue("@Email", obj_signup.email);
                        cmd.Parameters.AddWithValue("@mobile", obj_signup.mobile);

                        int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());
                        //cmd.ExecuteNonQuery();
                        if (rowsAffected == -1)
                        {
                            return "EXISTS";
                        }
                        else if (rowsAffected != 0)
                        {
                            return "SUCCESS";
                        }
                        else
                        {
                            return "Failed to insert data";
                        }
                    }
                }

            }
            catch (SqlException sqlEx)
            {
                return sqlEx.ToString();
            }
            catch (Exception ex) {
                return ex.ToString();
            }
        }

        [Route("api/LoginCheck")]
        [HttpPost]
        public string LoginCheck(HttpRequestMessage Request)
        {
            try
            {
                string datas = Request.Content.ReadAsStringAsync().Result;
                Models.Usersignup obj_signup = JsonConvert.DeserializeObject<Models.Usersignup>(datas);
                Dictionary<string, string> returnuser = new Dictionary<string, string>();
                using (SqlConnection cn = new SqlConnection(Common.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Kart_insert_userdata", cn))
                    {
                        cn.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@key", 2);
                        cmd.Parameters.AddWithValue("@Name", obj_signup.username);
                        cmd.Parameters.AddWithValue("@password", obj_signup.password);

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                       
                        if (dt.Rows.Count > 0) {
                            if (obj_signup.username == dt.Rows[0]["username"].ToString() && obj_signup.password == dt.Rows[0]["Hash_password"].ToString())
                            {
                                return "SUCCESS-"+ dt.Rows[0]["userid"].ToString();
                            }
                            else {
                                return "NOMATCH";
                            }
                        }
                        return "NOEXIST";
                    }
                }

            }
            catch (SqlException sqlEx)
            {
                return sqlEx.ToString();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        //public string getuserData(HttpRequestMessage Request)
        //{
        //    try
        //    {
        //        string datas = Request.Content.ReadAsStringAsync().Result;
        //        Models.Usersignup obj_signup = JsonConvert.DeserializeObject<Models.Usersignup>(datas);
        //        Dictionary<string, string> returnuser = new Dictionary<string, string>();
        //        using (SqlConnection cn = new SqlConnection(Common.ConnectionString))
        //        {
        //            using (SqlCommand cmd = new SqlCommand("Kart_insert_userdata", cn))
        //            {
        //                cn.Open();
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@key", 2);
        //                cmd.Parameters.AddWithValue("@Name", obj_signup.username);
        //                cmd.Parameters.AddWithValue("@password", obj_signup.password);

        //                SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //                DataTable dt = new DataTable();
        //                sda.Fill(dt);

        //                if (dt.Rows.Count > 0)
        //                {

        //                    foreach (DataRow row in dt.Rows)
        //                    {
        //                        returnuser.Add("Userid", row["userid"].ToString());
        //                        returnuser.Add("Userid", row["username"].ToString());
        //                        returnuser.Add("Userid", row["username"].ToString());
        //                    }
        //                }
        //            }
        //        }

        //    }
        //    catch (SqlException sqlEx)
        //    {
        //        return sqlEx.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.ToString();
        //    }
        //}

    }
}
