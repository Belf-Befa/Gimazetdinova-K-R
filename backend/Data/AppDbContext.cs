using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Assembly> Assemblies { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<EquipmentModel> EquipmentModels { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Electrician> Electricians { get; set; }
        public DbSet<Assembler> Assemblers { get; set; } // <--- ДОБАВИЛИ

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // assembly
            modelBuilder.Entity<Assembly>().ToTable("assembly");
            modelBuilder.Entity<Assembly>().Property(a => a.Id).HasColumnName("id");
            modelBuilder.Entity<Assembly>().Property(a => a.Number).HasColumnName("number");
            modelBuilder.Entity<Assembly>().Property(a => a.EquipmentName).HasColumnName("equipment_name");
            modelBuilder.Entity<Assembly>().Property(a => a.OrderDate).HasColumnName("order_date");
            modelBuilder.Entity<Assembly>().Property(a => a.Customer).HasColumnName("customer");
            modelBuilder.Entity<Assembly>().Property(a => a.Status).HasColumnName("status");
            modelBuilder.Entity<Assembly>().Property(a => a.PlannedStart).HasColumnName("planned_start");
            modelBuilder.Entity<Assembly>().Property(a => a.ActualStart).HasColumnName("actual_start");
            modelBuilder.Entity<Assembly>().Property(a => a.ActualEnd).HasColumnName("actual_end");
            modelBuilder.Entity<Assembly>().Property(a => a.PlannedShipment).HasColumnName("planned_shipment");
            modelBuilder.Entity<Assembly>().Property(a => a.ActualShipment).HasColumnName("actual_shipment");
            modelBuilder.Entity<Assembly>().Property(a => a.Electrician).HasColumnName("electrician");
            
            modelBuilder.Entity<Assembly>().Property(a => a.AssemblerId).HasColumnName("assembler_id"); // <--- БЫЛО assignee_user_id
            
            modelBuilder.Entity<Assembly>().Property(a => a.SerialNumber).HasColumnName("serial_number");
            modelBuilder.Entity<Assembly>().Property(a => a.Notes).HasColumnName("notes");
            modelBuilder.Entity<Assembly>().Property(a => a.PackagingInfo).HasColumnName("packaging_info");
            modelBuilder.Entity<Assembly>().Property(a => a.DisassemblyInfo).HasColumnName("disassembly_info");
            modelBuilder.Entity<Assembly>().Property(a => a.CreatedAt).HasColumnName("created_at");
            modelBuilder.Entity<Assembly>().Property(a => a.CreatedByUserId).HasColumnName("created_by_user_id");

            // statuses
            modelBuilder.Entity<Status>().ToTable("statuses");
            modelBuilder.Entity<Status>().Property(s => s.Id).HasColumnName("id");
            modelBuilder.Entity<Status>().Property(s => s.Name).HasColumnName("name");

            // users
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<User>().Property(u => u.Id).HasColumnName("id");
            modelBuilder.Entity<User>().Property(u => u.Email).HasColumnName("email");
            modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasColumnName("password_hash");
            modelBuilder.Entity<User>().Property(u => u.Name).HasColumnName("name");
            modelBuilder.Entity<User>().Property(u => u.Role).HasColumnName("role");
            modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasColumnName("created_at");

            // equipment_models
            modelBuilder.Entity<EquipmentModel>().ToTable("equipment_models");
            modelBuilder.Entity<EquipmentModel>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<EquipmentModel>().Property(e => e.CategoryId).HasColumnName("category_id");
            modelBuilder.Entity<EquipmentModel>().Property(e => e.Name).HasColumnName("name");

            // customers
            modelBuilder.Entity<Customer>().ToTable("customers");
            modelBuilder.Entity<Customer>().Property(c => c.Id).HasColumnName("id");
            modelBuilder.Entity<Customer>().Property(c => c.Name).HasColumnName("name");

            // electricians
            modelBuilder.Entity<Electrician>().ToTable("electricians");
            modelBuilder.Entity<Electrician>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Electrician>().Property(e => e.Name).HasColumnName("name");

            // assemblers (новый справочник)
            modelBuilder.Entity<Assembler>().ToTable("assemblers");
            modelBuilder.Entity<Assembler>().Property(a => a.Id).HasColumnName("id");
            modelBuilder.Entity<Assembler>().Property(a => a.Name).HasColumnName("name");
            modelBuilder.Entity<Assembler>().Property(a => a.UserId).HasColumnName("user_id");

            // --- НАСТРОЙКА СВЯЗЕЙ (JOIN) ---
            modelBuilder.Entity<Assembly>()
                .HasOne(a => a.EquipmentModel)
                .WithMany()
                .HasForeignKey(a => a.EquipmentName);

            modelBuilder.Entity<Assembly>()
                .HasOne(a => a.CustomerNavigation)
                .WithMany()
                .HasForeignKey(a => a.Customer);

            modelBuilder.Entity<Assembly>()
                .HasOne(a => a.StatusNavigation)
                .WithMany()
                .HasForeignKey(a => a.Status);

            modelBuilder.Entity<Assembly>()
                .HasOne(a => a.ElectricianNavigation)
                .WithMany()
                .HasForeignKey(a => a.Electrician);

            modelBuilder.Entity<Assembly>()
                .HasOne(a => a.CreatedBy)
                .WithMany()
                .HasForeignKey(a => a.CreatedByUserId);

            modelBuilder.Entity<Assembly>()
                .HasOne(a => a.AssemblerNavigation) // <--- БЫЛО Assignee
                .WithMany()
                .HasForeignKey(a => a.AssemblerId); // <--- БЫЛО AssigneeUserId
        }
    }
}