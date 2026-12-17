using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public class Form1 : Form
    {
        // Colors
        private Color navy = Color.FromArgb(12, 24, 75);
        private Color blue = Color.FromArgb(25, 55, 145);
        private Color pale = Color.FromArgb(242, 245, 251);
        private Color ink = Color.FromArgb(35, 43, 60);

        // Employee records
        private List<Employee> employees = new List<Employee>();
        private Employee selectedEmployee;

        // Main panels
        private Panel sidebar;
        private Panel page;
        private Label pageTitle;

        // Tables
        private DataGridView dashboardGrid;
        private DataGridView employeesGrid;
        private DataGridView addEmployeeGrid;

        // Add employee controls
        private TextBox txtName;
        private DateTimePicker dtpBirthday;
        private ComboBox cmbDepartment;
        private Button saveEmployeeButton;

        // Payroll controls
        private ComboBox cmbPayrollEmployee;
        private TextBox txtHours;
        private Label lblPayrollDepartment;
        private Label lblPayrollRate;
        private Label lblPayrollResult;
        private Employee selectedDashboardEmployee;

        private string[] departmentNames =
        {
            "Computer Tech",
            "Managers",
            "Production",
            "Engineers"
        };

        public Form1()
        {
            Text = "Employee Management System";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1250, 780);
            BackColor = pale;
            Font = new Font("Segoe UI", 10F);

            ShowMainSystem();
        }

        // MAIN APPLICATION WINDOW
        private void ShowMainSystem()
        {
            Controls.Clear();

            sidebar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(260, 750),
                BackColor = navy
            };

            Controls.Add(sidebar);

            Label systemTitle = new Label
            {
                Text = "EMPLOYEE\nMANAGEMENT",
                Location = new Point(20, 25),
                Size = new Size(220, 70),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17, FontStyle.Bold)
            };

            sidebar.Controls.Add(systemTitle);

            // Navigation buttons
            AddNavigationButton("Dashboard", 135, ShowDashboard);
            AddNavigationButton("Employees", 190, ShowEmployees);
            AddNavigationButton("Add Employee", 245, () => ShowAddEmployee());
            AddNavigationButton("Payroll", 300, ShowPayroll);
            AddNavigationButton("Department", 355, ShowDepartments);

            page = new Panel
            {
                Location = new Point(260, 0),
                Size = new Size(975, 750),
                BackColor = pale,
                AutoScroll = true
            };

            Controls.Add(page);

            ShowDashboard();
        }

        // NAVIGATION BUTTONS
        private void AddNavigationButton(string text, int top, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(20, top),
                Size = new Size(220, 45),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, e) => action();

            sidebar.Controls.Add(button);
        }

        // PREPARE PAGE
        private void PreparePage(string title)
        {
            page.Controls.Clear();

            pageTitle = new Label
            {
                Text = title,
                Location = new Point(8, 20),
                Size = new Size(700, 40),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = navy
            };

            page.Controls.Add(pageTitle);
        }

        // CREATE BUTTON
        private Button MakeButton(string text, int x, int y, int width, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, e) => action();

            return button;
        }

        // CREATE TABLE
        private DataGridView CreateTable(int x, int y, int width, int height)
        {
            DataGridView grid = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;

            return grid;
        }

        // CREATE STAT CARD
        private void AddStatCard(string title, string value, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(240, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(10, 7),
                Size = new Size(215, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = ink
            };

            Label valueLabel = new Label
            {
                Text = value,
                Location = new Point(10, 27),
                Size = new Size(215, 28),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = blue
            };

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);

            page.Controls.Add(card);
        }

        // DASHBOARD PAGE
        private void ShowDashboard()
        {
            PreparePage("Dashboard");

            Label totalLabel = new Label
            {
                Text = "Total Employees: " + employees.Count,
                Location = new Point(8, 75),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = blue
            };

            page.Controls.Add(totalLabel);

            AddStatCard(
                "RECORDED PAYROLL",
                employees.Sum(x => x.TotalSalary).ToString("C2"),
                445,
                60);

            dashboardGrid = CreateTable(8, 125, 920, 480);

            dashboardGrid.Columns.Add("name", "Employee Name");
            dashboardGrid.Columns.Add("birthday", "Birthday");
            dashboardGrid.Columns.Add("department", "Department");
            dashboardGrid.Columns.Add("hours", "Hours Worked");
            dashboardGrid.Columns.Add("salary", "Total Salary");

            page.Controls.Add(dashboardGrid);

            RefreshAllTables();
        }

        // EMPLOYEES PAGE
        private void ShowEmployees()
        {
            PreparePage("Employees");

            employeesGrid = CreateTable(8, 90, 920, 390);

            employeesGrid.Columns.Add("Name", "Employee Name");
            employeesGrid.Columns.Add("Birthday", "Birthday");
            employeesGrid.Columns.Add("Department", "Department");

            page.Controls.Add(employeesGrid);

            // Select an employee by clicking a row
            employeesGrid.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < employees.Count)
                {
                    selectedEmployee = employees[e.RowIndex];
                }
            };

            // Edit selected employee
            Button edit = MakeButton(
                "EDIT SELECTED", 8, 510, 180, EditSelectedEmployee);

            page.Controls.Add(edit);

            // Delete selected employee
            Button delete = MakeButton(
                "DELETE SELECTED", 205, 510, 180, DeleteSelectedEmployee);

            page.Controls.Add(delete);

            RefreshAllTables();
        }

        // OPEN SELECTED EMPLOYEE FOR EDITING
        private void EditSelectedEmployee()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            ShowAddEmployee(selectedEmployee);
        }

        // ADD EMPLOYEE PAGE
        private void ShowAddEmployee(Employee employeeToEdit = null)
        {
            PreparePage("Add Employee");

            Label nameLabel = new Label
            {
                Text = "Employee Name",
                Location = new Point(8, 75),
                Size = new Size(180, 25)
            };

            page.Controls.Add(nameLabel);

            txtName = new TextBox
            {
                Location = new Point(8, 103),
                Size = new Size(280, 30)
            };

            page.Controls.Add(txtName);

            Label birthdayLabel = new Label
            {
                Text = "Birthday",
                Location = new Point(320, 75),
                Size = new Size(180, 25)
            };

            page.Controls.Add(birthdayLabel);

            dtpBirthday = new DateTimePicker
            {
                Location = new Point(320, 103),
                Size = new Size(220, 30),
                Format = DateTimePickerFormat.Short
            };

            page.Controls.Add(dtpBirthday);

            Label departmentLabel = new Label
            {
                Text = "Department",
                Location = new Point(570, 75),
                Size = new Size(180, 25)
            };

            page.Controls.Add(departmentLabel);

            cmbDepartment = new ComboBox
            {
                Location = new Point(570, 103),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbDepartment.Items.AddRange(departmentNames);
            page.Controls.Add(cmbDepartment);

            saveEmployeeButton = MakeButton(
                "ADD EMPLOYEE", 8, 155, 160, SaveEmployeeRecord);

            page.Controls.Add(saveEmployeeButton);

            page.Controls.Add(MakeButton(
                "CLEAR", 180, 155, 120, ClearEmployeeFields));

            // Edit button
            Button edit = MakeButton(
                "EDIT", 302, 155, 135, EditEmployeeRecord);

            page.Controls.Add(edit);

            addEmployeeGrid = CreateTable(8, 220, 920, 350);

            addEmployeeGrid.Columns.Add("Name", "Employee Name");
            addEmployeeGrid.Columns.Add("Birthday", "Birthday");
            addEmployeeGrid.Columns.Add("Department", "Department");

            page.Controls.Add(addEmployeeGrid);

            RefreshAllTables();

            // Load existing employee information when editing
            if (employeeToEdit != null)
            {
                selectedEmployee = employeeToEdit;

                txtName.Text = employeeToEdit.Name;
                dtpBirthday.Value = employeeToEdit.Birthday;
                cmbDepartment.SelectedItem = employeeToEdit.Department;

                saveEmployeeButton.Text = "UPDATE EMPLOYEE";
            }
            else
            {
                selectedEmployee = null;
            }
        }

        // SAVE EMPLOYEE RECORD
        private void SaveEmployeeRecord()
        {
            if (selectedEmployee == null)
            {
                AddEmployeeRecord();
            }
            else
            {
                EditEmployeeRecord();
            }
        }

        // ADD EMPLOYEE RECORD
        private void AddEmployeeRecord()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the employee name.");
                txtName.Focus();
                return;
            }

            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a department.");
                cmbDepartment.Focus();
                return;
            }

            Employee employee = new Employee
            {
                Name = txtName.Text.Trim(),
                Birthday = dtpBirthday.Value.Date,
                Department = cmbDepartment.Text,
                HoursWorked = 0,
                TotalSalary = 0
            };

            employees.Add(employee);

            MessageBox.Show("Employee added successfully.");

            ClearEmployeeFields();
            RefreshAllTables();
        }

        // EDIT EMPLOYEE RECORD
        private void EditEmployeeRecord()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the employee name.");
                txtName.Focus();
                return;
            }

            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a department.");
                cmbDepartment.Focus();
                return;
            }

            selectedEmployee.Name = txtName.Text.Trim();
            selectedEmployee.Birthday = dtpBirthday.Value.Date;
            selectedEmployee.Department = cmbDepartment.Text;

            MessageBox.Show("Employee updated successfully.");

            ClearEmployeeFields();
            RefreshAllTables();
        }

        // DELETE SELECTED EMPLOYEE
        private void DeleteSelectedEmployee()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                employees.Remove(selectedEmployee);
                selectedEmployee = null;

                MessageBox.Show("Employee deleted successfully.");

                ShowEmployees();
            }
        }

        // LOAD EMPLOYEE FOR EDITING
        private void LoadSelectedEmployeeForEditing()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            ShowAddEmployee(selectedEmployee);
        }

        // CLEAR EMPLOYEE FIELDS
        private void ClearEmployeeFields()
        {
            if (txtName != null)
            {
                txtName.Clear();
            }

            if (dtpBirthday != null)
            {
                dtpBirthday.Value = DateTime.Today;
            }

            if (cmbDepartment != null)
            {
                cmbDepartment.SelectedIndex = -1;
            }

            selectedEmployee = null;

            if (saveEmployeeButton != null)
            {
                saveEmployeeButton.Text = "ADD EMPLOYEE";
            }
        }

        // DEPARTMENT PAGE
        private void ShowDepartments()
        {
            PreparePage("Departments");

            string[] departments =
            {
                "Computer Tech",
                "Managers",
                "Production",
                "Engineers"
            };

            int[,] positions =
            {
                { 8, 90 },
                { 485, 90 },
                { 8, 370 },
                { 485, 370 }
            };

            for (int i = 0; i < departments.Length; i++)
            {
                Panel departmentPanel = new Panel
                {
                    Location = new Point(positions[i, 0], positions[i, 1]),
                    Size = new Size(445, 245),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label departmentTitle = new Label
                {
                    Text = departments[i],
                    Location = new Point(12, 10),
                    Size = new Size(400, 30),
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = navy
                };

                departmentPanel.Controls.Add(departmentTitle);

                DataGridView departmentGrid = CreateTable(
                    10, 50, 420, 180);

                departmentGrid.Columns.Add(
                    "Name", "Employee Name");

                departmentGrid.Columns.Add(
                    "Birthday", "Birthday");

                departmentGrid.Tag = departments[i];

                departmentPanel.Controls.Add(departmentGrid);
                page.Controls.Add(departmentPanel);
            }

            RefreshAllTables();
        }

        // REFRESH ALL TABLES
        private void RefreshAllTables()
        {
            if (dashboardGrid != null)
            {
                dashboardGrid.Rows.Clear();

                foreach (Employee employee in employees)
                {
                    dashboardGrid.Rows.Add(
                        employee.Name,
                        employee.Birthday.ToShortDateString(),
                        employee.Department,
                        employee.HoursWorked,
                        employee.TotalSalary.ToString("C2"));
                }
            }

            if (employeesGrid != null)
            {
                employeesGrid.Rows.Clear();

                foreach (Employee employee in employees)
                {
                    employeesGrid.Rows.Add(
                        employee.Name,
                        employee.Birthday.ToShortDateString(),
                        employee.Department);
                }
            }

            if (addEmployeeGrid != null)
            {
                addEmployeeGrid.Rows.Clear();

                foreach (Employee employee in employees)
                {
                    addEmployeeGrid.Rows.Add(
                        employee.Name,
                        employee.Birthday.ToShortDateString(),
                        employee.Department);
                }
            }

            RefreshDepartmentTables();
        }

        // REFRESH DEPARTMENT TABLES
        private void RefreshDepartmentTables()
        {
            if (page == null || page.IsDisposed)
            {
                return;
            }

            foreach (Control control in page.Controls)
            {
                if (control is Panel departmentPanel)
                {
                    foreach (Control child in departmentPanel.Controls)
                    {
                        if (child is DataGridView departmentGrid &&
                            departmentGrid.Tag is string departmentName)
                        {
                            departmentGrid.Rows.Clear();

                            foreach (Employee employee in employees)
                            {
                                if (employee.Department == departmentName)
                                {
                                    departmentGrid.Rows.Add(
                                        employee.Name,
                                        employee.Birthday.ToShortDateString());
                                }
                            }
                        }
                    }
                }
            }
        }

        // PAYROLL PAGE
        private void ShowPayroll()
        {
            PreparePage("Payroll");

            Label employeeLabel = new Label
            {
                Text = "Select Employee",
                Location = new Point(8, 65),
                Size = new Size(180, 25)
            };

            page.Controls.Add(employeeLabel);

            cmbPayrollEmployee = new ComboBox
            {
                Location = new Point(8, 93),
                Size = new Size(300, 32),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            foreach (Employee employee in employees)
            {
                cmbPayrollEmployee.Items.Add(employee.Name);
            }

            page.Controls.Add(cmbPayrollEmployee);

            Label hoursLabel = new Label
            {
                Text = "Hours Worked",
                Location = new Point(8, 155),
                Size = new Size(180, 25)
            };

            page.Controls.Add(hoursLabel);

            txtHours = new TextBox
            {
                Location = new Point(8, 183),
                Size = new Size(200, 32)
            };

            page.Controls.Add(txtHours);

            lblPayrollDepartment = new Label
            {
                Text = "Department: -",
                Location = new Point(340, 65),
                Size = new Size(250, 30)
            };

            page.Controls.Add(lblPayrollDepartment);

            lblPayrollRate = new Label
            {
                Text = "Hourly Rate: -",
                Location = new Point(590, 65),
                Size = new Size(250, 30)
            };

            page.Controls.Add(lblPayrollRate);

            lblPayrollResult = new Label
            {
                Text = "₱0.00",
                Location = new Point(8, 250),
                Size = new Size(500, 60),
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = blue
            };

            page.Controls.Add(lblPayrollResult);

            // Update payroll information when an employee is selected
            cmbPayrollEmployee.SelectedIndexChanged += (s, e) =>
            {
                if (cmbPayrollEmployee.SelectedIndex >= 0)
                {
                    Employee employee =
                        employees[cmbPayrollEmployee.SelectedIndex];

                    selectedDashboardEmployee = employee;

                    lblPayrollDepartment.Text =
                        "Department: " + employee.Department;

                    lblPayrollRate.Text = "Hourly Rate: " +
                        GetHourlyRate(employee.Department).ToString("C2");

                    lblPayrollResult.Text =
                        employee.TotalSalary.ToString("C2");

                    txtHours.Text = employee.HoursWorked.ToString();
                }
            };

            page.Controls.Add(MakeButton(
                "CALCULATE SALARY",
                230,
                180,
                210,
                CalculateSalary));

            if (employees.Count > 0)
            {
                cmbPayrollEmployee.SelectedIndex = 0;
            }
        }

        // GET HOURLY RATE
        private decimal GetHourlyRate(string department)
        {
            switch (department)
            {
                case "Engineers":
                    return 300m;

                case "Computer Tech":
                    return 350m;

                case "Production":
                    return 100m;

                case "Managers":
                    return 250m;

                default:
                    return 0m;
            }
        }

        // CALCULATE SALARY
        private void CalculateSalary()
        {
            if (cmbPayrollEmployee == null ||
                cmbPayrollEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            decimal hours;

            if (!decimal.TryParse(txtHours.Text, out hours))
            {
                MessageBox.Show("Please enter a valid number of hours.");
                txtHours.Focus();
                return;
            }

            if (hours < 0)
            {
                MessageBox.Show("Hours worked cannot be negative.");
                txtHours.Focus();
                return;
            }

            Employee employee =
                employees[cmbPayrollEmployee.SelectedIndex];

            decimal rate =
                GetHourlyRate(employee.Department);

            decimal regularHours =
                Math.Min(hours, 8);

            decimal overtimeHours =
                Math.Max(hours - 8, 0);

            decimal regularPay =
                regularHours * rate;

            decimal overtimePay =
                overtimeHours * rate * 1.10m;

            decimal totalSalary =
                regularPay + overtimePay;

            employee.HoursWorked = hours;
            employee.TotalSalary = totalSalary;

            selectedDashboardEmployee = employee;

            lblPayrollDepartment.Text =
                "Department: " + employee.Department;

            lblPayrollRate.Text =
                "Hourly Rate: " + rate.ToString("C2");

            lblPayrollResult.Text =
                "Total Salary: " + totalSalary.ToString("C2");

            RefreshAllTables();

            MessageBox.Show("Salary calculated successfully.");
        }

        // EMPLOYEE CLASS
        private class Employee
        {
            public string Name { get; set; } = "";
            public DateTime Birthday { get; set; } = DateTime.Today;
            public string Department { get; set; } = "";
            public decimal HoursWorked { get; set; } = 0;
            public decimal TotalSalary { get; set; } = 0;
        }
    }
}
