using Excell_On_Services.Models;
using Microsoft.EntityFrameworkCore;

namespace Excell_On_Services.Context
{
    public class SqlContext : DbContext
    {
        public SqlContext(DbContextOptions<SqlContext> options) : base(options)
        {


        }
        public DbSet<UserModel> Users { get; set; }
        public DbSet<ServiceModel> Services { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ClientService> ClientServices { get; set; }

        public DbSet<ClientProduct> ClientProducts { get; set; }
        public DbSet<EmployeeAssignment> EmployeeAssignments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CallLog> CallLogs { get; set; }

        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<employeenotification> employeenotification { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<EmployeeAssignment>()
                .HasOne(ea => ea.Client)
                .WithMany()
                .HasForeignKey(ea => ea.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

           
            modelBuilder.Entity<EmployeeAssignment>()
                .HasOne(ea => ea.Employee)
                .WithMany(e => e.EmployeeAssignments)  
                .HasForeignKey(ea => ea.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);      

          
            modelBuilder.Entity<EmployeeAssignment>()
                .HasOne(ea => ea.ClientService)
                .WithMany()
                .HasForeignKey(ea => ea.ClientServiceId)
                .OnDelete(DeleteBehavior.Restrict);

          
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Client)
                .WithMany()
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.ClientService)
                .WithMany()
                .HasForeignKey(p => p.ClientServiceId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Complaint>()
     .HasOne(t => t.Employee)
     .WithMany()
     .HasForeignKey(t => t.EmployeeId)
     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
