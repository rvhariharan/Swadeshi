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
    public partial class StudentPurchaseProduct : Form
    {
        public StudentPurchaseProduct()
        {
            InitializeComponent();
        }

        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rs;
        SqlDataAdapter adp;
        DataTable dt;
        ConnectionClass c = new ConnectionClass();
        void bindgrid1()
        {
            adp = new SqlDataAdapter("select p1.pid as ProductID, p1.bname as brandName, p1.pname as ProductName, p1.price as Price, p2.stock as Stock from protable p1 , pstable p2 where p1.pid=p2.pid", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void StudentPurchaseProduct_Load(object sender, EventArgs e)
        {
            try
            {
                this.Width = 1382;
                this.Height = 744;
                con = new SqlConnection(c.GetConnection());
                con.Open();
                cmd = new SqlCommand("select rno from studtable", con);
                rs = cmd.ExecuteReader();
                while (rs.Read())
                    comboBox1.Items.Add(rs["rno"].ToString());

                rs.Close();
                cmd.Dispose();
                bindgrid1();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try 
            {
                textBox1.Clear();
                cmd = new SqlCommand("select sname from studtable where rno=@rno", con);
                cmd.Parameters.AddWithValue("rno", comboBox1.SelectedItem.ToString ());
                rs = cmd.ExecuteReader();
                if (rs.Read())
                    textBox1.Text = rs["sname"].ToString();

                rs.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        int stock;
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    textBox7.Clear();
                    textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                    textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                    textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                    stock = int.Parse (dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString());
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
                int st = int.Parse(textBox6.Text);
                if (st > stock)
                {
                    MessageBox.Show("Stock Level is :" + stock + "\n Enter <" + stock);
                    return;
                }

                float price = float.Parse(textBox5.Text);
                float total = price * st;
                textBox7.Text = total.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        void bindgrid2()
        {
            adp = new SqlDataAdapter("select * from salestable", con);
            dt = new DataTable();
            adp.Fill(dt);
            dataGridView2.DataSource = dt;
            float totamt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                totamt = totamt + float.Parse (dt.Rows[i]["totamt"].ToString());
            
            }

            textBox8.Text = totamt.ToString();

        }
        private void button2_Click(object sender, EventArgs e)
        {
            try 
            {
                cmd = new SqlCommand("select isnull(max(sid), 0)+1 from salestable1", con);
                int sid = int.Parse(cmd.ExecuteScalar().ToString());
                cmd.Dispose();

                cmd = new SqlCommand("insert into salestable values(@sid,@pid,@bname,@pname,@price,@totqty,@totamt)", con);
                cmd.Parameters .AddWithValue ("sid",sid );
                cmd.Parameters .AddWithValue ("pid",textBox2 .Text );
                cmd.Parameters .AddWithValue ("bname",textBox3 .Text );
                cmd.Parameters .AddWithValue ("pname",textBox4 .Text );
                cmd.Parameters .AddWithValue ("price",textBox5 .Text );
                cmd.Parameters .AddWithValue ("totqty",textBox6 .Text );
                cmd.Parameters .AddWithValue ("totamt",textBox7 .Text );
                cmd.ExecuteNonQuery ();
                cmd.Dispose ();
                bindgrid2();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("select isnull(max(sid), 0)+1 from salestable1", con);
                int sid = int.Parse(cmd.ExecuteScalar().ToString());
                cmd.Dispose();

                AmountPayment ap=new AmountPayment(comboBox1 .SelectedItem .ToString(), textBox1 .Text , sid, float .Parse (textBox8 .Text ));
                ap.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
