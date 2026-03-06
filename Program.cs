using System;

namespace Task_6
{
    public enum SecurityLevel
    {
        Guest,
        Developer,
        Secretary,
        DBA
    }

    public enum Gender
    {
        M,  // Male
        F   // Female
    }

    public class HireDate
    {
        private int day;
        private int month;
        private int year;

        public int Day
        {
            get { return day; }
            set
            {
                if (value >= 1 && value <= 31)
                    day = value;
                else
                {
                    Console.WriteLine("Invalid day");
                    day = 1;
                }
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value >= 1 && value <= 12)
                    month = value;
                else
                {
                    Console.WriteLine("Invalid month");
                    month = 1;
                }
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value >= 1900 && value <= DateTime.Now.Year)
                    year = value;
                else
                {
                    Console.WriteLine("Invalid yea");
                    year = DateTime.Now.Year;
                }
            }
        }

        public HireDate()
        {
            Day = 1;
            Month = 1;
            Year = DateTime.Now.Year;
        }

        public HireDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Day}/{Month}/{Year}";
        }
    }

    public class Employee
    {
        private int id;
        private string name;
        private SecurityLevel securityLevel;
        private decimal salary;
        private HireDate hireDate;
        private Gender gender;

        public int ID
        {
            get { return id; }
            set
            {
                if (value > 0)
                    id = value;
                else
                {
                    Console.WriteLine("Invalid ID");
                    id = 1;
                }
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                {
                    Console.WriteLine("Invalid name");
                    name = "Unknown";
                }
            }
        }

        public SecurityLevel SecurityLevel
        {
            get { return securityLevel; }
            set { securityLevel = value; }
        }

        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value >= 0)
                    salary = value;
                else
                {
                    Console.WriteLine("Invalid salary");
                    salary = 0;
                }
            }
        }

        public HireDate HireDate
        {
            get { return hireDate; }
            set
            {
                if (value != null)
                    hireDate = value;
                else
                {
                    Console.WriteLine("Invalid hire date");
                    hireDate = new HireDate();
                }
            }
        }

        public Gender Gender
        {
            get { return gender; }
            set { gender = value; }
        }

        public Employee()
        {
            ID = 1;
            Name = "Unknown";
            SecurityLevel = SecurityLevel.Guest;
            Salary = 0;
            HireDate = new HireDate();
            Gender = Gender.M;
        }

        public Employee(int id, string name, SecurityLevel securityLevel, decimal salary, HireDate hireDate, Gender gender)
        {
            ID = id;
            Name = name;
            SecurityLevel = securityLevel;
            Salary = salary;
            HireDate = hireDate;
            Gender = gender;
        }

        public override string ToString()
        {
            return String.Format(
                "Employee ID: {0}\n" +
                "Name: {1}\n" +
                "Gender: {2}\n" +
                "Security Level: {3}\n" +
                "Salary: {4:C}\n" +
                "Hire Date: {5}",
                ID, Name, Gender, SecurityLevel, Salary, HireDate);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            EmpArr[0] = new Employee(
                101,
                "Ahmed Hassan",
                SecurityLevel.DBA,
                8000.00m,
                new HireDate(15, 3, 2020),
                Gender.M);
            EmpArr[1] = new Employee(102,"Sara Mohamed",SecurityLevel.Guest,3000.00m,new HireDate(1, 6, 2023),Gender.F);

            EmpArr[2] = new Employee(103,"Omar Ali",SecurityLevel.DBA,7500.00m,new HireDate(10, 1, 2019),Gender.M);

            for (int i = 0; i < EmpArr.Length; i++)
            {
                Console.WriteLine($"Employee #{i + 1}:");
                Console.WriteLine(EmpArr[i]);
                Console.WriteLine(new string('-', 50));
                Console.WriteLine();
            }

            // Example: Demonstrate validation (no runtime errors)
            Console.WriteLine("\n===== Validation Demo =====\n");
            Employee testEmp = new Employee();
            testEmp.ID = -5;        // Will trigger validation
            testEmp.Name = "";      // Will trigger validation
            testEmp.Salary = -1000; // Will trigger validation
            
            Console.WriteLine("\nTest Employee after validation:");
            Console.WriteLine(testEmp);
        }
    }
}
