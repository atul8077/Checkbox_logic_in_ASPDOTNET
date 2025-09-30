using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;  // SQL Server ke saath connection ke liye namespace
using System.Data;

namespace Checkbox
{
    public partial class ChekboxProject290925 : System.Web.UI.Page
    {
        // SQL connection string: local SQL Server Express instance ka path aur database name 'checkbox'
        SqlConnection con = new SqlConnection("data source=ATUL\\SQLEXPRESS; initial catalog=checkbox; integrated security=true;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) // Page first time load ho raha hai (postback nahi hai) to hi methods call karo
            {
                display();  // GridView me data dikhane ke liye method
                Gender();   // RadioButtonList me gender options fill karne ke liye method
                Hobbies();  // CheckBoxList me hobbies ke options load karne ke liye method
            }
        }

        // Clear method: form ke inputs ko reset karta hai (textbox and selections)
        public void clear()
        {
            Name.Text = ""; // Student name textbox clear
            Gen.ClearSelection(); // Gender RadioButton list clear selection
            Hob.ClearSelection(); // Hobbies checkbox list clear selection
        }

        // Display method: emp table se data lekar GridView me bind karne ke liye
        public void display()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from emp join tblgender on empgender = genderid", con);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt); // DataTable me emp aur tblgender ka data fill karo
            con.Close();
            grd.DataSource = dt; // GridView ke DataSource ke roop me set karo
            grd.DataBind();      // GridView ko data bind karo
        }

        // Gender method: tblgender table se gender data laakar RadioButtonList me fill karta hai
        public void Gender()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tblgender", con);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            con.Close();

            Gen.DataValueField = "genderid"; // Gender ka ID hidden value me store hota hai
            Gen.DataTextField = "grndername"; // Display ke liye gender name text
            Gen.DataSource = dt;
            Gen.DataBind();
        }

        // Hobbies method: tblhobbies table se hobbies ke options lai aur CheckBoxList me show karo
        public void Hobbies()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from tblhobbies", con);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            con.Close();

            Hob.DataValueField = "hobid";  // har hobby ka ID
            Hob.DataTextField = "hobname"; // hobby ka naam UI me dikhega
            Hob.DataSource = dt;
            Hob.DataBind();
        }

        // Button click event: Save ya Update ke liye logic
        protected void btn_Click(object sender, EventArgs e)
        {
            string cantener = "";
            // Selected hobbies ko comma separated string me banalo
            for (int i = 0; i < 6; i++)
            {
                if (Hob.Items[i].Selected == true)
                {
                    cantener += Hob.Items[i].Text + ",";
                }
            }
            cantener = cantener.TrimEnd(','); // last comma hatao

            if (btn.Text == "Save") // agar Button pe Save likha ho to insert karo
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into emp (empname,empgender,emphobbies) values('" + Name.Text + "','" + Gen.SelectedValue + "','" + cantener + "')", con);
                cmd.ExecuteNonQuery(); // database me record insert karo
                con.Close();

                display(); // updated data display karo
                clear();   // form clear karo
            }
            else if (btn.Text == "Update") // agar update mode me ho to database update karo
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update emp set empname='" + Name.Text + "',empgender='" + Gen.SelectedValue + "',emphobbies='" + cantener + "' where empid='" + ViewState["ab"] + "'", con);
                cmd.ExecuteNonQuery(); // record update karo
                con.Close();

                display(); // updated data show karo
                clear();   // form reset karo
                btn.Text = "Save"; // button text fir se Save karo
            }
        }

        // GridView ke RowCommand event: Delete ya Edit ka logic yahan hota hai
        protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "A") // Delete button pe click hua hai
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from emp where empid='" + e.CommandArgument + "'", con);
                cmd.ExecuteNonQuery(); // database se record delete karo
                con.Close();

                display(); // updated list show karo
                clear();   // form reset karo
            }
            else if (e.CommandName == "B") // Edit button pe click hua hai
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from emp where empid='" + e.CommandArgument + "'", con);
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                con.Close();

                Name.Text = dt.Rows[0]["empname"].ToString();      // naam textbox me set karo
                Gen.SelectedValue = dt.Rows[0]["empgender"].ToString(); // gender select karo

                // Pehle saare hobbies selections clear karo
                for (int i = 0; i < Hob.Items.Count; i++)
                {
                    Hob.Items[i].Selected = false;
                }

                // Jo hobbies select thi, unko dobara checkbox me select karo
                string[] arr = dt.Rows[0]["emphobbies"].ToString().Split(',');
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
                btn.Text = "Update"; // button ka text Update kar do
                ViewState["ab"] = e.CommandArgument; // empid ko ViewState me store karo update ke liye
            }
        }
    }
}
