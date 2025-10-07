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
    public partial class WorkerViewSalesReport : Form
    {
        public WorkerViewSalesReport()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        SqlDataAdapter adp;
        DataTable dt;
        ConnectionClass c = new ConnectionClass();

        private void WorkerViewSalesReport_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382; 
            this.Height = 744;
            con = new SqlConnection(c.GetConnection());
            for (int i = DateTime .Now .Year; i >=DateTime .Now .Year -10 ; i--)
            {

                ComboBox2.Items.Add(i.ToString());
                ComboBox3.Items.Add(i.ToString());
            }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                DataGridView1.Visible = true;
                int ind = TabControl1.SelectedIndex;
                if (ind == 0)
                {
                    adp = new SqlDataAdapter("Select * from salestable1  where sdate=@sdate", con);
                adp.SelectCommand.Parameters.AddWithValue("sdate", DateTimePicker1.Value.ToString("dd-MMM-yyyy"));
                dt = new DataTable();
                adp.Fill(dt);
                DataGridView1.DataSource = dt;


                }
                else if (ind == 1)
                {

                    adp = new SqlDataAdapter("Select * from salestable1 where month(sdate)=@month and year(sdate)=@year", con);
                adp.SelectCommand.Parameters.AddWithValue("month", ComboBox1.SelectedIndex + 1);
                adp.SelectCommand.Parameters.AddWithValue("year", ComboBox2.Text);

                dt = new DataTable();
                adp.Fill(dt);
                DataGridView1.DataSource = dt;

                }
                else if (ind == 2)
                {

                     adp = new SqlDataAdapter("Select * from salestable1 where  year(sdate)=@year",con);

                adp.SelectCommand.Parameters.AddWithValue("year", ComboBox3.Text);

                dt = new DataTable();
                adp.Fill(dt);
                DataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataGridView1.Visible = false;
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
