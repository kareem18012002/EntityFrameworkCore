using EfTest.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Runtime.Intrinsics.Arm;

namespace EfTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new AppDbContext();


            //var department = new Department
            //{
            //    Name = "Computer Science"
            //};

            //var student1 = new Student
            //{
            //    Name = "Ali",
            //    Age = 20,
            //    Email = "ali@test.com",
            //    department = department
            //};

            //student1.books.Add(new StudentBook
            //{
            //    book = new Book
            //    {
            //        Name = "Book 1",
            //        Author = "Author 1",
            //        Created = DateTime.Now
            //    }
            //});

            //db.Students.Add(student1);
            //db.SaveChanges();
            //var departments = new Department()
            //{
            //    Name = "IT",
            //    students = new List<Student>()
            //    {
            //        new Student()
            //        {
            //            Name = "ESLAM",
            //            Age = 22,
            //            Email = "ali<gfdsgds",



            //        },
            //         new Student()
            //        {
            //            Name = "ALI",
            //            Age = 22,
            //            Email = "ali<gfdsDSDSgds",



            //        },
            //         new Student()
            //        {
            //            Name = "AHMED",
            //            Age = 22,
            //            Email = "ali<gfdsgFFds",



            //        }

            //    }



            //};
            //var departments = new List< Department>()
            //{
            //   new Department()
            //   {
            //        Name = "IT",
            //    students = new List<Student>()
            //    {
            //        new Student()
            //        {
            //            Name = "ESLAM",
            //            Age = 22,
            //            Email = "ali<gfdsgds",



            //        },
            //         new Student()
            //        {
            //            Name = "ALI",
            //            Age = 22,
            //            Email = "ali<gfdsDSDSgds",



            //        },
            //         new Student()
            //        {
            //            Name = "AHMED",
            //            Age = 22,
            //            Email = "ali<gfdsgFFds",



            //        }

            //    }
            //   },
            //     new Department()
            //   {
            //        Name = "HR",
            //    students = new List<Student>()
            //    {
            //        new Student()
            //        {
            //            Name = "KHOLOD",
            //            Age = 22,
            //            Email = "ali<gfdsgds",



            //        },
            //         new Student()
            //        {
            //            Name = "MOHAMED",
            //            Age = 22,
            //            Email = "ali<gfdsDSDSgds",



            //        },
            //         new Student()
            //        {
            //            Name = "SHREEN",
            //            Age = 22,
            //            Email = "ali<gfdsgFFds",



            //        }

            //    }
            //   }



            //};

            //db.Departments.AddRange(departments);

            // var dep = db.Departments.Find(9);
            //dep.Name = "Updated Name";

            /*
                        var departments = new List<Department>() {
                new Department()
                {
                    DepartmentId = 8, Name = "final dep 1",
                    students = new List<Student>() {
                       new Student() {Id = 12,  Name = "final S1", Email = "final1@s.com", Age = 10 , Grade = 10, Birthdate = DateTime.Now },
                       new Student() {Id = 14, Name = "final new S3", Email = "final3@s.com", Age = 12 , Grade = 12, Birthdate = DateTime.Now },
                       new Student() {Id = 15,Name = "final S4", Email = "final4@s.com", Age = 12 , Grade = 12, Birthdate = DateTime.Now },
                    }
                }
            };


                        //db.Departments.AddRange(departments);
                        db.Departments.UpdateRange(departments);

                        var stu = db.Students.FirstOrDefault(s => s.Id == 13);
                        if (stu != null)
                            db.Students.Remove(stu);

                        db.SaveChanges();
            var stu = db.Students.Include(d => d.department)
                                 
                                 .SingleOrDefault(s => s.Id == 20);

            Console.WriteLine(stu.Name);
            


            var stu = db.Students.SingleOrDefault(s => s.Id == 10);

            Console.WriteLine(stu.department.Name);

            foreach (var book in stu.books)
            {
                Console.WriteLine(book.book.Name);
            }
            */
            using var transaction = db.Database.BeginTransaction();

            try
            {
                db.Departments.Add(new Department { Name = "tarna 11" });
                db.SaveChanges();

                db.Departments.Add(new Department { Name = "tarna 44"});
                db.SaveChanges();

                transaction.CreateSavepoint("data_ok");

                db.Departments.Add(new Department { Name = "tarna 33" });
                db.SaveChanges();

                db.Departments.Add(new Department { Name = "tarna 22" });
                db.SaveChanges();


                transaction.Commit();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //transaction.Rollback();
                try
                {
                    transaction.RollbackToSavepoint("data_ok");
                    transaction.Commit();
                }
                catch (Exception l2ex)
                {
                    Console.WriteLine(l2ex.Message);
                    transaction.Rollback();
                }
            }
        }
    }
}
            