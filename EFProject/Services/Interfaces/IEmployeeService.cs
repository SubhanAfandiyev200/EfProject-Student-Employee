using EFProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFProject.Services.Interfaces
{
    internal interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task CreateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task<Employee> SearchByName(string text);
        Task UpdateAsync(Employee employee, int id);
    }
}
