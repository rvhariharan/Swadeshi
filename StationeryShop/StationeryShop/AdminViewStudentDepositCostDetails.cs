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
    public partial class AdminViewStudentDepositCostDetails : Form
    {
        public AdminViewStudentDepositCostDetails()
        {
            InitializeComponent();
        }
        ConnectionClass c = new ConnectionClass();
        SqlConnection con;
        SqlDataAdapter adp;
        DataTable dt;
        void bindgrid()
        {
            adp = new SqlDataAdapter("select * from satable order by rno", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
               
        }
        private void AdminViewStudentDepositCostDetails_Load(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
