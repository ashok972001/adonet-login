using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace adonet_login
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridData();
            }
        }

        protected void BindGridData()
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True");

            SqlDataAdapter da = new SqlDataAdapter("select * from login", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();



        }

        protected void btn_submit_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into login values('" + txtusername.Text + "','" + txtpassword.Text + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("Details are submitted");
            BindGridData();
        }

        protected void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("update login set password='" + txtpassword.Text + "' where username='" + txtusername.Text + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
            Response.Write("update command is excuted");

        }

        protected void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("delete from login where username='" + txtusername.Text + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
            Response.Write("delete command is excuted");

        }

        protected void btnselect_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("select * from login where username like @username", con);
            da.SelectCommand.Parameters.AddWithValue("@username", "%" + txtusername.Text.Trim() + "%");
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();


        }



        protected void txtsearch_TextChanged(object sender, EventArgs e)
        {

        }

       

        protected void grdData_rowupdating(object sender, GridViewUpdateEventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS; Initial Catalog=Loginpage; Integrated Security=true");
            con.Open();
            GridViewRow grd = grdData.Rows[e.RowIndex];
            int id = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);
            string username = ((TextBox)grd.FindControl("txtusername")).Text;
            string password = ((TextBox)grd.FindControl("txtpassword")).Text;
            SqlCommand cmd = new SqlCommand("update login set username=@username," + "password=@password where id=@id", con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
        }
        protected void grdData_pageindexchanging(object sender, GridViewPageEventArgs e)
        {
            grdData.PageIndex = e.NewPageIndex;
            BindGridData();
        }
        protected void grdData_rowediting(object sender, GridViewEditEventArgs e)
        {
            grdData.EditIndex = e.NewEditIndex;
            BindGridData();
        }
        protected void grdData_rowcancelingedit(object sender, GridViewCancelEditEventArgs e)
        {
            grdData.EditIndex = -1;
            BindGridData();
        }
        protected void grdData_rowdeleting(object sender, GridViewDeleteEventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASHOK\\SQLEXPRESS; Initial Catalog=Loginpage;Integrated Security=true");
            con.Open();

            int id = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);
            SqlCommand cmd = new SqlCommand("delete from login where id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
        }

    }
}