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
    public partial class WorkerLogin : Form
    {
        public WorkerLogin()
        {
            InitializeComponent();
        }
        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        private void WorkerLogin_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;
                con = new SqlConnection(c.GetConnection());
                con.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                cmd = new SqlCommand("select * from emptable where uname=@uname and pword=@pword", con);
                cmd.Parameters.AddWithValue("uname", textBox1.Text);
                cmd.Parameters.AddWithValue("pword", textBox2.Text);
                rs = cmd.ExecuteReader();
                bool b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                  //  MessageBox.Show("Welcome");
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                    WorkerMainForm wm = new WorkerMainForm();
                    wm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid UserName or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
