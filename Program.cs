using EFcoretax;
using EFcoretax.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text;

internal class Program
{
    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        AppDbContext context = new();
        bool isContinue = true;

        while (isContinue)
        {
            Console.Write(
                """
                1. Create Department
                2. Delete Department
                3. Show Departments
                4. Create Employee
                5. Delete Employee
                6. Show Employees
                0. Exit Program
                Select the operation you want to perform:
                """
            );

            int command = int.Parse(Console.ReadLine());

            switch (command)
            {
                case 1:
                    {
                        Console.Write("\nEnter Department name:");
                        string name = Console.ReadLine();

                        Console.Write("\nEnter Department capacity:");
                        int capacity = int.Parse(Console.ReadLine());

                        Department department = new Department()
                        {
                            Capacity = capacity,
                            Name = name
                        };

                        context.Departments.Add(department);
                        context.SaveChanges();
                        Console.WriteLine("\nDepartment successfully created.");
                        break;
                    }

                case 2:
                    {
                        Console.Write("\nEnter the Department ID you want to delete:");
                        int id = int.Parse(Console.ReadLine());

                        Department department = context.Departments.FirstOrDefault(d => d.Id == id);
                        if (department == null)
                        {
                            Console.WriteLine("\nDepartment not found.");
                        }
                        else
                        {
                            context.Departments.Remove(department);
                            context.SaveChanges();
                            Console.WriteLine("\nDepartment successfully deleted.");
                        }
                        break;
                    }

                case 3:
                    {
                        List<Department> departments = context.Departments.ToList();
                        foreach (Department department in departments)
                        {
                            Console.WriteLine(
                                $"\nDepartment Id: {department.Id}  Department Name: {department.Name}  Department Capacity: {department.Capacity}"
                            );
                        }
                        break;
                    }

                case 4:
                    {
                        Console.Write("\nEnter Employee name:");
                        string name = Console.ReadLine();

                        Console.Write("\nEnter Employee salary:");
                        double salary = double.Parse(Console.ReadLine());

                        Console.Write("\nEnter Employee Department ID:");
                        int departmentId = int.Parse(Console.ReadLine());

                        Department department = context.Departments
                            .Include(d => d.Employees)
                            .FirstOrDefault(d => d.Id == departmentId);

                        if (department == null)
                        {
                            Console.WriteLine("\nDepartment not found.");
                            break;
                        }
                        else
                        {
                            if (department.Capacity < department.Employees.Count + 1)
                            {
                                Console.WriteLine("\nDepartment capacity is full. Employee was not added.");
                                break;
                            }
                            else
                            {
                                Employee employee = new Employee()
                                {
                                    Salary = salary,
                                    Name = name,
                                    DepartmentId = departmentId
                                };

                                context.Employees.Add(employee);
                                context.SaveChanges();
                                Console.WriteLine("\nEmployee successfully created.");
                            }
                        }
                        break;
                    }

                case 5:
                    {
                        Console.Write("\nEnter the Employee ID you want to delete:");
                        int id = int.Parse(Console.ReadLine());

                        Employee employee = context.Employees.FirstOrDefault(e => e.Id == id);
                        if (employee == null)
                        {
                            Console.WriteLine("\nEmployee not found.");
                        }
                        else
                        {
                            context.Employees.Remove(employee);
                            context.SaveChanges();
                            Console.WriteLine("\nEmployee successfully deleted.");
                        }
                        break;
                    }

                case 6:
                    {
                        List<Employee> employees = context.Employees
                            .Include(e => e.Department)
                            .ToList();

                        foreach (Employee employee in employees)
                        {
                            Console.WriteLine(
                                $"\nEmployee Id: {employee.Id}  Employee Name: {employee.Name}  Employee Salary: {employee.Salary}  Department Id: {employee.DepartmentId}  Department Name: {employee.Department.Name}"
                            );
                        }
                        break;
                    }

                case 0:
                    {
                        Console.WriteLine("\nProgram is stopping...");
                        isContinue = false;
                        break;
                    }

                default:
                    {
                        Console.WriteLine("\nPlease select a valid operation.");
                        break;
                    }
            }
        }

        Console.WriteLine("\nProgram stopped.");
    }
}
