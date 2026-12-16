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

        public Form1()
        {
            Text = "Employee Management System";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1250, 780);
            BackColor = pale;
            Font = new Font("Segoe UI", 10F);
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
