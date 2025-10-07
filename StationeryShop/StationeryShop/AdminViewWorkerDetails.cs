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
    public partial class AdminViewWorkerDetails : Form
    {
        public AdminViewWorkerDetails()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        ConnectionClass c = new ConnectionClass();
        SqlDataAdapter adp;
        DataTable dt;
        void bindgrid()
        {
            adp = new SqlDataAdapter("select eid as EmpID,ename as EmpName ,gender as Gender,age as Age,Address as Address, emailid as EmailID,mno as MobileNo,uname as UserName,rdate as RegistrationDate from emptable", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;

        }
        private void AdminViewWorkerDetails_Load(object sender, EventArgs e)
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
                cmd = new SqlCommand("delete from emptable where eid=@eid", con);
                cmd.Parameters.AddWithValue("eid", textBox1.Text);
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
