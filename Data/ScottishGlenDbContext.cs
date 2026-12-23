using Microsoft.EntityFrameworkCore;
using ScottishGlenApp.Models;
namespace ScottishGlenApp.Data{
    public class ScottishGlenDbContext:DbContext{
        public ScottishGlenDbContext(DbContextOptions<ScottishGlenDbContext>options):base(options){
        }   
        public DbSet<Asset> Assets {get; set;} = null!;
        public DbSet<Employee> Employees {get; set;} = null!;
        public DbSet<Department> Departments {get; set;} = null!;
        public DbSet<Software> SoftwareAssets {get; set;} = null!;
        public DbSet<AssetSoftware> AssetSoftwareLinks {get; set;} = null!;
        protected override void OnModelCreating (ModelBuilder modelBuilder){
            modelBuilder.Entity<Asset>().HasKey(a=>a.assetID);
            modelBuilder.Entity<Employee>().HasKey(e=>e.employeeID);
            modelBuilder.Entity<Department>().HasKey(d=>d.departmentID);
            modelBuilder.Entity<Software>().HasKey(s=>s.softwareID);
            modelBuilder.Entity<AssetSoftware>().HasKey(link => new {link.assetID, link.softwareID});
            modelBuilder.Entity<Asset>().ToTable("Asset");
            modelBuilder.Entity<Employee>().ToTable("Employee");
            modelBuilder.Entity<Employee>()
            .Property(e=>e.passwordHash)
            .HasMaxLength(512)
            .IsRequired(false);
            modelBuilder.Entity<Employee>()
                .Property(e=>e.email)
                .HasMaxLength(255)
                .IsRequired();
            modelBuilder.Entity<Employee>()
                .HasIndex(e=>e.email)
                .IsUnique()
                .HasDatabaseName("UX_Employee_Email");
            modelBuilder.Entity<Department>().ToTable("Department");
            modelBuilder.Entity<Software>().ToTable("Software");
            modelBuilder.Entity<AssetSoftware>().ToTable("AssetSoftware");
             modelBuilder.Entity<AssetSoftware>()
                .Property(link => link.linkDate)
                .HasColumnType("date")
                .IsRequired();
            modelBuilder.Entity<Software>()
                .Property(s=>s.softwareName)
                .HasMaxLength(150)
                .IsRequired();
            modelBuilder.Entity<Software>()
                .Property(s=>s.version)
                .HasMaxLength(100)
                .IsRequired();  
            modelBuilder.Entity<Software>()
                .Property(s=>s.manufacturer)
                .HasMaxLength(100)
                .IsRequired(); 
            modelBuilder.Entity<Asset>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(a=>a.employeeID);
            modelBuilder.Entity<Employee>()
                .HasOne<Department>()
                .WithMany()
                .HasForeignKey(b=>b.departmentID);
            modelBuilder.Entity<AssetSoftware>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(link => link.assetID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<AssetSoftware>()
                .HasOne<Software>()
                .WithMany()
                .HasForeignKey(link => link.softwareID)
                .OnDelete(DeleteBehavior.Cascade);
        }
     }
}