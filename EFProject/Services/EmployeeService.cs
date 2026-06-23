using EFProject.Data;
using EFProject.Models;
using EFProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFProject.Services
{
    internal class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee is null) throw new NullReferenceException("Not found");
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee is null) throw new NullReferenceException("Not found");
            return employee;
        }

        public async Task<Employee> SearchByName(string text)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(m => m.FullName.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (employee is null) throw new NullReferenceException("Not found");
            return employee;
        }

        public async Task UpdateAsync(Employee employee, int id)
        {
            var result = await _context.Employees.FindAsync(id);
            if (result is null) throw new NullReferenceException("Not found");
            result.FullName = employee.FullName;
            result.Email = employee.Email;
            _context.Employees.Update(result);
            await _context.SaveChangesAsync();
        }
    }
}
