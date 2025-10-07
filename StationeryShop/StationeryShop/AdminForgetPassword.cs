using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace StationeryShop
{
    public partial class AdminForgetPassword : Form
    {
        public AdminForgetPassword()
        {
            InitializeComponent();
        }

        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        private void AdminForgetPassword_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;
                con = new SqlConnection(c.GetConnection());
                con.Open();
                panel2.Enabled = true;
                panel3.Enabled = false;
                panel4.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        string sanswer = "", uname="";
        private void button1_Click(object sender, EventArgs e)
        {
            try 
            {
                sanswer = "";
                uname ="";
                cmd = new SqlCommand("select * from adminlogin where uname=@uname", con);
                cmd.Parameters.AddWithValue("uname", textBox1.Text);
                rs = cmd.ExecuteReader();
                if (rs.Read())
                {
                    uname =textBox1 .Text ;
                    textBox2.Text = rs["squestion"].ToString();
                    sanswer = rs["sanswer"].ToString();
                    rs.Close();
                    cmd.Dispose();
                    panel2.Enabled = false;
                    panel4.Enabled = false;
                    panel3.Enabled = true;
                    
                }
                else
                {
                    rs.Close();
                    cmd.Dispose();
                    textBox2.Text = "";
                    sanswer = "";
                    MessageBox.Show("Invalid User Name");

                }
          
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try 
            {

                cmd = new SqlCommand("select * from adminlogin where uname=@uname and squestion=@squestion and sanswer=@sanswer ", con);
                cmd.Parameters.AddWithValue("uname", textBox1.Text);
                cmd.Parameters.AddWithValue("squestion", textBox2.Text);
                cmd.Parameters.AddWithValue("sanswer", textBox3.Text);
                rs = cmd.ExecuteReader();
                bool b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                    panel2.Enabled = false;
                    panel3.Enabled = false;
                    panel4.Enabled = true;
                   
                }
                else
                {
                    MessageBox.Show("Invalid Answer");

                }
          
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try 
            {
                if (textBox4.Text.Equals(textBox5.Text) == false)
                {
                    MessageBox.Show ("Password and Confirm Password is Mismatched");
                    return;

                }
                cmd = new SqlCommand("update adminlogin set pword=@pword where uname=@uname", con);
                cmd.Parameters.AddWithValue("pword", textBox4.Text);
                cmd.Parameters.AddWithValue("uname", uname);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("Password Successfully Changed");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
