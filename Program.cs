using StudentCodeFirst;
using StudentCodeFirst.Models;

using (var ctx = new SchoolContext())
{
    // Code-First: create the SchoolDB database from the classes if it doesn't exist
    ctx.Database.EnsureCreated();

    var stud = new Student() { StudentName = "Bill" };

    ctx.Students.Add(stud);
    ctx.SaveChanges();

    Console.WriteLine($"Added student '{stud.StudentName}' with ID {stud.StudentID}.");
    Console.WriteLine($"Students in database: {ctx.Students.Count()}");
}
