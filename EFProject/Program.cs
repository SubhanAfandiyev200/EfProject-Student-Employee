using EFProject.Controllers;
using EFProject.Data;
using EFProject.Models;
using EFProject.Services;

var context = new AppDbContext();
var studentService = new StudentService(context);
var studentController = new StudentController(studentService);
while(true)
{
op: Console.WriteLine("Enter the op for students:\n1-Create student\n2-Delete student\n3-Get all students\n4 - Get by student id\n5 - Search by fullname\n6 - Update student");
    Console.WriteLine("Enter the op for employees:\n7-Create employee\n8-Delete employee\n9-Get all employee\n10 - Get by employee id\n11 - Search by employee\n12 - Update employee");
    string opStr = Console.ReadLine();
    bool opIsCorrectFormat = int.TryParse(opStr, out int op);
    if(!opIsCorrectFormat)
    {
        Console.WriteLine("Wrong input ,please try again");
        goto op;
    }
    switch (op)
    {
        case 1:
            await studentController.Create();
            break;
        case 2:
            await studentController.Delete();
            break;
        case 3:
            await studentController.GetAll();
            break;
        case 4:
            await studentController.GetById();
            break;
        case 5:
            await studentController.SearchByStudentFullName();
            break;
        case 6:
            await studentController.Update();
            break;
    }
}