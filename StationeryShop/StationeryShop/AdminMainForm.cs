using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StationeryShop
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
        }

        private void AdminMainForm_Load(object sender, EventArgs e)
        {
            this.Width = 1382;
            this.Height = 744;
        }

        private void newWorkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerRegistration wr = new WorkerRegistration();
            wr.MdiParent = this;
            wr.Show();
        }

        private void viewWorkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminViewWorkerDetails av = new AdminViewWorkerDetails();
            av.MdiParent = this;
            av.Show();
        }

        private void newStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentRegistration sr = new StudentRegistration();
            sr.MdiParent = this;
            sr.Show();
        }

        private void viewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminViewStudentDetails av = new AdminViewStudentDetails();
            av.MdiParent = this;
            av.Show();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void newProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddProductDetails ap = new AddProductDetails();
            ap.MdiParent = this;
            ap.Show();
        }

        private void viewProductAndUpdateStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewProductDetails vp = new ViewProductDetails();
            vp.MdiParent = this;
            vp.Show();

        }

        private void salesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminViewSalesReport sr = new AdminViewSalesReport();
            sr.MdiParent = this;
            sr.Show();
            
        }

        private void amountUpdattionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminUpdateAmount au = new AdminUpdateAmount();
            au.MdiParent = this;
            au.Show();
        }

        private void viewDepositDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminViewStudentDepositCostDetails av = new AdminViewStudentDepositCostDetails();
            av.MdiParent = this;
            av.Show();
        }
    }
}
