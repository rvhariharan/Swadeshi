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
    public partial class AmountForm : Form
    {
        public AmountForm()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        SqlDataAdapter adp;
        DataTable dt;
        ConnectionClass c = new ConnectionClass();
        void bindview()
        {
            adp = new SqlDataAdapter("select * from studtable", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void AmountForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;
                con = new SqlConnection(c.GetConnection());
                con.Open();
                bindview();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

                    cmd = new SqlCommand("Select amt from batable where rno=@rno", con);
                    cmd.Parameters.AddWithValue("rno", textBox1.Text);
                    rs = cmd.ExecuteReader();
                    if (rs.Read())
                    {
                        textBox2.Text = rs["amt"].ToString();
                        rs.Close();
                        cmd.Dispose();
                    }
                    else
                    {
                        rs.Close();
                        cmd.Dispose();
                        textBox2.Text = "0";
                    }                  
                }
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
                cmd = new SqlCommand("insert into satable values(@rno,@rdate,@amt,@utype)", con);
                cmd.Parameters .AddWithValue ("rno",textBox1 .Text );
                cmd.Parameters .AddWithValue ("rdate",dateTimePicker1 .Value .ToString("dd-MMM-yyyy"));
                cmd.Parameters .AddWithValue ("amt", textBox3 .Text );
                cmd.Parameters.AddWithValue("utype", "Employee");
                int no=cmd.ExecuteNonQuery ();
                cmd.Dispose ();
                if (no != 0)
                {
                    cmd = new SqlCommand("select * from batable where rno=@rno", con);
                    cmd.Parameters.AddWithValue("rno", textBox1.Text);
                    rs = cmd.ExecuteReader();
                    bool b = rs.Read();
                    rs.Close();
                    cmd.Dispose();
                    if (b)
                    {
                        cmd = new SqlCommand("update batable set amt=amt +@amt where rno=@rno", con);
                        cmd.Parameters.AddWithValue("amt", textBox3.Text);
                        cmd.Parameters.AddWithValue("rno", textBox1.Text);
                        cmd.ExecuteNonQuery();
                        cmd.Dispose();
                    }
                    else
                    {
                        cmd = new SqlCommand("insert into batable values(@rno,@amt)", con);
                        cmd.Parameters.AddWithValue("rno", textBox1.Text);
                        cmd.Parameters.AddWithValue("amt", textBox3.Text);
                        cmd.ExecuteNonQuery();
                        cmd.Dispose();
                    }
                    MessageBox.Show("Record Successfully Inserted");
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
