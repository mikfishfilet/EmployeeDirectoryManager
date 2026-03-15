using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeeDirectoryManager
{
    public partial class MainForm : Form
    {
    private EmployeeManager manager = new EmployeeManager();
    private string filePath = "employees.csv";
        public MainForm()
        {
            InitializeComponent();
        }
        // Refresh the DataGridView
        void RefreshGrid()
        {
            dGVEmployees.DataSource = null;
            dGVEmployees.DataSource = manager.Employees;
        }
        // Add employees
        void AddEmployee()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmployeeID.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                    string.IsNullOrWhiteSpace(txtRole.Text) ||
                    string.IsNullOrWhiteSpace(txtSalary.Text) ||
                    string.IsNullOrWhiteSpace(dtpHireDate.Text))
                {
                    MessageBox.Show("All fields are required.");
                    return;
                }

                if (!double.TryParse(txtSalary.Text, out double salary) || salary < 0)
                {
                    MessageBox.Show("Salary must be a numeric value ≥ 0.");
                    return;
                }

                if (!DateTime.TryParse(dtpHireDate.Text, out DateTime hireDate))
                {
                    MessageBox.Show("Invalid hire date.");
                    return;
                }

                if (hireDate > DateTime.Today)
                {
                    MessageBox.Show("Hire date cannot be in the future.");
                    return;
                }
                var employee = new Employee(
                    txtEmployeeID.Text,
                    txtFullName.Text,
                    txtDepartment.Text,
                    txtRole.Text,
                    double.Parse(txtSalary.Text),
                    DateTime.Parse(dtpHireDate.Text)
                    );
                manager.AddEmployee(employee);

                RefreshGrid();

                MessageBox.Show("Employee added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding employee: {ex.Message}");
            }
        }

        // Update Employee
        void UpdateEmployee()
        {
            try
            {

                var employee = new Employee(
                    txtEmployeeID.Text,
                    txtFullName.Text,
                    txtDepartment.Text,
                    txtRole.Text,
                    double.Parse(txtSalary.Text),
                    DateTime.Parse(dtpHireDate.Text)
                    );
                manager.UpdateEmployee(employee);
                RefreshGrid();
                MessageBox.Show("Employee updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errow updating Employee: {ex.Message}");
            }
        }

        // Delete Employee
        void DeleteEmployee()
        {
            string id = txtEmployeeID.Text;
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Enter a valid employee ID.");
                return;
            }
            bool removed = manager.RemoveEmployee(id);
            if (removed)
            {
                RefreshGrid();
                MessageBox.Show("Employee deleted.");
            }
            else
            {
                MessageBox.Show("Employee not found.");
            }
        
        }

        // Save Employees
        void SaveEmployees()
        {
            try
            {
                manager.SaveToCsv(filePath);
                MessageBox.Show("Employees saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving employees: {ex.Message}");
            }
        }

        // Load Employees
        void LoadEmployees()
        {
            try
            {
                manager.LoadFromCsv(filePath);
                RefreshGrid();
                MessageBox.Show("Employees loaded successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}");
            }
        }
        // BUTTON EVENTS

        private void button1_Click(object sender, EventArgs e)
        {
            AddEmployee();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateEmployee();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DeleteEmployee();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SaveEmployees();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // When clicking a row in the grid, fill the textboxes
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dGVEmployees.CurrentRow == null) return;

            var emp = dGVEmployees.CurrentRow.DataBoundItem as Employee;

            if (emp == null) return;

            txtEmployeeID.Text = emp.Id;
            txtFullName.Text = emp.FullName;
            txtDepartment.Text = emp.Department;
            txtRole.Text = emp.Role;
            txtSalary.Text = emp.Salary.ToString();
            dtpHireDate.Text = emp.HireDate.ToString("yyyy-MM-dd");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
