using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        string constr = "Data Source=orcl;User Id=scott;Password=tiger;";
        public Form2()
        {
            InitializeComponent();
        }

        private void Insert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserID.Text))
            {
                MessageBox.Show("Please enter User ID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();

            int maxID, newID;
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SELECT MAX(EntryID) FROM DiaryEntries";
            try
            {
                maxID = Convert.ToInt32(cmd.ExecuteScalar().ToString());
                newID = maxID + 1;
            }
            catch
            {
                newID = 1;
            }

            cmd.CommandText = "INSERT INTO DiaryEntries (EntryID, UserID, Title, Content, Keywords, EntryDate) VALUES (:id, :userId, :title, :content, :keyword, :entryDate)";
            cmd.Parameters.Add("id", newID);
            cmd.Parameters.Add("userId", UserID.Text);
            cmd.Parameters.Add("title", title.Text);
            cmd.Parameters.Add("content", content.Text);
            cmd.Parameters.Add("keyword", key.Text);
            cmd.Parameters.Add("entryDate", DateTime.Now);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Diary added successfully! Your new Entry ID is: " + newID);
            conn.Close();
        }

        private void Select_Rows_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(key.Text))
            {
                MessageBox.Show("Please Enter Keyword!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = @"SELECT d.EntryID, d.UserID, u.Username, d.Title, d.Content, d.EntryDate 
                    FROM DiaryEntries d 
                    INNER JOIN Users u 
                    ON d.UserID = u.UserID 
                    WHERE d.Keywords LIKE :keyword";
          
            cmd.Parameters.Add("keyword",key.Text);
            OracleDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            dr.Close();
            conn.Close();
        }

        private void SelectOneRow_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GetDiaryEntryDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("d_id", id.Text);

            cmd.Parameters.Add("d_userid", OracleDbType.Int32).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("d_title", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("d_content", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("d_date", OracleDbType.Date).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("d_keyword", OracleDbType.Varchar2, 500).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("d_username", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;

            try
            {
                cmd.ExecuteNonQuery();

                DataTable dt = new DataTable();
                dt.Columns.Add("EntryID");
                dt.Columns.Add("UserID");
                dt.Columns.Add("Username");
                dt.Columns.Add("Title");
                dt.Columns.Add("Content");
                dt.Columns.Add("EntryDate");
                dt.Columns.Add("Keywords");

                dt.Rows.Add(
                    id.Text,
                    cmd.Parameters["d_userid"].Value.ToString(),
                    cmd.Parameters["d_username"].Value.ToString(),
                    cmd.Parameters["d_title"].Value.ToString(),
                    cmd.Parameters["d_content"].Value.ToString(),
                    cmd.Parameters["d_date"].Value.ToString(),
                    cmd.Parameters["d_keyword"].Value.ToString()
                );

                dataGridView1.DataSource = dt;
                MessageBox.Show("Entry retrieved successfully.");
            }
            catch
            {
               dataGridView1.DataSource = null;
               MessageBox.Show("ID Not Found.");
            }
              conn.Close();
            
        }
        private void Select_All_Rows_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "Get_All_Diaries";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);

            dataGridView1.DataSource = dt;

            dr.Close();
            conn.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
