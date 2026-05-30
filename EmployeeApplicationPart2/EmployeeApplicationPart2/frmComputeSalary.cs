using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplicationPart2
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PartTimeEmployee employee = new PartTimeEmployee();

            employee.FirstName = firstnametxtBox.Text;
            employee.LastName = lastnametxtBox.Text;
            employee.Department = departmenttxtBox.Text;
            employee.JobTitle = jobtitletxtBox.Text;

            double ratePerHour = Convert.ToDouble(ratetxtBox.Text);
            int HoursWorked = Convert.ToInt32(totalhourstxtBox.Text);

            employee.computeSalary(ratePerHour, HoursWorked);
            double salary1 = employee.getSalary;

            firstname.Text = "First name: " + employee.FirstName;
            lastname.Text = "Last name: " + employee.LastName;
            department.Text = "Department: " + employee.Department;
            jobtitle.Text = "Job title: " + employee.JobTitle;
            salary.Text = "Basic Salary: " + salary1.ToString("C");
        }
    

        }
   
}
