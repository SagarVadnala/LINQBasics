using System;
using System.Collections.Generic;
using System.Text;

namespace LINQBasics.Models;


public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
    public string City { get; set; }

    //public List<Order> OrdersList { get; set; } = [];
}

public class Order
{
    public int OrderId { get; set; }
    public int EmployeeId { get; set; }
    public string ProductName { get; set; }
    public decimal Amount { get; set; }
}




