using EFProject.Models;
using EFProject.Services;
using EFProject.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFProject.Controllers
{
    internal class StudentController
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        public async Task Create()
        {
            Console.WriteLine("Enter student's fullname:");
            string fullname = Console.ReadLine();
        age: Console.WriteLine("Enter student's age:");
            string ageStr = Console.ReadLine();
            bool ageIsCorrectFormat = int.TryParse(ageStr, out int age);
            if(!ageIsCorrectFormat)
            {
                Console.WriteLine("Wrong input please try again!");
                goto age;
            }
            Student student = new()
            {
                FullName = fullname,
                Age = age
            };
            await _studentService.CreateAsync(student);
            Console.WriteLine("Student is successfully created!");

        }
        public async Task Delete()
        {
        id: Console.WriteLine("Enter the id which you want to delete");
            string idStr = Console.ReadLine();
            bool idIsCorrectFormat = int.TryParse(idStr, out int id);
            if(!idIsCorrectFormat)
            {
                Console.WriteLine("Input is wrong please try again");
                goto id;
            }
            await _studentService.DeleteAsync(id);
            Console.WriteLine("Student is successfully deleted");
        }
        public async Task GetAll()
        {
            var result = await _studentService.GetAllAsync();
            foreach(var item in result)
            {
                Console.WriteLine($"{item.FullName} - {item.Age}");
            }

        }
        public async Task GetById()
        {
        id: Console.WriteLine("Enter the id which you want to get");
            string idStr = Console.ReadLine();
            bool idIsCorrectFormat = int.TryParse(idStr, out int id);
            if(!idIsCorrectFormat)
            {
                Console.WriteLine("Wrong input please try again");
                goto id;
            }
            var result = await _studentService.GetByIdAsync(id);
            Console.WriteLine($"{result.FullName} - {result.Age}");
        }
        public async Task SearchByStudentFullName()
        {
            Console.WriteLine("Enter the name which you want to search for");
            string fullname = Console.ReadLine();
            var result = await _studentService.SearchByName(fullname);
            Console.WriteLine($"{result.FullName} - {result.Age}");
        }
        public async Task Update()
        {
        id: Console.WriteLine("Enter id which you want to update");
            string idStr = Console.ReadLine();
            bool idIsCorrectFormat = int.TryParse(idStr, out int id);
            if(!idIsCorrectFormat)
            {
                Console.WriteLine("Wrong input please try again");
                goto id;
            }
            var student = await _studentService.GetByIdAsync(id);
            Console.WriteLine("Enter the new name");
            string fullname = Console.ReadLine();
        age: Console.WriteLine("enter the new age");
            string ageStr = Console.ReadLine();
            bool ageIsCorrectFormat = int.TryParse(ageStr, out int age);
            if(!ageIsCorrectFormat)
            {
                Console.WriteLine("Wrong input please try again");
                goto age;
            }
            student.FullName = fullname;
            student.Age = age;

            await _studentService.UpdateAsync(student,id);
            Console.WriteLine("Student is successfully updated");
        }
    }
}
