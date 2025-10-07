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
    public partial class AdminViewStudentDetails : Form
    {
        public AdminViewStudentDetails()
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
            adp = new SqlDataAdapter("select * from studtable", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
            
        }
        private void AdminViewStudentDetails_Load(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try 
            {
            if (e.ColumnIndex == 0)
            {
                textBox1.Clear();
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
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
                cmd = new SqlCommand("delete from studtable where rno=@rno", con);
                cmd.Parameters.AddWithValue("rno", textBox1.Text);
                cmd.ExecuteNonQuery();
                cmd.Dispose();

                cmd = new SqlCommand("delete from batable where rno=@rno", con);
                cmd.Parameters.AddWithValue("rno", textBox1.Text);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                cmd = new SqlCommand("delete from satable where rno=@rno", con);
                cmd.Parameters.AddWithValue("rno", textBox1.Text);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("Record Successfully Deleted");
                textBox1.Clear();
                bindgrid();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
