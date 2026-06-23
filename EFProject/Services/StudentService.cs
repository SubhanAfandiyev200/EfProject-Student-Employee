using EFProject.Data;
using EFProject.Models;
using EFProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace EFProject.Services
{
    internal class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student is null) throw new NullReferenceException("Not found");
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student is null) throw new NullReferenceException("Not found");
            return student;
        }
        public async Task<Student> SearchByName(string text)
        {
            var student = await _context.Students.FirstOrDefaultAsync(m=>m.FullName.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (student is null) throw new NullReferenceException("Not found");
            return student;
        }
        public async Task UpdateAsync(Student student,int id)
        {
            var result = await _context.Students.FindAsync(id);
            if (result is null) throw new NullReferenceException("Not found");
            result.FullName = student.FullName;
            result.Age = student.Age;
            _context.Students.Update(result);
            await _context.SaveChangesAsync();
        }
    }
}
