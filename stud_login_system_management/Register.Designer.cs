namespace stud_login_system_management
{
    partial class Register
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
            btnSignup = new Button();
            txtID = new TextBox();
            txtFirstname = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(136, 12);
            label1.Name = "label1";
            label1.Size = new Size(186, 25);
            label1.TabIndex = 2;
            label1.Text = "REGISTER STUDENT";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(118, 90);
            label2.Name = "label2";
            label2.Size = new Size(35, 21);
            label2.TabIndex = 3;
            label2.Text = "ID :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(53, 140);
            label3.Name = "label3";
            label3.Size = new Size(100, 21);
            label3.TabIndex = 4;
            label3.Text = "First Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(53, 192);
            label4.Name = "label4";
            label4.Size = new Size(98, 21);
            label4.TabIndex = 5;
            label4.Text = "Last Name :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(81, 240);
            label5.Name = "label5";
            label5.Size = new Size(70, 21);
            label5.TabIndex = 6;
            label5.Text = "Course :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(76, 290);
            label6.Name = "label6";
            label6.Size = new Size(75, 21);
            label6.TabIndex = 7;
            label6.Text = "Section :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(103, 331);
            label7.Name = "label7";
            label7.Size = new Size(48, 21);
            label7.TabIndex = 8;
            label7.Text = "Age :";
            // 
            // btnSignup
            // 
            btnSignup.BackColor = Color.LavenderBlush;
            btnSignup.Location = new Point(160, 397);
            btnSignup.Name = "btnSignup";
            btnSignup.Size = new Size(121, 41);
            btnSignup.TabIndex = 9;
            btnSignup.Text = "Sign Up";
            btnSignup.UseVisualStyleBackColor = false;
            btnSignup.Click += btnSignup_Click;
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 12F);
            txtID.Location = new Point(174, 87);
            txtID.Name = "txtID";
            txtID.Size = new Size(191, 29);
            txtID.TabIndex = 10;
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Segoe UI", 12F);
            txtFirstname.Location = new Point(174, 137);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(191, 29);
            txtFirstname.TabIndex = 11;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 12F);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(173, 237);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(192, 29);
            cmbCourse.TabIndex = 12;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 12F);
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(173, 287);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(192, 29);
            cmbSection.TabIndex = 13;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 12F);
            txtLastname.Location = new Point(174, 192);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(191, 29);
            txtLastname.TabIndex = 14;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F);
            txtAge.Location = new Point(173, 331);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(191, 29);
            txtAge.TabIndex = 15;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(455, 460);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtFirstname);
            Controls.Add(txtID);
            Controls.Add(btnSignup);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            Load += Register_Load;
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
        private Button btnSignup;
        private TextBox txtID;
        private TextBox txtFirstname;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtLastname;
        private TextBox txtAge;
    }
}