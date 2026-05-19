using LINQBasics.Interface;
using LINQBasics.Models;
using System.Security.Cryptography;

namespace LINQBasics.Implementations
{
    public class EmployeeService : IEmployeeService
    {


        List<Employee> employees = new List<Employee>
                {
                    new Employee { Id=1, Name="John", Age=28, Department="IT", Salary=50000, City="Delhi"},
                    new Employee { Id=2, Name="Mike", Age=35, Department="HR", Salary=45000, City="Mumbai"},
                    new Employee { Id=3, Name="Alex", Age=30, Department="IT", Salary=60000, City="Pune"},
                    new Employee { Id=4, Name="David", Age=40, Department="Finance", Salary=75000, City="Delhi"},
                    new Employee { Id=5, Name="Chris", Age=25, Department="IT", Salary=40000, City="Mumbai"},
                    new Employee { Id=6, Name="Sam", Age=29, Department="HR", Salary=55000, City="Pune"},
                    new Employee { Id=7, Name="Robert", Age=45, Department="Finance", Salary=85000, City="Delhi"},
                    new Employee { Id=8, Name="James", Age=32, Department="IT", Salary=62000, City="Mumbai"},
                    new Employee { Id=9, Name="Emma", Age=27, Department="HR", Salary=48000, City="Pune"},
                    new Employee { Id=10, Name="Sophia", Age=31, Department="Finance", Salary=70000, City="Delhi"}
                };

        List<Order> orders = new List<Order>
                {
                    new Order {OrderId=101, EmployeeId=1, ProductName="Laptop", Amount=50000},
                    new Order {OrderId=102, EmployeeId=1, ProductName="Mouse", Amount=1000},
                    new Order {OrderId=103, EmployeeId=2, ProductName="Keyboard", Amount=2000},
                    new Order {OrderId=104, EmployeeId=3, ProductName="Monitor", Amount=15000},
                    new Order {OrderId=105, EmployeeId=3, ProductName="Laptop", Amount=55000},
                    new Order {OrderId=106, EmployeeId=4, ProductName="Phone", Amount=25000},
                    new Order {OrderId=107, EmployeeId=5, ProductName="Tablet", Amount=30000},
                    new Order {OrderId=108, EmployeeId=6, ProductName="Monitor", Amount=14000},
                    new Order {OrderId=109, EmployeeId=7, ProductName="Laptop", Amount=60000},
                    new Order {OrderId=110, EmployeeId=8, ProductName="Mouse", Amount=1000},
                    new Order {OrderId=111, EmployeeId=9, ProductName="Keyboard", Amount=2000},
                    new Order {OrderId=112, EmployeeId=9, ProductName="Phone", Amount=28000}
                };

        //basics

        #region Basic LINQ Operations

        public Task<List<Employee>> WHereEmp(Employee employee)
        {
            var emp = employees
                .Where(e => e.Salary > 50000)
                .ToList(); // select * from employee where salary > 50000
            foreach (var item in emp)
            {
                Console.WriteLine($"{item.Name} - {item.Salary}");
            }

            return Task.FromResult(emp);
        }



        public Task<Employee> GetEmployeesbyID(Employee employee)
        {
            var result = employees.FirstOrDefault(e => e.Id == 30);

            var result2 = employees.Where(e => e.Id == 30);
            // select * from tb where ID = 30
            return Task.FromResult(result);
        }

        public void GetEmployeeNamesOnly()
        {
            var result = employees
                .Select(e => e.Name);
            foreach (var name in result)
            {
                Console.WriteLine($" Name: {name} ");
            }
        }

        public void SalaryDesc()
        {
            var result = employees.OrderByDescending(e => e.Salary);
            foreach (var employee in result)
            {
                Console.WriteLine($"{employee.Name} - {employee.Salary}");
            }
        }

        public void TotalEmp()
        {
            var count = employees.Count();
            Console.WriteLine($"Total Employees: {count}");
        }

        public void GetDelhiEmployees()
        {
            var result = employees.Where(e => e.City == "Delhi");
            foreach (var employee in result)
            {
                Console.WriteLine($"{employee.Name} - {employee.City}");
            }
        }

        #endregion

        //intermediate

        #region Intermediate LINQ Operations


        public void HigestSalary()
        {
            var result = employees.OrderByDescending(e => e.Salary).FirstOrDefault();
            Console.WriteLine($"Highest Salary: {result.Name} - {result.Salary}");
        }

        public void Top3HighestSalaries()
        {
            var result = employees.OrderByDescending(e => e.Salary).Take(3);
            foreach (var employee in result)
            {
                Console.WriteLine($"{employee.Name} - {employee.Salary}");
            }
        }

