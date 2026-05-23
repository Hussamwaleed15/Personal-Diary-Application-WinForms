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
    public partial class Form6 : Form
    {
        string constr = "User Id=scott;Password=tiger;Data Source=orcl";

        OracleDataAdapter adapter;
        DataSet dataSet;
        OracleCommandBuilder builder;

        public Form6()
        {
            InitializeComponent();
        }
     

        

        private void Update_btn_Click(object sender, EventArgs e)
        {
            builder = new OracleCommandBuilder(adapter);
            adapter.Update(dataSet.Tables[0]);
            MessageBox.Show("Updated Successfully");
        }

        private void search_keyword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                MessageBox.Show("Please Enter Keyword!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string cmdstr = @"select ENTRYID, USERID ,TITLE ,CONTENT , KEYWORDS 
                              from DiaryEntries 
                              where KEYWORDS = :keywords";
            adapter = new OracleDataAdapter(cmdstr, constr);
            adapter.SelectCommand.Parameters.Add("keyword", tb.Text);
            dataSet = new DataSet();
            adapter.Fill(dataSet);
            data_grid.DataSource = dataSet.Tables[0];
        }
        private void FrmDisconnected_Load(object sender, EventArgs e)
        {

        }
    }
}