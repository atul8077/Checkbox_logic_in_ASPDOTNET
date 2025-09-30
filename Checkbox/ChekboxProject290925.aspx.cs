using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;



namespace Checkbox
{
    public partial class ChekboxProject290925 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("data source=ATUL\\SQLEXPRESS; initial catalog=checkbox; integrated security=true;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                display();
                Gender();
                Hobbies();
            }
        }

        public void clear()
        {
            Name.Text = "";
            Gen.ClearSelection();
            Hob.ClearSelection();
        }

        public void display()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from emp join tblgender on empgender = genderid", con);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            con.Close();
            grd.DataSource = dt;
            grd.DataBind();
        }

        public void Gender()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tblgender",con);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            con.Close();
            Gen.DataValueField = "genderid";
            Gen.DataTextField = "grndername";
            Gen.DataSource = dt;
            Gen.DataBind();
        }

        public void Hobbies()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tblhobbies", con);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            con.Close();
            Hob.DataValueField = "hobid";
            Hob.DataTextField = "hobname";
            Hob.DataSource = dt;
            Hob.DataBind();
        }

        protected void btn_Click(object sender, EventArgs e)
        {

            string cantener = "";
            for (int i = 0; i < 6; i++)
            {
                if (Hob.Items[i].Selected == true)
                {
                    cantener += Hob.Items[i].Text + ",";
                }
            }
            cantener=cantener.TrimEnd(',');

            if (btn.Text == "Save")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into emp (empname,empgender,emphobbies) values('" + Name.Text + "','" + Gen.SelectedValue + "','" + cantener + "')", con);
                cmd.ExecuteNonQuery();
                con.Close();
                display();
                clear();
            }else if (btn.Text == "Update")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update emp set empname='" + Name.Text + "',empgender='" + Gen.SelectedValue + "',emphobbies='"+cantener+"' where empid='" + ViewState["ab"] + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                display();
                clear();
                btn.Text = "Save";

            }
        }

        protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "A")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from emp where empid='" + e.CommandArgument + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                display();
                clear();
            }
            else if (e.CommandName == "B")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from emp where empid='"+e.CommandArgument+"'", con);
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                con.Close();
                Name.Text=dt.Rows[0]["empname"].ToString();
                Gen.SelectedValue = dt.Rows[0]["empgender"].ToString();
                for (int i = 0; i < Hob.Items.Count; i++)
                {
                    Hob.Items[i].Selected = false;
                }
                string[] arr= dt.Rows[0]["emphobbies"].ToString().Split(',');
                for (int i = 0; i < 6; i++)
                {
                    for (int j = 0; j < arr.Length; j++)
                    {
                        if (Hob.Items[i].Text == arr[j])
                        {
                            Hob.Items[i].Selected = true;
                        }
                    }
                }
                btn.Text = "Update";
                ViewState["ab"]=e.CommandArgument;
            }

        }
    }
}