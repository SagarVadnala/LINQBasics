using LINQBasics.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LINQBasics.Interface
{
    public interface IEmployeeService
    {
        Task<List<Employee>> WHereEmp(Employee employee);
        Task<Employee> GetEmployeesbyID(Employee employee);
        void GetEmployeeNamesOnly();
        void SalaryDesc();
        void TotalEmp();
        void GetDelhiEmployees();

        //intermediate
        void HigestSalary();

        void SecHihSalary();
        void CountByDepartment();
        void AvgByDepartment();

        void NameStartWithJ();
        void OrderAmountByEmp();
        // Advance  
        //void Top3HighestSalaries();
        //void OrderValue30K();
        //void empJoinOrder();
        //void EmpWithNoOrder();
        void HigestAvgSalaryByDpt();
        void EmpWithMaxSpend();
        void PaginationSkipTake();

    }
}
