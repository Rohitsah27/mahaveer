using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.Services;
using System.Web.Script.Services;
using System.Net;

namespace SMRS
{
    public partial class OrderDispatchedEntry : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadOrderNo();
               
            }
            string CustomerId = ddlUName.SelectedValue;
            string usertype = ddlUserType.SelectedValue;
            string orderno = txtOrderNo.Text;
            string phone = txtPhone.Text.Trim();
            BindGrid(usertype, CustomerId, orderno, phone);

        }
        private void BindGrid()
        {

            try
            {
                string constr = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    SqlCommand cmd = new SqlCommand("SP_Select_Order_Dispatch", con);


                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        gdvUnit.DataSource = dt;
                        gdvUnit.DataBind();
                    }
                    else
                    {
                        gdvUnit.DataSource = null;
                        gdvUnit.DataBind();
                    }






                }
            }
            catch (Exception ex)
            {
                Class.ErrorLog.LogError(ex);
                // throw;
            }


        }

        [WebMethod]
        [ScriptMethod]
        public static string OrderDispatchedCreation(Class.OrderDispatched OrderDispatched)
        {


            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString);

            try
            {
                string date = OrderDispatched.Date;
                DateTime datetime = System.DateTime.UtcNow;

                DateTime dateTime10;
                bool isDate = DateTime.TryParse(date, out dateTime10); // 1/1/0001 12:00:00 AM 
                if (isDate == false)
                {
                   
                    return "2";

                }
                else
                {
                    datetime = Convert.ToDateTime(date);

                }

                DateTime CurrentDate = System.DateTime.Now;

                SqlCommand cmd = new SqlCommand("SP_Order_Dispatche_Creation", con);


               
                cmd.Parameters.Add("@OrderNo", OrderDispatched.OrderId);

                cmd.Parameters.Add("@SendBy", OrderDispatched.SendBy);
                cmd.Parameters.Add("@SenderName", OrderDispatched.SenderName);
                cmd.Parameters.Add("@Url", OrderDispatched.Url);
                cmd.Parameters.Add("@Remark", OrderDispatched.Remark);
                cmd.Parameters.Add("@Date", datetime);
                cmd.Parameters.Add("@consignment_No", OrderDispatched.ConsignmentNo);

                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;

                var Result = cmd.ExecuteScalar();
                // string result = cmd.ExecuteScalar().ToString();
                con.Close();
                if (Result != null)
                {
                    if (Result.ToString() == "-1")
                    {
                        // return "Patient can not generate sucessfully";
                        return "-1";
                    }

                    else if (Result.ToString() == "1")
                    {
                        // return "Patient  generateed sucessfully";
                        return "1";
                    }
                    else if (Result.ToString() == "2")
                    {
                        // return "PhoneNo already exist..";
                        return "2";
                    }
                    else if (Result.ToString() == "3")
                    {
                        // return "PhoneNo already exist..";
                        return "3";
                    }
                    else
                    {
                        return "Some Error found..";

                    }
                }
                return "Some Error found..";

            }
            catch (Exception ex)
            {

                con.Close();
                Class.ErrorLog.LogError(ex);
                return "Error found.." + ex;

                //Error = ex.ToString();
                //return result;

            }
            //}


        }


        [WebMethod]
        [ScriptMethod]
        public static string OrderDispatchedEdit(Class.OrderDispatched OrderDispatched)
        {


            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString);

            try
            {


                DateTime CurrentDate = System.DateTime.Now;

                SqlCommand cmd = new SqlCommand("SP_Order_Dispatche_Update", con);


                cmd.Parameters.Add("@id", OrderDispatched.id);
                cmd.Parameters.Add("@OrderNo", OrderDispatched.OrderId);

                cmd.Parameters.Add("@SendBy", OrderDispatched.SendBy);
                cmd.Parameters.Add("@SenderName", OrderDispatched.SenderName);
                cmd.Parameters.Add("@Url", OrderDispatched.Url);
                cmd.Parameters.Add("@Remark", OrderDispatched.Remark);

                cmd.Parameters.Add("@consignment_No", OrderDispatched.ConsignmentNo);
                cmd.Parameters.Add("@Date", OrderDispatched.Date);

                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;

                var Result = cmd.ExecuteScalar();
                // string result = cmd.ExecuteScalar().ToString();
                con.Close();
                if (Result != null)
                {
                    if (Result.ToString() == "-1")
                    {
                        // return "Patient can not generate sucessfully";
                        return "-1";
                    }

                    else if (Result.ToString() == "1")
                    {
                        // return "Patient  generateed sucessfully";
                        return "1";
                    }
                    else if (Result.ToString() == "2")
                    {
                        // return "PhoneNo already exist..";
                        return "2";
                    }
                    else if (Result.ToString() == "3")
                    {
                        // return "PhoneNo already exist..";
                        return "3";
                    }
                    else
                    {
                        return "Some Error found..";

                    }
                }
                return "Some Error found..";

            }
            catch (Exception ex)
            {

                con.Close();
                Class.ErrorLog.LogError(ex);
                return "Error found.." + ex;

                //Error = ex.ToString();
                //return result;

            }
            //}


        }


        private void LoadOrderNo()
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    //using (SqlCommand cmd = new SqlCommand("SELECT tom.Order_Id Id,CAST( tom.Order_Id as varchar)+'('+ tcm.Name +')' Name FROM tbl_Order_mst tom inner join tbl_Customer_mst tcm on tom.Customer_Id=tcm.CustomerId order by tom.Order_Id asc "))
                    //using (SqlCommand cmd = new SqlCommand("SELECT tom.Order_Id Id,CAST( tom.Order_Id as varchar)+'('+ tcm.Name +')' Name FROM tbl_Order_mst tom inner join tbl_Customer_mst tcm on tom.Customer_Id=tcm.CustomerId where tom.Order_Id not in (select Order_Id from tbl_Dispatched_Details) order by tom.Order_Id asc "))
                    //{
                    using (SqlCommand cmd = new SqlCommand("SELECT tom.Order_Id Id,CAST( tom.Order_Id as varchar)+'('+ tcm.Name +')' Name FROM tbl_Order_mst tom inner join tbl_Customer_mst tcm on tom.Customer_Id=tcm.CustomerId  order by tom.Order_Id asc "))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Connection = con;
                       
                        SqlDataAdapter adp = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adp.Fill(dt);
                        ddlOrderNo.DataSource = dt;
                        ddlOrderNo.DataValueField = "Id";
                        ddlOrderNo.DataTextField = "Name";
                        ddlOrderNo.DataBind();
                        ddlOrderNo.Items.Insert(0, "Select OrderNo");


                        ddlordernoedit.DataSource = dt;
                        ddlordernoedit.DataValueField = "Id";
                        ddlordernoedit.DataTextField = "Name";
                        ddlordernoedit.DataBind();
                        ddlordernoedit.Items.Insert(0, "Select OrderNo");
                       
                    }
                }
            }
            catch
            {

                //  throw;
            }
        }
        protected void ddlUserType_change(object sender, EventArgs e)
        {
            string CustomerId = ddlUName.SelectedValue;
            string usertype = ddlUserType.SelectedValue;
            string orderno = txtOrderNo.Text;
            bindcustomer(usertype);
            string phone = txtPhone.Text.Trim();
            BindGrid(usertype, CustomerId, orderno, phone);

        }
        protected void ddlUName_change(object sender, EventArgs e)
        {
            string CustomerId = ddlUName.SelectedValue;
            string usertype = ddlUserType.SelectedValue;
            string orderno = txtOrderNo.Text;
            string phone = txtPhone.Text.Trim();
            BindGrid(usertype, CustomerId, orderno, phone);
        }
        protected void btnSearch_click(object sender, EventArgs e)
        {
            string CustomerId = ddlUName.SelectedValue;
            string usertype = ddlUserType.SelectedValue;
            string orderno = txtOrderNo.Text;
            string phone = txtPhone.Text.Trim();
            BindGrid(usertype, CustomerId, orderno, phone);
        }
        private void bindcustomer(string type)
        {
            string constr = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                //using (SqlCommand cmd = new SqlCommand("SELECT CustomerId,Name FROM tbl_Customer_mst where Status='Active'"))
                using (SqlCommand cmd = new SqlCommand("SELECT CustomerId,CAST( Name as varchar)+'('+ Phone +')' Name FROM tbl_Customer_mst where Status='Active' and UserType=@type "))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@type", type);
                    cmd.Connection = con;
                    con.Open();
                    ddlUName.DataSource = cmd.ExecuteReader();
                    ddlUName.DataTextField = "Name";
                    ddlUName.DataValueField = "CustomerId";
                    ddlUName.DataBind();
                    con.Close();
                }
            }
            ddlUName.Items.Insert(0, new ListItem("--Select Name--", "0"));
        }

        private void BindGrid(string custmertype, string customercode, string orderno, string phone)
        {

            try
            {
                string constr = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    SqlCommand cmd = new SqlCommand("SP_Select_Order_Dispatch", con);


                    cmd.CommandType = CommandType.StoredProcedure;
                    if (custmertype == "0")
                    {
                        cmd.Parameters.Add("@custmertype", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.Add("@custmertype", custmertype);
                    }
                    if (ddlUName.SelectedIndex <= 0)
                    {
                        cmd.Parameters.Add("@customercode", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.Add("@customercode", customercode);
                    }
                    if (string.IsNullOrEmpty(orderno))
                    {
                        cmd.Parameters.Add("@consignmentno", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.Add("@consignmentno", orderno);
                    }

                    if (string.IsNullOrEmpty(phone))
                    {
                        cmd.Parameters.Add("@phone", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.Add("@phone", phone);
                    }
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        gdvUnit.DataSource = dt;
                        gdvUnit.DataBind();
                    }
                    else
                    {
                        gdvUnit.DataSource = null;
                        gdvUnit.DataBind();
                    }






                }
            }
            catch (Exception ex)
            {
                Class.ErrorLog.LogError(ex);
                // throw;
            }


        }

        protected void ddlUserType2_change(object sender, EventArgs e)
        {
            string Type = ddlUserType2.SelectedValue;
            bindcustomer2(Type);
        }
        private void bindcustomer2(string type)
        {
            string constr = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                //using (SqlCommand cmd = new SqlCommand("SELECT CustomerId,Name FROM tbl_Customer_mst where Status='Active'"))
                using (SqlCommand cmd = new SqlCommand("SELECT CustomerId,CAST( Name as varchar)+'('+ Phone +')' Name FROM tbl_Customer_mst where Status='Active' and UserType=@type "))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@type", type);
                    cmd.Connection = con;
                    con.Open();
                    ddlUName2.DataSource = cmd.ExecuteReader();
                    ddlUName2.DataTextField = "Name";
                    ddlUName2.DataValueField = "CustomerId";
                    ddlUName2.DataBind();
                    con.Close();
                }
            }
            ddlUName2.Items.Insert(0, new ListItem("--Select Name--", "0"));
        }
        protected void ddlUName2_change(object sender, EventArgs e)
        {
            string CustomerId = ddlUName2.SelectedValue;
            bindinvoice(CustomerId);
        }

        private void bindinvoice(string CustomerId)
        {
            string constr = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                //using (SqlCommand cmd = new SqlCommand("SELECT CustomerId,Name FROM tbl_Customer_mst where Status='Active'"))
                //using (SqlCommand cmd = new SqlCommand("SELECT Order_Id,Order_Id FROM tbl_Order_mst where payment_Status='Pending'  and Customer_Id=@CustomerId"))
                //{
                using (SqlCommand cmd = new SqlCommand("SELECT tom.Order_Id Id,CAST( tom.Order_Id as varchar)+'('+ tcm.Name +')'+CAST(CONVERT(date, tom.Order_Date) as varchar)  Name FROM tbl_Order_mst tom inner join tbl_Customer_mst tcm on tom.Customer_Id=tcm.CustomerId where tom.CancelStatus!='Yes' and  tom.Order_Id not in (select Order_Id from tbl_Dispatched_Details)    and tcm.CustomerId=@CustomerId  order by tom.Order_Id asc"))
                {

                    
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@CustomerId", CustomerId);
                    cmd.Connection = con;
                    con.Open();
                    ddlOrderNo.DataSource = cmd.ExecuteReader();
                    ddlOrderNo.DataTextField = "Name";
                    ddlOrderNo.DataValueField = "Id";
                    ddlOrderNo.DataBind();
                    con.Close();
                }
            }
            ddlOrderNo.Items.Insert(0, new ListItem("--Select Order--", "0"));
        }
    }
}