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
        public DbSet<Assembler> Assemblers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- НАСТРОЙКА assembly ---
            modelBuilder.Entity<Assembly>(e =>
            {
                e.ToTable("assembly");
                e.HasKey(a => a.Id).HasName("assembly_pkey");
                e.Property(a => a.Id).HasColumnName("id");
                e.Property(a => a.Number).HasColumnName("number");
                e.Property(a => a.EquipmentId).HasColumnName("equipment_id");
                e.Property(a => a.OrderDate).HasColumnName("order_date").HasColumnType("date");
                e.Property(a => a.Customer).HasColumnName("customer");
                e.Property(a => a.Status).HasColumnName("status");
                e.Property(a => a.PlannedStart).HasColumnName("planned_start").HasColumnType("timestamptz");
                e.Property(a => a.ActualStart).HasColumnName("actual_start").HasColumnType("timestamptz");
                e.Property(a => a.ActualEnd).HasColumnName("actual_end").HasColumnType("timestamptz");
                e.Property(a => a.PlannedShipment).HasColumnName("planned_shipment").HasColumnType("timestamptz");
                e.Property(a => a.ActualShipment).HasColumnName("actual_shipment").HasColumnType("timestamptz");
                e.Property(a => a.Electrician).HasColumnName("electrician");
                e.Property(a => a.AssemblerId).HasColumnName("assembler_id");
                e.Property(a => a.SerialNumber).HasColumnName("serial_number");
                e.Property(a => a.Notes).HasColumnName("notes").HasMaxLength(2000);
                e.Property(a => a.PackagingInfo).HasColumnName("packaging_info");
                e.Property(a => a.DisassemblyInfo).HasColumnName("disassembly_info");
                e.Property(a => a.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz").IsRequired();
                e.Property(a => a.CreatedByUserId).HasColumnName("created_by_user_id");

                // Связи (Foreign Keys)
                e.HasOne(a => a.EquipmentModel).WithMany().HasForeignKey(a => a.EquipmentId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.CustomerNavigation).WithMany().HasForeignKey(a => a.Customer).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.StatusNavigation).WithMany().HasForeignKey(a => a.Status).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.ElectricianNavigation).WithMany().HasForeignKey(a => a.Electrician).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.CreatedBy).WithMany().HasForeignKey(a => a.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.AssemblerNavigation).WithMany().HasForeignKey(a => a.AssemblerId).OnDelete(DeleteBehavior.Restrict);
            });

            // --- НАСТРОЙКА statuses ---
            modelBuilder.Entity<Status>().ToTable("statuses");
            modelBuilder.Entity<Status>().Property(s => s.Id).HasColumnName("id");
            modelBuilder.Entity<Status>().Property(s => s.Name).HasColumnName("name");

            // --- НАСТРОЙКА users ---
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<User>().Property(u => u.Id).HasColumnName("id");
            modelBuilder.Entity<User>().Property(u => u.Email).HasColumnName("email");
            modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasColumnName("password_hash");
            modelBuilder.Entity<User>().Property(u => u.Name).HasColumnName("name");
            modelBuilder.Entity<User>().Property(u => u.Role).HasColumnName("role");
            modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz").IsRequired();

            // --- НАСТРОЙКА equipment_models ---
            modelBuilder.Entity<EquipmentModel>().ToTable("equipment_models");
            modelBuilder.Entity<EquipmentModel>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<EquipmentModel>().Property(e => e.CategoryId).HasColumnName("category_id");
            modelBuilder.Entity<EquipmentModel>().Property(e => e.Name).HasColumnName("name");

            // --- НАСТРОЙКА customers ---
            modelBuilder.Entity<Customer>().ToTable("customers");
            modelBuilder.Entity<Customer>().Property(c => c.Id).HasColumnName("id");
            modelBuilder.Entity<Customer>().Property(c => c.Name).HasColumnName("name");

            // --- НАСТРОЙКА electricians ---
            modelBuilder.Entity<Electrician>().ToTable("electricians");
            modelBuilder.Entity<Electrician>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Electrician>().Property(e => e.Name).HasColumnName("name");

            // --- НАСТРОЙКА assemblers ---
            modelBuilder.Entity<Assembler>().ToTable("assemblers");
            modelBuilder.Entity<Assembler>().Property(a => a.Id).HasColumnName("id");
            modelBuilder.Entity<Assembler>().Property(a => a.Name).HasColumnName("name");
            modelBuilder.Entity<Assembler>().Property(a => a.UserId).HasColumnName("user_id");
            modelBuilder.Entity<Assembler>().HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}