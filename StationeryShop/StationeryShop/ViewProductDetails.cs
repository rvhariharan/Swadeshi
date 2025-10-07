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
    public partial class ViewProductDetails : Form
    {
        public ViewProductDetails()
        {
            InitializeComponent();
        }
        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter adp;
        DataTable dt;
        void bindgrid()
        {
            adp = new SqlDataAdapter("select p1.pid, p1.bname,p1.pname, p1.pdesc,p1.price, s1.stock from protable p1, pstable s1 where p1.pid=s1.pid", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void ViewProductDetails_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;

                con = new SqlConnection(c.GetConnection());
                con.Open();
                bindgrid();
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
                    textBox1 .Text  =dataGridView1 .Rows [e.RowIndex ].Cells [0].Value .ToString ();
                    textBox2 .Text  = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                    textBox3 .Text  = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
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
                cmd = new SqlCommand("update pstable set stock=stock+@stock where pid=@pid", con);
                cmd.Parameters.AddWithValue("stock", textBox5.Text);
                cmd.Parameters.AddWithValue("pid", textBox1.Text);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("Product Stock Details Successfully Updated");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                bindgrid();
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
