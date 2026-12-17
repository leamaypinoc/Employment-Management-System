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

        // Interface fields
        private Panel sidebar;
        private Panel page;
        private Label pageTitle;

        // Dashboard table
        private DataGridView dashboardGrid;

        // Employees table
        private DataGridView employeesGrid;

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

            // Dashboard and Employees navigation
            AddNavigationButton("Dashboard", 135, ShowDashboard);
            AddNavigationButton("Employees", 190, ShowEmployees);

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
                Text = "View employee information.",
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

            page.Controls.Add(employeesGrid);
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
