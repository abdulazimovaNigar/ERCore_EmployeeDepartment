using CompanyApp.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace CompanyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; //кириллица

           
            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated(); 
            }
            
            startMenu:
                Console.Clear();
                Console.WriteLine("Меню\n");
                Console.WriteLine("1. Создать отдел");
                Console.WriteLine("2. Удалить отдел");
                Console.WriteLine("3. Показать все отделы");
                Console.WriteLine("4. Создать сотрудника");
                Console.WriteLine("5. Удалить сотрудника");
                Console.WriteLine("6. Показать всех сотрудников");
                Console.WriteLine("7. Выход\n");
                Console.Write("Ваш выбор (1-7): ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": CreateDepartment(); goto startMenu;
                    case "2": DeleteDepartment(); goto startMenu;
                    case "3": ShowDepartments(); goto startMenu;
                    case "4": CreateEmployee(); goto startMenu;
                    case "5": DeleteEmployee(); goto startMenu;
                    case "6": ShowEmployees(); goto startMenu;
                    case "7": Console.WriteLine("Пока-пока!"); return;
                    default:
                        Console.WriteLine("Неправильный ввод, попробуйте снова.");

                        goto startMenu;
                }
            
        }

        static void CreateDepartment()
        {
            Console.Clear();
            Console.WriteLine("- Создание отдела -\n");
            Console.Write("Название отдела: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название не может быть пустым!");
                Wait();
                return;
            }

            Console.Write("Вместимость (макс. кол-во сотрудников): ");
            if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity <= 0)
            {
                Console.WriteLine("Введите положительное число!");
                Wait();
                return;
            }

            using (var context = new AppDbContext())
            {
                if (context.Departments.Any(d => d.Name == name))
                {
                    Console.WriteLine("Отдел с таким названием уже существует!");
                }
                else
                {
                    context.Departments.Add(new Department { Name = name, Capacity = capacity });
                    context.SaveChanges();
                    Console.WriteLine("Отдел успешно создан!");
                }
            }

            Wait();
        }

        static void DeleteDepartment()
        {
            Console.Clear();
            ShowDepartments();

            Console.Write("\nВведите ID отдела для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID!");
                Wait();
                return;
            }

            using (var context = new AppDbContext())
            {
                var dept = context.Departments.FirstOrDefault(d => d.Id == id);
                if (dept == null)
                {
                    Console.WriteLine("Отдел не найден!");
                }
                else
                {
                    
                    if (context.Employees.Any(e => e.DepartmentId == id))
                    {
                        Console.WriteLine("Нельзя удалить отдел, в котором есть сотрудники!");
                    }
                    else
                    {
                        context.Departments.Remove(dept);
                        context.SaveChanges();
                        Console.WriteLine("Отдел успешно удалён!");
                    }
                }
            }

            Wait();
        }

        static void ShowDepartments()
        {
            Console.Clear();
            Console.WriteLine("- Список отделов -\n");

            using (var context = new AppDbContext())
            {
                var departments = context.Departments
                    .Select(d => new
                    {
                        d.Id,
                        d.Name,
                        d.Capacity,
                        EmployeeCount = d.Employees.Count
                    })
                    .ToList();

                if (!departments.Any())
                {
                    Console.WriteLine("Отделов пока нет.");
                }
                else
                {
                    Console.WriteLine("{0,-5} {1,-20} {2,-12} {3,-15}", "ID", "Название", "Вместимость", "Текущих сотрудников");
                    Console.WriteLine(new string('-', 60));

                    foreach (var d in departments)
                    {
                        Console.WriteLine("{0,-5} {1,-20} {2,-12} {3,-15}", d.Id, d.Name, d.Capacity, d.EmployeeCount);
                    }
                }
            }

            Wait();
        }

        
        static void CreateEmployee()
        {
            Console.Clear();
            Console.WriteLine("-Создание сотрудника-\n");

            ShowDepartments();

            Console.Write("\nВведите ID отдела: ");
            if (!int.TryParse(Console.ReadLine(), out int deptId))
            {
                Console.WriteLine("Неверный ID!");
                Wait();
                return;
            }

            using (var context = new AppDbContext())
            {
                var dept = context.Departments
                    .Include(d => d.Employees)
                    .FirstOrDefault(d => d.Id == deptId);

                if (dept == null)
                {
                    Console.WriteLine("Отдел не найден!");
                    Wait();
                    return;
                }

                if (dept.Employees.Count >= dept.Capacity)
                {
                    Console.WriteLine($"Отдел \"{dept.Name}\" уже заполнен! Вместимость: {dept.Capacity}");
                    Wait();
                    return;
                }

                Console.Write("Имя сотрудника: ");
                string? name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Имя не может быть пустым!");
                    Wait();
                    return;
                }

                Console.Write("Зарплата: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal salary) || salary < 0)
                {
                    Console.WriteLine("Неверная зарплата!");
                    Wait();
                    return;
                }

                context.Employees.Add(new Employee
                {
                    Name = name,
                    Salary = salary,
                    DepartmentId = deptId
                });

                context.SaveChanges();
                Console.WriteLine("Сотрудник успешно добавлен!");
            }

            Wait();
        }

        static void DeleteEmployee()
        {
            Console.Clear();
            ShowEmployees();

            Console.Write("\nВведите ID сотрудника для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID!");
                Wait();
                return;
            }

            using (var context = new AppDbContext())
            {
                var emp = context.Employees.FirstOrDefault(e => e.Id == id);
                if (emp == null)
                {
                    Console.WriteLine("Сотрудник не найден!");
                }
                else
                {
                    context.Employees.Remove(emp);
                    context.SaveChanges();
                    Console.WriteLine("Сотрудник успешно удалён!");
                }
            }

            Wait();
        }
        
        static void ShowEmployees()
        {
            Console.Clear();
            Console.WriteLine("-Список сотрудников-\n");

            using (var context = new AppDbContext())
            {
                var employees = context.Employees
                    .Include(e => e.Department)
                    .Select(e => new
                    {
                        e.Id,
                        e.Name,
                        e.Salary,
                        DepartmentName = e.Department.Name
                    })
                    .ToList();

                if (!employees.Any())
                {
                    Console.WriteLine("Сотрудников пока нет.");
                }
                else
                {
                    Console.WriteLine("{0,-5} {1,-20} {2,-15} {3,-20}", "ID", "Имя", "Зарплата", "Отдел");
                    Console.WriteLine(new string('-', 65));

                    foreach (var e in employees)
                    {
                        Console.WriteLine("{0,-5} {1,-20} {2,-15:C} {3,-20}", e.Id, e.Name, e.Salary, e.DepartmentName);
                    }
                }
            }

            Wait();
        }

       
        static void Wait()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}