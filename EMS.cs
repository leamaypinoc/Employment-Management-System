using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public class Form1 : Form
    {
        // Application colors
        private readonly Color navy = Color.FromArgb(12, 24, 75);
        private readonly Color blue = Color.FromArgb(25, 55, 145);
        private readonly Color pale = Color.FromArgb(242, 245, 251);
        private readonly Color ink = Color.FromArgb(35, 43, 60);

        // Employee collection
        private readonly List<Employee> employees = new List<Employee>();

        // Selected employee
        private Employee selectedEmployee;

        // Interface fields
        private Panel sidebar;
        private Panel page;
        private Label pageTitle;

        // Dashboard table
        private DataGridView dashboardGrid;

        // Employees table
        private DataGridView employeesGrid;

        // Add employee table
        private DataGridView addEmployeeGrid;

        // Employee registration fields
        private TextBox txtName;
        private DateTimePicker dtpBirthday;
        private ComboBox cmbDepartment;
        private Button saveEmployeeButton;

        // Department names
        private readonly string[] departmentNames =
        {
            "Computer Tech", "Managers", "Production", "Engineers"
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

        // Main system layout
        private void ShowMainSystem()
        {
            Controls.Clear();

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = navy
            };

            Label brand = new Label
            {
                Text = "EMPLOYEE\nMANAGEMENT\nSYSTEM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(18, 25),
                Size = new Size(190, 85)
            };

            sidebar.Controls.Add(brand);

            // Navigation buttons
            AddNavigationButton("Dashboard", 135, ShowDashboard);
            AddNavigationButton("Employees", 190, ShowEmployees);
            AddNavigationButton("Add Employee", 245, ShowAddEmployee);
            AddNavigationButton("Departments", 300, ShowDepartments);

            page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = pale,
                Padding = new Padding(22),
                AutoScroll = true
            };

            Controls.Add(page);
            Controls.Add(sidebar);

            ShowDashboard();
        }

        // Navigation button helper
        private void AddNavigationButton(string text, int y, Action action)
        {
            Button button = MakeButton(text, 15, y, 190, 42);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 0, 0);
            button.Click += (s, e) => action();

            sidebar.Controls.Add(button);
        }

        // Regular button helper
        private Button MakeButton(string text, int x, int y, int width, int height)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        // Page title helper
        private void PreparePage(string title)
        {
            page.Controls.Clear();

            pageTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = navy,
                Location = new Point(5, 5),
                Size = new Size(850, 45)
            };

            page.Controls.Add(pageTitle);
        }

        // Dashboard page
        private void ShowDashboard()
        {
            PreparePage("Dashboard");

            AddStatCard("TOTAL EMPLOYEES", employees.Count.ToString(), 5, 60);
            AddStatCard("DEPARTMENTS", "4", 225, 60);

            Label info = new Label
            {
                Text = "Welcome to the Employee Management System.",
                Location = new Point(8, 190),
                Size = new Size(700, 30),
                ForeColor = Color.DimGray
            };

            page.Controls.Add(info);

            dashboardGrid = new DataGridView
            {
                Location = new Point(8, 225),
                Size = new Size(940, 400),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            dashboardGrid.Columns.Add("name", "Employee Name");
            dashboardGrid.Columns.Add("department", "Department");

            page.Controls.Add(dashboardGrid);

            RefreshAllTables();
        }

        // Employee summary card helper
        private void AddStatCard(string title, string value, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(205, 105),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label heading = new Label
            {
                Text = title,
                Location = new Point(12, 12),
                Size = new Size(180, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray
            };

            Label number = new Label
            {
                Text = value,
                Location = new Point(12, 42),
                Size = new Size(180, 45),
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = navy,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(heading);
            card.Controls.Add(number);
            page.Controls.Add(card);
        }

        // Employees page
        private void ShowEmployees()
        {
            PreparePage("Employees");

            Label info = new Label
            {
                Text = "Select an employee to edit or delete.",
                Location = new Point(8, 60),
                Size = new Size(900, 28),
                ForeColor = Color.DimGray
            };

            page.Controls.Add(info);

            employeesGrid = new DataGridView
            {
                Location = new Point(8, 100),
                Size = new Size(940, 390),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            employeesGrid.Columns.Add("name", "Employee Name");
            employeesGrid.Columns.Add("birthday", "Birthday");
            employeesGrid.Columns.Add("department", "Department");

            employeesGrid.SelectionChanged += (s, e) =>
            {
                if (employeesGrid.SelectedRows.Count > 0)
                {
                    int index = employeesGrid.SelectedRows[0].Index;

                    if (index >= 0 && index < employees.Count)
                    {
                        selectedEmployee = employees[index];
                    }
                }
            };

            page.Controls.Add(employeesGrid);

            Button edit = MakeButton("EDIT", 8, 510, 135, 40);
            edit.Click += (s, e) => LoadSelectedEmployeeForEditing();
            page.Controls.Add(edit);

            Button delete = MakeButton("DELETE", 155, 510, 135, 40);
            delete.Click += (s, e) => DeleteSelectedEmployee();
            page.Controls.Add(delete);

            RefreshAllTables();
        }

        // Add employee registration form
        private void ShowAddEmployee()
        {
            PreparePage("Add Employee");

            Label nameLabel = new Label
            {
                Text = "Employee Name",
                Location = new Point(8, 65),
                Size = new Size(180, 25)
            };

            page.Controls.Add(nameLabel);

            txtName = new TextBox
            {
                Location = new Point(8, 92),
                Size = new Size(250, 32)
            };

            page.Controls.Add(txtName);

            Label birthdayLabel = new Label
            {
                Text = "Birthday",
                Location = new Point(285, 65),
                Size = new Size(180, 25)
            };

            page.Controls.Add(birthdayLabel);

            dtpBirthday = new DateTimePicker
            {
                Location = new Point(285, 92),
                Size = new Size(220, 32),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today
            };

            page.Controls.Add(dtpBirthday);

            Label departmentLabel = new Label
            {
                Text = "Department",
                Location = new Point(530, 65),
                Size = new Size(180, 25)
            };

            page.Controls.Add(departmentLabel);

            cmbDepartment = new ComboBox
            {
                Location = new Point(530, 92),
                Size = new Size(220, 32),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbDepartment.Items.AddRange(departmentNames);
            cmbDepartment.SelectedIndex = 0;

            page.Controls.Add(cmbDepartment);

            string buttonText = selectedEmployee == null ? "ADD" : "UPDATE";

            saveEmployeeButton = MakeButton(buttonText, 8, 145, 135, 40);

            saveEmployeeButton.Click += (s, e) =>
            {
                if (selectedEmployee == null)
                {
                    AddEmployeeRecord();
                }
                else
                {
                    EditEmployeeRecord();
                }
            };

            page.Controls.Add(saveEmployeeButton);

            Button clear = MakeButton("CLEAR", 155, 145, 135, 40);
            clear.Click += (s, e) => ClearEmployeeFields();

            page.Controls.Add(clear);

            // Employee records table
            addEmployeeGrid = new DataGridView
            {
                Location = new Point(8, 220),
                Size = new Size(940, 350),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            addEmployeeGrid.Columns.Add("name", "Employee Name");
            addEmployeeGrid.Columns.Add("birthday", "Birthday");
            addEmployeeGrid.Columns.Add("department", "Department");

            page.Controls.Add(addEmployeeGrid);

            // Load selected employee information
            if (selectedEmployee != null)
            {
                txtName.Text = selectedEmployee.Name;
                dtpBirthday.Value = selectedEmployee.Birthday;
                cmbDepartment.Text = selectedEmployee.Department;
            }

            RefreshAllTables();
        }

        // Clear employee registration fields
        private void ClearEmployeeFields()
        {
            if (txtName != null)
                txtName.Clear();

            if (dtpBirthday != null)
                dtpBirthday.Value = DateTime.Today;

            if (cmbDepartment != null)
                cmbDepartment.SelectedIndex = 0;

            selectedEmployee = null;

            if (saveEmployeeButton != null)
                saveEmployeeButton.Text = "ADD";
        }

        // Employee registration action
        private void AddEmployeeRecord()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the employee name.");
                txtName.Focus();
                return;
            }

            Employee employee = new Employee
            {
                Name = txtName.Text.Trim(),
                Birthday = dtpBirthday.Value.Date,
                Department = cmbDepartment.Text
            };

            employees.Add(employee);

            MessageBox.Show("Employee added successfully!");

            ClearEmployeeFields();
            RefreshAllTables();
        }

        // Edit employee information
        private void EditEmployeeRecord()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Select an employee first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the employee name.");
                txtName.Focus();
                return;
            }

            selectedEmployee.Name = txtName.Text.Trim();
            selectedEmployee.Birthday = dtpBirthday.Value.Date;
            selectedEmployee.Department = cmbDepartment.Text;

            MessageBox.Show("Employee information updated!");

            selectedEmployee = null;
            ClearEmployeeFields();
            RefreshAllTables();
        }

        // Delete selected employee
        private void DeleteSelectedEmployee()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete " + selectedEmployee.Name + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                employees.Remove(selectedEmployee);
                selectedEmployee = null;

                ClearEmployeeFields();
                RefreshAllTables();

                MessageBox.Show("Employee deleted.");
            }
        }

        // Load selected employee for editing
        private void LoadSelectedEmployeeForEditing()
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Select an employee first.");
                return;
            }

            ShowAddEmployee();
        }

        // Refresh all employee tables
        private void RefreshAllTables()
        {
            if (dashboardGrid != null && !dashboardGrid.IsDisposed)
            {
                dashboardGrid.Rows.Clear();

                foreach (Employee employee in employees)
                {
                    dashboardGrid.Rows.Add(
                        employee.Name,
                        employee.Department);
                }
            }

            if (employeesGrid != null && !employeesGrid.IsDisposed)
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

            if (addEmployeeGrid != null && !addEmployeeGrid.IsDisposed)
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

            // Refresh department tables
            RefreshDepartmentTables();
        }

        // Departments page
        private void ShowDepartments()
        {
            PreparePage("Departments");

            Label info = new Label
            {
                Text = "Employees grouped by department.",
                Location = new Point(8, 58),
                Size = new Size(900, 28),
                ForeColor = Color.DimGray
            };

            page.Controls.Add(info);

            int[,] positions =
            {
                { 8, 100 },
                { 485, 100 },
                { 8, 370 },
                { 485, 370 }
            };

            for (int i = 0; i < departmentNames.Length; i++)
            {
                Panel box = new Panel
                {
                    Location = new Point(positions[i, 0], positions[i, 1]),
                    Size = new Size(445, 245),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label heading = new Label
                {
                    Text = departmentNames[i],
                    Location = new Point(12, 8),
                    Size = new Size(400, 30),
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = navy
                };

                DataGridView grid = new DataGridView
                {
                    Location = new Point(10, 45),
                    Size = new Size(420, 185),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    RowHeadersVisible = false,
                    Tag = departmentNames[i]
                };

                grid.Columns.Add("name", "Employee Name");
                grid.Columns.Add("birthday", "Birthday");

                box.Controls.Add(heading);
                box.Controls.Add(grid);
                page.Controls.Add(box);
            }

            RefreshDepartmentTables();
        }

        // Refresh department tables
        private void RefreshDepartmentTables()
        {
            if (page == null || page.IsDisposed)
                return;

            foreach (Control control in page.Controls)
            {
                if (control is Panel box)
                {
                    foreach (Control child in box.Controls)
                    {
                        if (child is DataGridView grid &&
                            grid.Tag is string department)
                        {
                            grid.Rows.Clear();

                            foreach (Employee employee in employees
                                .Where(x => x.Department == department))
                            {
                                grid.Rows.Add(
                                    employee.Name,
                                    employee.Birthday.ToShortDateString());
                            }
                        }
                    }
                }
            }
        }

        // Employee data class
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
