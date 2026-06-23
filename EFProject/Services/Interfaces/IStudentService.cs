using EFProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFProject.Services.Interfaces
{
    internal interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(int id);
        Task CreateAsync(Student student);
        Task DeleteAsync(int id);
        Task<Student> SearchByName(string text);
        Task UpdateAsync(Student student,int id);
    }
}
