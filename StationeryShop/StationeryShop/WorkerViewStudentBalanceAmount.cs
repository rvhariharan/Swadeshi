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
    public partial class WorkerViewStudentBalanceAmount : Form
    {
        public WorkerViewStudentBalanceAmount()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter adp;
        DataTable dt;
        ConnectionClass c = new ConnectionClass();
        void bindgrid()
        {
            adp = new SqlDataAdapter("select s1.rno as RollNumber,s1.sname as StudentName, s1.dname as DepartmentName, cyear as CurrentYear, emailid as MailID, mno as MobileNumber,amt as BalanceAmount from studtable s1, batable b1 where s1.rno=b1.rno", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void WorkerViewStudentBalanceAmount_Load(object sender, EventArgs e)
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
