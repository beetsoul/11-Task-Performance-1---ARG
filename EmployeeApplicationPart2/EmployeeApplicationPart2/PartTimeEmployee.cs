using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeInterface;

namespace EmployeeNamespace
{
    public class PartTimeEmployee : IEmployee
    {
        private string Fname, Lname, department, job_title;
        private double basic_salary;

        public string FirstName
        {
            get
            {
                return Fname;
            }
            set
            {
                Fname = value;
            }
        }

        public string LastName
        {
            get
            {
                return Lname;
            }
            set
            {
                Lname = value;
            }
        }

        public string Department
        {
            get
            {
                return department;
            }
            set
            {
                department = value;
            }
        }

        public string JobTitle
        {
            get
            {
                return job_title;
            }
            set
            {
                job_title = value;
            }
        }
        public double Salary
        {
            get
            {
                return basic_salary;
            }
            set
            {
                basic_salary = value;
            }
        }
        public double getSalary
        {
            get
            {
                return basic_salary;
            }
        }

        public void computeSalary(double ratePerHour, int hoursWorked)
        {
            basic_salary = ratePerHour * hoursWorked;
        }
    }
}