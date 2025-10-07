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
    public partial class AddProductDetails : Form
    {
        public AddProductDetails()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        ConnectionClass c = new ConnectionClass();
        void autonumber()
        {
            cmd = new SqlCommand("select isnull(max(pid), 1000)+1 from protable", con);
            textBox1.Text = cmd.ExecuteScalar().ToString();
            cmd.Dispose();
        }
        private void AddProductDetails_Load(object sender, EventArgs e)
        {
            try
            {
                con = new SqlConnection(c.GetConnection());
                con.Open();
                autonumber();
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
                cmd = new SqlCommand("select pid from protable where pid=@pid", con);
                cmd.Parameters.AddWithValue("pid", textBox1.Text);
                rs = cmd.ExecuteReader();
                bool b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                    MessageBox.Show("Product ID Already Found");
                    return;                      
                }

                cmd = new SqlCommand("select * from protable where bname=@bname and pname=@pname", con);
                cmd.Parameters.AddWithValue("bname", textBox2.Text);
                cmd.Parameters.AddWithValue("pname", textBox3.Text);
                rs = cmd.ExecuteReader();
                b = rs.Read();
                rs.Close();
                cmd.Dispose();
                if (b)
                {
                    MessageBox .Show ("Brand Name :" + textBox2 .Text +"\n Product Name :" + textBox3.Text +"\n Product Details Already Inserted.....");
                    return ;
                }
                cmd=new SqlCommand ("insert into protable values(@pid,@bname,@pname,@pdesc,@price,@stock)", con );
                cmd.Parameters .AddWithValue ("pid",textBox1 .Text );
                cmd.Parameters .AddWithValue ("bname",textBox2 .Text );
                cmd.Parameters .AddWithValue ("pname",textBox3 .Text );
                cmd.Parameters .AddWithValue ("pdesc",textBox4 .Text );
                cmd.Parameters .AddWithValue ("price",textBox5 .Text );
                cmd.Parameters .AddWithValue ("stock",textBox6 .Text );
                int no= cmd.ExecuteNonQuery ();
                cmd.Dispose ();
                if (no!=0)
                {

                    cmd=new SqlCommand ("insert into pstable values(@pid,@stock)", con );
                    cmd.Parameters .AddWithValue ("pid", textBox1 .Text );
                    cmd.Parameters .AddWithValue ("stock", textBox6 .Text );
                    cmd.ExecuteNonQuery ();
                    cmd.Dispose ();
                     MessageBox .Show ("Product Details Successfully Inserted");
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
            textBox5.Clear();
            textBox6.Clear();
            autonumber();
            textBox2.Focus();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
