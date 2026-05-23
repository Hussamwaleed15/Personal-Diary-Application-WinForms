namespace WindowsFormsApp1
{
    partial class Form2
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
            this.id = new System.Windows.Forms.TextBox();
            this.content = new System.Windows.Forms.TextBox();
            this.key = new System.Windows.Forms.TextBox();
            this.Insert = new System.Windows.Forms.Button();
            this.Select_Rows = new System.Windows.Forms.Button();
            this.SelectOneRow = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Select_All_Rows = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.UserID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(126, 48);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(119, 22);
            this.id.TabIndex = 0;
            // 
            // content
            // 
            this.content.Location = new System.Drawing.Point(94, 120);
            this.content.Multiline = true;
            this.content.Name = "content";
            this.content.Size = new System.Drawing.Size(189, 116);
            this.content.TabIndex = 1;
            // 
            // key
            // 
            this.key.Location = new System.Drawing.Point(136, 258);
            this.key.Name = "key";
            this.key.Size = new System.Drawing.Size(100, 22);
            this.key.TabIndex = 13;
            // 
            // Insert
            // 
            this.Insert.Location = new System.Drawing.Point(359, 346);
            this.Insert.Name = "Insert";
            this.Insert.Size = new System.Drawing.Size(75, 23);
            this.Insert.TabIndex = 3;
            this.Insert.Text = "Insert";
            this.Insert.UseVisualStyleBackColor = true;
            this.Insert.Click += new System.EventHandler(this.Insert_Click);
            // 
            // Select_Rows
            // 
            this.Select_Rows.Location = new System.Drawing.Point(171, 397);
            this.Select_Rows.Name = "Select_Rows";
            this.Select_Rows.Size = new System.Drawing.Size(130, 23);
            this.Select_Rows.TabIndex = 6;
            this.Select_Rows.Text = "Select_Rows";
            this.Select_Rows.UseVisualStyleBackColor = true;
            this.Select_Rows.Click += new System.EventHandler(this.Select_Rows_Click);
            // 
            // SelectOneRow
            // 
            this.SelectOneRow.Location = new System.Drawing.Point(512, 397);
            this.SelectOneRow.Name = "SelectOneRow";
            this.SelectOneRow.Size = new System.Drawing.Size(124, 23);
            this.SelectOneRow.TabIndex = 7;
            this.SelectOneRow.Text = "SelectOneRow";
            this.SelectOneRow.UseVisualStyleBackColor = true;
            this.SelectOneRow.Click += new System.EventHandler(this.SelectOneRow_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(306, 28);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(482, 289);
            this.dataGridView1.TabIndex = 8;
            // 
            // Select_All_Rows
            // 
            this.Select_All_Rows.Location = new System.Drawing.Point(339, 397);
            this.Select_All_Rows.Name = "Select_All_Rows";
            this.Select_All_Rows.Size = new System.Drawing.Size(130, 23);
            this.Select_All_Rows.TabIndex = 9;
            this.Select_All_Rows.Text = "Select_All_Rows";
            this.Select_All_Rows.UseVisualStyleBackColor = true;
            this.Select_All_Rows.Click += new System.EventHandler(this.Select_All_Rows_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Entry ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 173);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Content";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 261);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 17);
            this.label3.TabIndex = 12;
            this.label3.Text = "Keyword";
            // 
            // title
            // 
            this.title.Location = new System.Drawing.Point(126, 85);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(119, 22);
            this.title.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(78, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 17);
            this.label4.TabIndex = 15;
            this.label4.Text = "Title";
            // 
            // UserID
            // 
            this.UserID.Location = new System.Drawing.Point(126, 12);
            this.UserID.Name = "UserID";
            this.UserID.Size = new System.Drawing.Size(119, 22);
            this.UserID.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(62, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 17);
            this.label5.TabIndex = 17;
            this.label5.Text = "UserID";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.UserID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.title);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Select_All_Rows);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.SelectOneRow);
            this.Controls.Add(this.Select_Rows);
            this.Controls.Add(this.Insert);
            this.Controls.Add(this.key);
            this.Controls.Add(this.content);
            this.Controls.Add(this.id);
            this.Name = "Form2";
            this.Text = "Manage Diary Entries";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.TextBox content;
        private System.Windows.Forms.TextBox key;
        private System.Windows.Forms.Button Insert;
        private System.Windows.Forms.Button Select_Rows;
        private System.Windows.Forms.Button SelectOneRow;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button Select_All_Rows;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox title;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox UserID;
        private System.Windows.Forms.Label label5;
    }
}

