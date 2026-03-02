namespace WinFormsApp32
{
    partial class StudentList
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            txtId = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            dataGridView1 = new DataGridView();
            btnSave = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 44);
            label1.Name = "label1";
            label1.Size = new Size(189, 21);
            label1.TabIndex = 0;
            label1.Text = " STUDENT MASTER LIST";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(486, 44);
            label2.Name = "label2";
            label2.Size = new Size(267, 21);
            label2.TabIndex = 1;
            label2.Text = "UPDATE STUDENT IMFORMATION";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(477, 125);
            label3.Name = "label3";
            label3.Size = new Size(31, 21);
            label3.TabIndex = 2;
            label3.Text = "ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(402, 151);
            label4.Name = "label4";
            label4.Size = new Size(107, 21);
            label4.TabIndex = 3;
            label4.Text = "FIRST NAME:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(406, 182);
            label5.Name = "label5";
            label5.Size = new Size(103, 21);
            label5.TabIndex = 4;
            label5.Text = "LAST NAME:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(433, 205);
            label6.Name = "label6";
            label6.Size = new Size(76, 21);
            label6.TabIndex = 5;
            label6.Text = "COURSE:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(428, 234);
            label7.Name = "label7";
            label7.Size = new Size(81, 21);
            label7.TabIndex = 6;
            label7.Text = "SECTION:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(465, 265);
            label8.Name = "label8";
            label8.Size = new Size(45, 21);
            label8.TabIndex = 7;
            label8.Text = "AGE:";
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(515, 205);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(238, 23);
            cbCourse.TabIndex = 13;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(515, 236);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(238, 23);
            cbSection.TabIndex = 14;
            // 
            // txtId
            // 
            txtId.Location = new Point(514, 120);
            txtId.Name = "txtId";
            txtId.Size = new Size(241, 23);
            txtId.TabIndex = 15;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(515, 149);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(241, 23);
            txtFirstName.TabIndex = 16;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(515, 178);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(241, 23);
            txtLastName.TabIndex = 17;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(516, 265);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(241, 23);
            txtAge.TabIndex = 18;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.AppWorkspace;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(145, 108);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 32);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 112);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(127, 23);
            txtSearch.TabIndex = 20;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.AppWorkspace;
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(294, 44);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(106, 32);
            btnRefresh.TabIndex = 21;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(13, 151);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(387, 265);
            dataGridView1.TabIndex = 22;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.AppWorkspace;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(514, 303);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(239, 32);
            btnSave.TabIndex = 23;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.AppWorkspace;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(514, 341);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(239, 32);
            btnDelete.TabIndex = 24;
            btnDelete.Text = "DELETE RECORD";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(817, 487);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(dataGridView1);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtId);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private TextBox txtId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private DataGridView dataGridView1;
        private Button btnSave;
        private Button btnDelete;
    }
}