namespace EmployeeDirectoryManager
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEmployeeID = new Label();
            txtEmployeeID = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblDepartment = new Label();
            txtDepartment = new TextBox();
            lblRole = new Label();
            txtRole = new TextBox();
            lblSalary = new Label();
            txtSalary = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            btnExit = new Button();
            dGVEmployees = new DataGridView();
            lblStatus = new Label();
            dtpHireDate = new DateTimePicker();
            lblHireDate = new Label();
            ((System.ComponentModel.ISupportInitialize)dGVEmployees).BeginInit();
            SuspendLayout();
            // 
            // lblEmployeeID
            // 
            lblEmployeeID.AutoSize = true;
            lblEmployeeID.Location = new Point(28, 22);
            lblEmployeeID.Name = "lblEmployeeID";
            lblEmployeeID.Size = new Size(76, 15);
            lblEmployeeID.TabIndex = 0;
            lblEmployeeID.Text = "Employee ID:";
            lblEmployeeID.Click += label1_Click;
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(110, 19);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.Size = new Size(58, 23);
            txtEmployeeID.TabIndex = 1;
            txtEmployeeID.TextChanged += textBox1_TextChanged;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(204, 22);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(64, 15);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name:";
            lblFullName.Click += label2_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(274, 19);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(100, 23);
            txtFullName.TabIndex = 3;
            txtFullName.TextChanged += textBox2_TextChanged;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(28, 61);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(73, 15);
            lblDepartment.TabIndex = 4;
            lblDepartment.Text = "Department:";
            lblDepartment.Click += label3_Click;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(110, 58);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(100, 23);
            txtDepartment.TabIndex = 5;
            txtDepartment.TextChanged += textBox3_TextChanged;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(235, 61);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(33, 15);
            lblRole.TabIndex = 6;
            lblRole.Text = "Role:";
            lblRole.Click += label4_Click;
            // 
            // txtRole
            // 
            txtRole.Location = new Point(274, 58);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(183, 23);
            txtRole.TabIndex = 7;
            txtRole.TextChanged += textBox4_TextChanged;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(60, 98);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(41, 15);
            lblSalary.TabIndex = 8;
            lblSalary.Text = "Salary:";
            lblSalary.Click += label5_Click;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(110, 95);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(100, 23);
            txtSalary.TabIndex = 9;
            txtSalary.TextChanged += textBox5_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 132);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(93, 132);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(193, 132);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += button3_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(289, 132);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += button4_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(382, 132);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 16;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += button5_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(474, 132);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 17;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += button6_Click;
            // 
            // dGVEmployees
            // 
            dGVEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGVEmployees.Location = new Point(12, 181);
            dGVEmployees.Name = "dGVEmployees";
            dGVEmployees.Size = new Size(537, 200);
            dGVEmployees.TabIndex = 18;
            dGVEmployees.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 393);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 19;
            lblStatus.Text = "Status:";
            lblStatus.Click += label7_Click;
            // 
            // dtpHireDate
            // 
            dtpHireDate.Location = new Point(274, 97);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new Size(200, 23);
            dtpHireDate.TabIndex = 20;
            // 
            // lblHireDate
            // 
            lblHireDate.AutoSize = true;
            lblHireDate.Location = new Point(209, 103);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new Size(59, 15);
            lblHireDate.TabIndex = 21;
            lblHireDate.Text = "Hire Date:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(561, 450);
            Controls.Add(lblHireDate);
            Controls.Add(dtpHireDate);
            Controls.Add(lblStatus);
            Controls.Add(dGVEmployees);
            Controls.Add(btnExit);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtSalary);
            Controls.Add(lblSalary);
            Controls.Add(txtRole);
            Controls.Add(lblRole);
            Controls.Add(txtDepartment);
            Controls.Add(lblDepartment);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(txtEmployeeID);
            Controls.Add(lblEmployeeID);
            Name = "Form1";
            Text = "Employee Directory Manager";
            ((System.ComponentModel.ISupportInitialize)dGVEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployeeID;
        private TextBox txtEmployeeID;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblDepartment;
        private TextBox txtDepartment;
        private Label lblRole;
        private TextBox txtRole;
        private Label lblSalary;
        private TextBox txtSalary;
        private TextBox textBox6;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSave;
        private Button btnLoad;
        private Button btnExit;
        private DataGridView dGVEmployees;
        private Label lblStatus;
        private DateTimePicker dtpHireDate;
        private Label lblHireDate;
    }
}