        public void OrderValue30K()
        {
            var result = employees
                .Join(

                orders,
                s => s.Id,
                o => o.EmployeeId,
                (s, o) => new
                {
                    Name = s.Name,
                    Product = o.ProductName,
                    Amount = o.Amount
                }).Where(x => x.Amount > 30000);
        }

        public void empJoinOrder()
        {
            var result = employees
                .Join(

                orders,
                s => s.Id,
                o => o.EmployeeId,
                (s, o) => new
                {
                    employee = s,
                    Order = o
                });
        }


        public void EmpWithNoOrder()
        {
            var result = employees
                .GroupJoin(orders,
                e => e.Id,
                o => o.EmployeeId,
                (e, o) => new
                {
                    employee = e,
                    orders = o
                }
                ).SelectMany(
        x => x.orders.DefaultIfEmpty(),
        (x, ord) => new
        {
            employeename = x.employee.Name,
            product = ord?.ProductName
        })
    .Where(x => x.product == null);

            foreach (var item in result)
            {
                Console.WriteLine(item.employeename);
            }
                    ; ;
            //var result = employees
            //    .Where(emp => !orders
            //        .Any(ord => ord.EmployeeId == emp.Id));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Name);
            //}
            
        }

        public  void SecHihSalary()
        {
            //var result = employees
            //        .Select(e => e.Salary)
            //        .Distinct()
            //        .OrderByDescending(s => s)
            //        .Skip(1)
            //        .FirstOrDefault();
            //Console.WriteLine($"Second Highest Salary: {result}");

            var maxSalary = employees.Max(e => e.Salary);

            var secondHighest = employees
                                .Where(e => e.Salary < maxSalary)
                                .Max(e => e.Salary);

            Console.WriteLine(secondHighest);

        }

        public void CountByDepartment()
        {
            var result = employees.GroupBy(x => x.Department)
                .Select(g => new
                {
                    department = g.Key,
                    totalEmp = g.Count()
                });

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.department} : {item.totalEmp}");
            }
        }

        public void AvgByDepartment()
        {
            var result = employees.GroupBy(x => x.Department)
                .Select(g => new
                {
                    department = g.Key,
                    avgSalary = Math.Round( g.Average( e => e.Salary))
                });

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.department} : {item.avgSalary}");
            }
        }
        public void NameStartWithJ()
        {
            var result = employees.Where(x => x.Name.StartsWith("J"));
        }


        //Get total order amount by employee

        public void OrderAmountByEmp()
        {
            var result = employees
                .Join(
                orders,
                e => e.Id,
                o => o.EmployeeId,
                (e, o) => new
                {
                    empName = e.Name,
                    Amount = o.Amount
                })
                .GroupBy(x => x.empName)
                .Select(x => new
                {
                    employee = x.Key,
                    Amount = x.Sum(x=> x.Amount)
                });
            foreach (var item in result )
            {
                Console.WriteLine($" name: {item.employee} ----> TotalAmount : {item.Amount}");
            }
        }

        //Find department with highest average salary

        public void HigestAvgSalaryByDpt()
        {
            var result = employees.GroupBy(x => x.Department)
                .Select(x => new
                {
                    Department = x.Key,
                    Average =Math.Round( x.Average(x => x.Salary))
                }). Max(x => x.Average);
            Console.WriteLine(result);
        }


        // Find employee who spent maximum amount


        public void EmpWithMaxSpend()
        {
            var result = employees.Join(
                orders,
                e => e.Id,
                o => o.EmployeeId,
                (e, o) => new
                {
                    empId = e.Id,
                    empName = e.Name,
                    amount = o.Amount
                }).GroupBy(x => new
                {
                    x.empId,
                    x.empName
                }).Select(x => new
                {
                    name = x.Key.empName,
                    id = x.Key.empId,
                    TotalAmount = x.Sum(x => x.amount)
                })
                //.Max(x => x.TotalAmount); // max will give onlu OP as 70000 not whole rec
                .OrderByDescending(x => x.TotalAmount)
                .FirstOrDefault();
        }

        public void PaginationSkipTake()
        {
            int pageNumber = 2;
            int pageSize = 3;

            var result = employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            foreach (var item in result)
            {
                Console.WriteLine(item.Name);
            }
        }

        #endregion

        /*
         * Beginner
         * 
            Get all employees whose salary > 50000
            Get employee names only
            Sort employee

            Intermediate

            Find highest salary
            Find second highest salary
            Find employee count by department
            Find average salary by department
            Find employees whose names start with "J"

            Advanced

            Find duplicate cities
            Get top 3 highest salaries
            Find employees who placed orders > 30000
            Join Employees with Orders
            Find employees without orders
            Get total order amount by employee
            Find department with highest average salary
            Find latest order per employee
            Find employee who spent maximum amount
            Implement pagination using Skip() and Take()
         */
    }
}
