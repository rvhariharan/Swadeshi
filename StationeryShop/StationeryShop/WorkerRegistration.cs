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
    public partial class WorkerRegistration : Form
    {
        public WorkerRegistration()
        {
            InitializeComponent();
        }

        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        void autonumber()
        {
            cmd = new SqlCommand("select isnull(max(eid), 1000)+1 from emptable", con);
            textBox1.Text = cmd.ExecuteScalar().ToString();
            cmd.Dispose();
        }
        private void WorkerRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;
                con = new SqlConnection(c.GetConnection());
                con.Open();
                autonumber();
                textBox9.Text = DateTime.Now.ToString("dd-MMM-yyyy");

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
                cmd = new SqlCommand("select eid from emptable where eid=@eid", con);
                cmd.Parameters.AddWithValue("eid", textBox1.Text);
                rs = cmd.ExecuteReader();
                bool b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                    MessageBox.Show("Employee ID Already Found");
                    return;
                }
                cmd = new SqlCommand("select uname from emptable where uname=@uname", con);
                cmd.Parameters.AddWithValue("uname", textBox7.Text);
                rs = cmd.ExecuteReader();
                b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                    MessageBox.Show("User Name Already Found");
                    return;
                }

                cmd = new SqlCommand("insert into emptable values(@eid,@ename,@gender,@age,@address,@emailid,@mno,@uname,@pword,@rdate)", con);
                cmd.Parameters .AddWithValue ("eid",textBox1 .Text );
                cmd.Parameters .AddWithValue ("ename",textBox2 .Text );
              
                cmd.Parameters .AddWithValue ("gender",comboBox2 .SelectedItem .ToString ());
                cmd.Parameters .AddWithValue ("age",textBox3 .Text );
                cmd.Parameters .AddWithValue ("address",textBox4 .Text );
                cmd.Parameters .AddWithValue ("emailid",textBox5 .Text );
                cmd.Parameters .AddWithValue ("mno",textBox6 .Text );
                cmd.Parameters .AddWithValue ("uname",textBox7 .Text );
                cmd.Parameters .AddWithValue ("pword",textBox8 .Text );
                cmd.Parameters .AddWithValue ("rdate",textBox9 .Text );
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("Employee Registration Details Successfully Inserted");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
           
            comboBox2.SelectedIndex = -1;
            autonumber();
            textBox2.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
