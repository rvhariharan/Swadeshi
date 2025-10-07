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
    public partial class AmountPayment : Form
    {
      
        public AmountPayment(string rno ,string sname, int sid, float amount)
        {
            InitializeComponent();
            textBox1 .Text  = rno;
            textBox2 .Text = sname;
             textBox3 .Text = sid.ToString();
             textBox5.Text = amount.ToString() ;
        }

        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        SqlDataAdapter adp;
        DataTable dt;

        void bindgrid()
        {
            adp = new SqlDataAdapter("select pid as ProductID, bname as BrandName, pname as ProductName,price as Price, totqty as TotalQuantity,totamt as TotalAmount from salestable where sid=@sid", con);
            adp.SelectCommand.Parameters.AddWithValue("sid", textBox3.Text);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void AmountPayment_Load(object sender, EventArgs e)
        {
            try
            {
                con = new SqlConnection(c.GetConnection());
                con.Open();
                textBox4.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                bindgrid();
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
                float totalamount =float .Parse (textBox5 .Text );
                if (comboBox1.SelectedIndex == 0)
                {
                    cmd = new SqlCommand("select amt from batable where rno=@rno", con);
                    cmd.Parameters.AddWithValue("rno", textBox1.Text);
                    rs = cmd.ExecuteReader();
                    float amt = 0;
                    if (rs.Read())
                    {
                        amt = float.Parse(rs["amt"].ToString());
                        rs.Close();
                        cmd.Dispose();
                    }
                    else
                    {
                        rs.Close();
                        cmd.Dispose();
                        MessageBox.Show("Record Not Found.Check BATable");
                        return ;
                    }
                    if (totalamount > amt)
                    {
                        MessageBox.Show("Balance Amount is :" + totalamount + "\n Sales Details Not Inserted");
                        return;                            
                    }

                    cmd = new SqlCommand("insert into salestable1 values(@rno,@sname,@sid,@sdate,@totamt,@poption)", con);
                    cmd.Parameters .AddWithValue ("rno",textBox1 .Text );
                    cmd.Parameters .AddWithValue ("sname",textBox2 .Text );
                    cmd.Parameters .AddWithValue ("sid",textBox3 .Text );
                    cmd.Parameters .AddWithValue ("sdate",textBox4 .Text );
                    cmd.Parameters .AddWithValue ("totamt",textBox5 .Text );
                    cmd.Parameters .AddWithValue ("poption",comboBox1 .SelectedItem .ToString ());
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();

                    cmd = new SqlCommand("update batable set amt=amt-@amt where rno=@rno", con);
                    cmd.Parameters.AddWithValue("amt", textBox5.Text);
                    cmd.Parameters.AddWithValue("rno", textBox1.Text);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    MessageBox.Show("Sales Details Inserted");
                }
                else if (comboBox1.SelectedIndex == 1)
                {
                    cmd = new SqlCommand("insert into salestable1 values(@rno,@sname,@sid,@sdate,@totamt,@poption)", con);
                    cmd.Parameters.AddWithValue("rno", textBox1.Text);
                    cmd.Parameters.AddWithValue("sname", textBox2.Text);
                    cmd.Parameters.AddWithValue("sid", textBox3.Text);
                    cmd.Parameters.AddWithValue("sdate", textBox4.Text);
                    cmd.Parameters.AddWithValue("totamt", textBox5.Text);
                    cmd.Parameters.AddWithValue("poption", comboBox1.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    MessageBox.Show("Sales Details Inserted");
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
