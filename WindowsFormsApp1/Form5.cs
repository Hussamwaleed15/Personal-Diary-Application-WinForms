using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace WindowsFormsApp1
{
    public partial class Form5 : Form
    {
        CrystalReport2 cr;
        public Form5()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            cr = new CrystalReport2();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                cr.SetParameterValue(1, int.Parse(textBox2.Text));
                cr.SetParameterValue(0, textBox1.Text);
                crystalReportViewer1.ReportSource = cr;
            }
            catch
            {
                MessageBox.Show("Enter User ID first.");
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
