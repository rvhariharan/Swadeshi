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
    public partial class WorkerMainForm : Form
    {
        public WorkerMainForm()
        {
            InitializeComponent();
        }

        private void WorkerMainForm_Load(object sender, EventArgs e)
        {
            this.Width = 1382;
            this.Height = 744;
        }

        private void amountUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AmountForm af = new AmountForm();
            af.MdiParent = this;
            af.Show();


        }

        private void viewAmountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerViewStudentBalanceAmount wv = new WorkerViewStudentBalanceAmount();
            wv.MdiParent = this;
            wv.Show();

        }

        private void salesProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentPurchaseProduct sp = new StudentPurchaseProduct();
            sp.MdiParent = this;
            sp.Show();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void salesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerViewSalesReport wv = new WorkerViewSalesReport();
            wv.MdiParent =this;
            wv.Show();
        }

        private void viewDepositToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerViewStudentDepositCostDetails wv = new WorkerViewStudentDepositCostDetails();
            wv.MdiParent = this;
            wv.Show();
        }

        private void viewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkerViewStudentDetails wv = new WorkerViewStudentDetails();
            wv.MdiParent = this;
            wv.Show();
        }

    }
}
