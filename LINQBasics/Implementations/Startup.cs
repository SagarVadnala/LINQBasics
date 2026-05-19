using LINQBasics.Interface;
using LINQBasics.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LINQBasics.Implementations
{
    public class Startup : IStartup
    {
        private readonly IEmployeeService _employee;
        public Startup(IEmployeeService employee)
        {
            _employee = employee;
        }
        public void Start()
        {
            //Basic
            //_employee.WHereEmp(new Employee());
            // _employee.GetEmployeesbyID(new Employee());
            // _employee.GetEmployeeNamesOnly();
            // _employee.SalaryDesc();
            // _employee.TotalEmp();
            // _employee.GetDelhiEmployees();


            // Intermediate
            _employee.HigestSalary();
            _employee.SecHihSalary();
            _employee.CountByDepartment();
            _employee.AvgByDepartment();
            _employee.NameStartWithJ();

            //Advance
            //_employee.Top3HighestSalaries();
            //_employee.OrderValue30K();
            //_employee.empJoinOrder();
            //_employee.EmpWithNoOrder();
            _employee.OrderAmountByEmp();
            _employee.HigestAvgSalaryByDpt();
            _employee.EmpWithMaxSpend();
            _employee.PaginationSkipTake();

        }
    }
}
