
namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Manage_Reminders = new System.Windows.Forms.Button();
            this.Manage_Diary_Entries = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Reminders_Crystal_Report = new System.Windows.Forms.Button();
            this.Diary_Entries_Crystal_Report = new System.Windows.Forms.Button();
            this.Manage_Diary_Entries_Dis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Manage_Reminders
            // 
            this.Manage_Reminders.Location = new System.Drawing.Point(256, 306);
            this.Manage_Reminders.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Manage_Reminders.Name = "Manage_Reminders";
            this.Manage_Reminders.Size = new System.Drawing.Size(251, 34);
            this.Manage_Reminders.TabIndex = 0;
            this.Manage_Reminders.Text = "Manage Reminders (Disconnected)";
            this.Manage_Reminders.UseVisualStyleBackColor = true;
            this.Manage_Reminders.Click += new System.EventHandler(this.Manage_Reminders_Click);
            // 
            // Manage_Diary_Entries
            // 
            this.Manage_Diary_Entries.Location = new System.Drawing.Point(63, 258);
            this.Manage_Diary_Entries.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Manage_Diary_Entries.Name = "Manage_Diary_Entries";
            this.Manage_Diary_Entries.Size = new System.Drawing.Size(248, 34);
            this.Manage_Diary_Entries.TabIndex = 1;
            this.Manage_Diary_Entries.Text = "Manage Diary Entries (Connected)";
            this.Manage_Diary_Entries.UseVisualStyleBackColor = true;
            this.Manage_Diary_Entries.Click += new System.EventHandler(this.Manage_Diary_Entries_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(291, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 38);
            this.label1.TabIndex = 2;
            this.label1.Text = "WELCOME";
            // 
            // Reminders_Crystal_Report
            // 
            this.Reminders_Crystal_Report.Location = new System.Drawing.Point(460, 354);
            this.Reminders_Crystal_Report.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Reminders_Crystal_Report.Name = "Reminders_Crystal_Report";
            this.Reminders_Crystal_Report.Size = new System.Drawing.Size(251, 31);
            this.Reminders_Crystal_Report.TabIndex = 3;
            this.Reminders_Crystal_Report.Text = "Reminders Crystal Report";
            this.Reminders_Crystal_Report.UseVisualStyleBackColor = true;
            this.Reminders_Crystal_Report.Click += new System.EventHandler(this.Reminders_Crystal_Report_Click);
            // 
            // Diary_Entries_Crystal_Report
            // 
            this.Diary_Entries_Crystal_Report.Location = new System.Drawing.Point(63, 354);
            this.Diary_Entries_Crystal_Report.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Diary_Entries_Crystal_Report.Name = "Diary_Entries_Crystal_Report";
            this.Diary_Entries_Crystal_Report.Size = new System.Drawing.Size(248, 31);
            this.Diary_Entries_Crystal_Report.TabIndex = 4;
            this.Diary_Entries_Crystal_Report.Text = "Diary Entries Crystal Report";
            this.Diary_Entries_Crystal_Report.UseVisualStyleBackColor = true;
            this.Diary_Entries_Crystal_Report.Click += new System.EventHandler(this.Diary_Entries_Crystal_Report_Click);
            // 
            // Manage_Diary_Entries_Dis
            // 
            this.Manage_Diary_Entries_Dis.Location = new System.Drawing.Point(423, 258);
            this.Manage_Diary_Entries_Dis.Name = "Manage_Diary_Entries_Dis";
            this.Manage_Diary_Entries_Dis.Size = new System.Drawing.Size(288, 29);
            this.Manage_Diary_Entries_Dis.TabIndex = 5;
            this.Manage_Diary_Entries_Dis.Text = "Manage Diary Entries (Disconnected)";
            this.Manage_Diary_Entries_Dis.UseVisualStyleBackColor = true;
            this.Manage_Diary_Entries_Dis.Click += new System.EventHandler(this.Manage_Diary_Entries_Dis_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Manage_Diary_Entries_Dis);
            this.Controls.Add(this.Diary_Entries_Crystal_Report);
            this.Controls.Add(this.Reminders_Crystal_Report);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Manage_Diary_Entries);
            this.Controls.Add(this.Manage_Reminders);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Manage_Reminders;
        private System.Windows.Forms.Button Manage_Diary_Entries;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Reminders_Crystal_Report;
        private System.Windows.Forms.Button Diary_Entries_Crystal_Report;
        private System.Windows.Forms.Button Manage_Diary_Entries_Dis;
    }
}

