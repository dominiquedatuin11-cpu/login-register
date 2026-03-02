namespace WinFormsApp32
{
    partial class RegisterStudent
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
            txtFirstName = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            cbSection = new ComboBox();
            cbCourse = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(128, 128);
            label1.Name = "label1";
            label1.Size = new Size(125, 30);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(128, 158);
            label2.Name = "label2";
            label2.Size = new Size(122, 30);
            label2.TabIndex = 1;
            label2.Text = "Last Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(193, 250);
            label3.Name = "label3";
            label3.Size = new Size(58, 30);
            label3.TabIndex = 2;
            label3.Text = "Age:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(158, 219);
            label4.Name = "label4";
            label4.Size = new Size(92, 30);
            label4.TabIndex = 3;
            label4.Text = "Section:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(164, 188);
            label5.Name = "label5";
            label5.Size = new Size(86, 30);
            label5.TabIndex = 4;
            label5.Text = "Course:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(248, 134);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(226, 23);
            txtFirstName.TabIndex = 5;
            txtFirstName.TextChanged += textBox1_TextChanged;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(248, 165);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(226, 23);
            txtLastname.TabIndex = 6;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(248, 255);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(226, 23);
            txtAge.TabIndex = 7;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(248, 225);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(226, 23);
            cbSection.TabIndex = 8;
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(248, 195);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(226, 23);
            cbCourse.TabIndex = 9;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbCourse);
            Controls.Add(cbSection);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtFirstName;
        private TextBox txtLastname;
        private TextBox txtAge;
        private ComboBox cbSection;
        private ComboBox cbCourse;
    }
}