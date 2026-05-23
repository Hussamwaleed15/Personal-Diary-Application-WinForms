namespace WindowsFormsApp1
{
    partial class Form6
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
            this.Update_btn = new System.Windows.Forms.Button();
            this.search_keyword = new System.Windows.Forms.Button();
            this.data_grid = new System.Windows.Forms.DataGridView();
            this.tb = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.data_grid)).BeginInit();
            this.SuspendLayout();
            // 
            // Update_btn
            // 
            this.Update_btn.Location = new System.Drawing.Point(619, 411);
            this.Update_btn.Name = "Update_btn";
            this.Update_btn.Size = new System.Drawing.Size(217, 94);
            this.Update_btn.TabIndex = 5;
            this.Update_btn.Text = "Update";
            this.Update_btn.UseVisualStyleBackColor = true;
            this.Update_btn.Click += new System.EventHandler(this.Update_btn_Click);
            // 
            // search_keyword
            // 
            this.search_keyword.Location = new System.Drawing.Point(25, 127);
            this.search_keyword.Name = "search_keyword";
            this.search_keyword.Size = new System.Drawing.Size(226, 94);
            this.search_keyword.TabIndex = 7;
            this.search_keyword.Text = "Search by keyword";
            this.search_keyword.UseVisualStyleBackColor = true;
            this.search_keyword.Click += new System.EventHandler(this.search_keyword_Click);
            // 
            // data_grid
            // 
            this.data_grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.data_grid.Location = new System.Drawing.Point(276, 35);
            this.data_grid.Name = "data_grid";
            this.data_grid.RowHeadersWidth = 51;
            this.data_grid.RowTemplate.Height = 24;
            this.data_grid.Size = new System.Drawing.Size(649, 312);
            this.data_grid.TabIndex = 8;
            // 
            // tb
            // 
            this.tb.Location = new System.Drawing.Point(25, 275);
            this.tb.Name = "tb";
            this.tb.Size = new System.Drawing.Size(226, 22);
            this.tb.TabIndex = 9;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(937, 590);
            this.Controls.Add(this.tb);
            this.Controls.Add(this.data_grid);
            this.Controls.Add(this.search_keyword);
            this.Controls.Add(this.Update_btn);
            this.Name = "Form6";
            this.Text = "Manage Reminders";
            this.Load += new System.EventHandler(this.FrmDisconnected_Load);
            ((System.ComponentModel.ISupportInitialize)(this.data_grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Update_btn;
        private System.Windows.Forms.Button search_keyword;
        private System.Windows.Forms.DataGridView data_grid;
        private System.Windows.Forms.TextBox tb;
    }
}