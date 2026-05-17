using Microsoft.EntityFrameworkCore;
using Task7.Entities;

namespace Task7.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Pc> Pcs{ get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<PcComponent> PcComponents { get; set; }
        public DbSet<ComponentManufacturer> ComponentManufacturers{ get; set; }
        public DbSet<ComponentType> ComponentTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PcComponent>()
                .HasKey(pc => new { pc.PcId, pc.ComponentCode });


            modelBuilder.Entity<Component>()
                .Property(c => c.Code)
                .HasColumnType("char(10)");

            modelBuilder.Entity<PcComponent>()
                .Property(pc => pc.ComponentCode)
                .HasColumnType("char(10)");

            modelBuilder.Entity<ComponentManufacturer>()
                .Property(cm => cm.FoundationDate)
                .HasColumnType("date");


            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
            );

            modelBuilder.Entity<ComponentManufacturer>().HasData(
                new ComponentManufacturer { Id = 1, Abbreviation = "INTC", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) },
                new ComponentManufacturer { Id = 2, Abbreviation = "NVDA", FullName = "NVIDIA Corporation", FoundationDate = new DateTime(1993, 4, 5) },
                new ComponentManufacturer { Id = 3, Abbreviation = "CRCL", FullName = "Crucial Technology", FoundationDate = new DateTime(1996, 9, 2) }
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Code = "CPU-INT127", Name = "Intel Core i7-12700K", Description = "12th Gen Processor", ComponentTypesId = 1, ComponentManufacturersId = 1 },
                new Component { Code = "GPU-NVD407", Name = "NVIDIA RTX 4070 Ti", Description = "12GB VRAM Desktop GPU", ComponentTypesId = 2, ComponentManufacturersId = 2 },
                new Component { Code = "RAM-CRU032", Name = "Crucial DDR5 32GB Kit", Description = "5600MHz Desktop Memory", ComponentTypesId = 3, ComponentManufacturersId = 3 }
            );

            modelBuilder.Entity<Pc>().HasData(
                new Pc { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
                new Pc { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
                new Pc { Id = 3, Name = "Creator Studio Workstation", Weight = 15.0f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 1, 10, 0, 0), Stock = 3 }
            );

            modelBuilder.Entity<PcComponent>().HasData(
                new PcComponent { PcId = 1, ComponentCode = "CPU-INT127", Amount = 1 },
                new PcComponent { PcId = 1, ComponentCode = "GPU-NVD407", Amount = 1 },
                new PcComponent { PcId = 2, ComponentCode = "RAM-CRU032", Amount = 2 }
            );
        }
    }
}
