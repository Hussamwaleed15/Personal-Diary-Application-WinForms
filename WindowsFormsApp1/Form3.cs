using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using Oracle.ManagedDataAccess.Client;
using Oracle.DataAccess.Client;
namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        string constr = "User Id=scott;Password=tiger;Data Source=orcl";

        DataSet ds = new DataSet();

        public Form3()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                string cmdstr = "select REMINDERID, USERID, REMINDERTEXT, REMINDERDATE from REMINDERS";
                OracleDataAdapter da = new OracleDataAdapter(cmdstr, constr);

                ds.Clear();
                da.Fill(ds);

                ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["REMINDERID"] };

                dgvReminders.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void SEARCH_Click(object sender, EventArgs e)
        {
            try
            {
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show(" Load !");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    dgvReminders.DataSource = ds.Tables[0];
                    return;
                }

                DataView dv = new DataView(ds.Tables[0]);
                dv.RowFilter = $"USERID = {textBox1.Text}";
                dgvReminders.DataSource = dv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("ERROR!");
                    return;
                }

                string cmdstr = "select REMINDERID, USERID, REMINDERTEXT, REMINDERDATE from REMINDERS";
                OracleDataAdapter adapter = new OracleDataAdapter(cmdstr, constr);

                OracleCommandBuilder builder = new OracleCommandBuilder(adapter);

                adapter.Update(ds.Tables[0]);

                MessageBox.Show("DONE!");
                btnLoad_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save Error: " + ex.Message);
            }
        }

        private void FrmDisconnected_Load(object sender, EventArgs e)
        {

        }
    }
}