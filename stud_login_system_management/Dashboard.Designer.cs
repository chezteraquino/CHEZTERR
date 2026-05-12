namespace stud_login_system_management
{
    partial class Dashboard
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
            dgvStudents = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRegister = new Button();
            txtAge = new TextBox();
            txtLastname = new TextBox();
            cmbSection = new ComboBox();
            cmbCourse = new ComboBox();
            txtFirstname = new TextBox();
            txtID = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label8 = new Label();
            btnSave = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 22);
            label1.Name = "label1";
            label1.Size = new Size(311, 25);
            label1.TabIndex = 1;
            label1.Text = "STUDENT MANAGEMENT SYSTEM";
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = Color.LavenderBlush;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(29, 126);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(431, 248);
            dgvStudents.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(157, 71);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(161, 23);
            txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(29, 71);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(29, 400);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(122, 38);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click_1;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F);
            txtAge.Location = new Point(648, 329);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(191, 29);
            txtAge.TabIndex = 27;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 12F);
            txtLastname.Location = new Point(649, 190);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(191, 29);
            txtLastname.TabIndex = 26;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 12F);
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(648, 285);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(192, 29);
            cmbSection.TabIndex = 25;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 12F);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(648, 235);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(192, 29);
            cmbCourse.TabIndex = 24;
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Segoe UI", 12F);
            txtFirstname.Location = new Point(649, 135);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(191, 29);
            txtFirstname.TabIndex = 23;
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 12F);
            txtID.Location = new Point(649, 85);
            txtID.Name = "txtID";
            txtID.Size = new Size(191, 29);
            txtID.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(578, 329);
            label7.Name = "label7";
            label7.Size = new Size(48, 21);
            label7.TabIndex = 21;
            label7.Text = "Age :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(551, 288);
            label6.Name = "label6";
            label6.Size = new Size(75, 21);
            label6.TabIndex = 20;
            label6.Text = "Section :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(556, 238);
            label5.Name = "label5";
            label5.Size = new Size(70, 21);
            label5.TabIndex = 19;
            label5.Text = "Course :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(528, 190);
            label4.Name = "label4";
            label4.Size = new Size(98, 21);
            label4.TabIndex = 18;
            label4.Text = "Last Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(528, 138);
            label3.Name = "label3";
            label3.Size = new Size(100, 21);
            label3.TabIndex = 17;
            label3.Text = "First Name :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(593, 88);
            label2.Name = "label2";
            label2.Size = new Size(35, 21);
            label2.TabIndex = 16;
            label2.Text = "ID :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(693, 38);
            label8.Name = "label8";
            label8.Size = new Size(147, 25);
            label8.TabIndex = 28;
            label8.Text = "STUDENT INFO";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SpringGreen;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(551, 398);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(122, 38);
            btnSave.TabIndex = 29;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Crimson;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(732, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 38);
            btnDelete.TabIndex = 30;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(876, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(label8);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtFirstname);
            Controls.Add(txtID);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnRegister);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvStudents);
            Controls.Add(label1);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += Dashboard_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvStudents;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRegister;
        private TextBox txtAge;
        private TextBox txtLastname;
        private ComboBox cmbSection;
        private ComboBox cmbCourse;
        private TextBox txtFirstname;
        private TextBox txtID;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label8;
        private Button btnSave;
        private Button btnDelete;
    }
}