using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EfTest.Models
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {
            optionsBuilder.UseLazyLoadingProxies().UseSqlServer(Connections.SqlServerConnectionString);
        }
        public DbSet<Student> Students{ get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Book> books { get; set; }
        public DbSet<StudentBook> studentBooks { get; set; }
        public DbSet<attendance> Attendances { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Uniform> uniforms { get; set; }
        public DbSet<Gender> genders { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
       //     modelBuilder.Entity<Student>().Property(x => x.fullName).HasComputedColumnSql("[fName] + ' ' +[LName]");
          //  modelBuilder.Entity<Student>().HasIndex(X => X.Email).IsUnique();

            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                               .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<Invoice>().Property(x => x.qty)
                        .HasDefaultValue(1);

            modelBuilder.Entity<Invoice>().Property(x => x.createdDate)
                        .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Invoice>().Property(x => x.fullName)
                        .HasComputedColumnSql("[customerTitle] + ' ' + [customerName]");
            modelBuilder.Entity<Invoice>().Property(x => x.total)
                       .HasComputedColumnSql("[price] * [qty]");

            modelBuilder.HasSequence<int>("DeliveryOrder")
                .StartsAt(101)
                .IncrementsBy(1);

            modelBuilder.Entity<Book>().Property(p => p.DeliveryOrder)
                .HasDefaultValueSql("Next Value For DeliveryOrder");

            modelBuilder.Entity<Uniform>().Property(p => p.DeliveryOrder)
                 .HasDefaultValueSql("Next Value For DeliveryOrder");
            modelBuilder.Entity<Gender>().HasData(
                
                new Gender() { Id = 1,genderName = "Male"},
                 new Gender() { Id = 2, genderName = "Female" }
                );
        }
    }
}
