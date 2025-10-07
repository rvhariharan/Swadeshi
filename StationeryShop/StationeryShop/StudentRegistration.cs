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
    public partial class StudentRegistration : Form
    {
        public StudentRegistration()
        {
            InitializeComponent();
        }
        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        private void StudentRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;
                con = new SqlConnection(c.GetConnection());
                con.Open();
                textBox5.Text = DateTime.Now.ToString("dd-MMM-yyyy");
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


                cmd = new SqlCommand("select * from studtable where rno=@rno", con);
                cmd.Parameters.AddWithValue("rno", textBox1.Text);
                rs = cmd.ExecuteReader();
                bool b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                    MessageBox.Show("Registration Number Already Found");
                    return ;
                }

                cmd = new SqlCommand("insert into studtable values(@rno,@sname,@dname,@cyear,@emailid,@mno,@rdate)", con);
                cmd.Parameters .AddWithValue ("rno",textBox1 .Text );
                cmd.Parameters .AddWithValue ("sname",textBox2 .Text );
                cmd.Parameters .AddWithValue ("dname",comboBox1 .SelectedItem .ToString ());
                cmd.Parameters .AddWithValue ("cyear",comboBox2 .SelectedItem .ToString ());
                 cmd.Parameters .AddWithValue ("emailid",textBox3 .Text );
                 cmd.Parameters .AddWithValue ("mno",textBox4 .Text );
                 cmd.Parameters .AddWithValue ("rdate",textBox5 .Text );
                 int no=cmd.ExecuteNonQuery();
                 cmd.Dispose();
                 if (no != 0)
                 {
                     cmd = new SqlCommand("insert into batable values(@rno,@amt)", con);
                     cmd.Parameters.AddWithValue("rno", textBox1.Text);
                     cmd.Parameters.AddWithValue("amt", "0");
                     cmd.ExecuteNonQuery();
                     cmd.Dispose();
                     MessageBox.Show("Student Registration Details Successfully Inserted");
                 }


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
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox1.Focus();  
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
