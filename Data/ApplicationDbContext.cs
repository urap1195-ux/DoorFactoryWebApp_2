using DoorFactoryWebApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DoorFactoryWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<LegalEntityInfo> LegalEntityInfos { get; set; }
        public DbSet<SoleProprietorInfo> SoleProprietorInfos { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeePersonalInfo> EmployeePersonalInfos { get; set; }
        public DbSet<MaterialCategory> MaterialCategories { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<WarehouseSection> WarehouseSections { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<MaterialVariant> MaterialVariants { get; set; }
        public DbSet<MaterialMovement> MaterialMovements { get; set; }
        public DbSet<OrderMaterial> OrderMaterials { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }
        public DbSet<UserActionLog> UserActionLogs { get; set; }
        public DbSet<TestCategory> TestCategories { get; set; }
        public DbSet<TestCase> TestCases { get; set; }
        public DbSet<TestRun> TestRuns { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<InventorySession> InventorySessions { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Глобальный конвертер для всех DateTime (преобразование в UTC)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                            v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                            v => v));
                    }
                }
            }

            // КЛИЕНТЫ
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(c => c.ClientId);
                entity.Property(c => c.FullName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Phone).IsRequired().HasMaxLength(20);
                entity.Property(c => c.Email).HasMaxLength(100);
                entity.Property(c => c.Address).HasMaxLength(200);
                entity.Property(c => c.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(c => c.Phone);
                entity.HasIndex(c => c.FullName);
            });

            modelBuilder.Entity<LegalEntityInfo>(entity =>
            {
                entity.HasKey(l => l.LegalEntityInfoId);
                entity.Property(l => l.INN).IsRequired().HasMaxLength(12);
                entity.Property(l => l.KPP).IsRequired().HasMaxLength(9);
                entity.Property(l => l.OGRN).IsRequired().HasMaxLength(15);
                entity.Property(l => l.LegalAddress).IsRequired().HasMaxLength(200);
                entity.Property(l => l.DirectorName).HasMaxLength(100);

                entity.HasOne(l => l.Client)
                      .WithOne(c => c.LegalEntityInfo)
                      .HasForeignKey<LegalEntityInfo>(l => l.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SoleProprietorInfo>(entity =>
            {
                entity.HasKey(s => s.SoleProprietorInfoId);
                entity.Property(s => s.INN).IsRequired().HasMaxLength(12);
                entity.Property(s => s.OGRNIP).IsRequired().HasMaxLength(15);
                entity.Property(s => s.RegistrationAddress).IsRequired().HasMaxLength(200);

                entity.HasOne(s => s.Client)
                      .WithOne(c => c.SoleProprietorInfo)
                      .HasForeignKey<SoleProprietorInfo>(s => s.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // СОТРУДНИКИ
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Position).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.HasIndex(e => e.Phone);
                entity.HasIndex(e => e.FullName);
            });

            modelBuilder.Entity<EmployeePersonalInfo>(entity =>
            {
                entity.HasKey(p => p.EmployeePersonalInfoId);
                entity.Property(p => p.PassportSeries).HasMaxLength(4);
                entity.Property(p => p.PassportNumber).HasMaxLength(6);
                entity.Property(p => p.PassportIssuedBy).HasMaxLength(200);
                entity.Property(p => p.PassportDepartmentCode).HasMaxLength(7);
                entity.Property(p => p.INN).HasMaxLength(12);
                entity.Property(p => p.SNILS).HasMaxLength(11);
                entity.Property(p => p.BirthPlace).HasMaxLength(200);
                entity.Property(p => p.RegistrationAddress).HasMaxLength(200);
                entity.Property(p => p.Citizenship).HasMaxLength(50);

                entity.HasOne(p => p.Employee)
                      .WithOne(e => e.PersonalInfo)
                      .HasForeignKey<EmployeePersonalInfo>(p => p.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // МАТЕРИАЛЫ (справочники)
            modelBuilder.Entity<MaterialCategory>(entity =>
            {
                entity.ToTable("MaterialCategories");
                entity.HasKey(m => m.MaterialCategoryId);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Description).HasMaxLength(255);
                entity.HasIndex(m => m.Name).IsUnique();
            });

            modelBuilder.Entity<Unit>(entity =>
            {
                entity.ToTable("Units");
                entity.HasKey(u => u.UnitId);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(50);
                entity.Property(u => u.ShortName).HasMaxLength(10);
                entity.Property(u => u.Description).HasMaxLength(255);
                entity.HasIndex(u => u.Name).IsUnique();
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Suppliers");
                entity.HasKey(s => s.SupplierId);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
                entity.Property(s => s.ContactPerson).HasMaxLength(100);
                entity.Property(s => s.Phone).HasMaxLength(20);
                entity.Property(s => s.Email).HasMaxLength(100);
                entity.Property(s => s.Address).HasMaxLength(255);
                entity.Property(s => s.Notes).HasMaxLength(500);
                entity.HasIndex(s => s.Name);
            });

            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.ToTable("Manufacturers");
                entity.HasKey(m => m.ManufacturerId);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Description).HasMaxLength(500);
                entity.Property(m => m.Country).HasMaxLength(200);
                entity.HasIndex(m => m.Name).IsUnique();
            });

            modelBuilder.Entity<WarehouseSection>(entity =>
            {
                entity.ToTable("WarehouseSections");
                entity.HasKey(w => w.WarehouseSectionId);
                entity.Property(w => w.Name).IsRequired().HasMaxLength(100);
                entity.Property(w => w.Description).HasMaxLength(255);
                entity.HasIndex(w => w.Name).IsUnique();
            });

            modelBuilder.Entity<MaterialType>(entity =>
            {
                entity.ToTable("MaterialTypes");
                entity.HasKey(m => m.MaterialTypeId);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Description).HasMaxLength(500);

                entity.HasOne(m => m.Category)
                      .WithMany()
                      .HasForeignKey(m => m.MaterialCategoryId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.Unit)
                      .WithMany()
                      .HasForeignKey(m => m.UnitId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(m => m.Name);
            });

            // ОСНОВНЫЕ СУЩНОСТИ МАТЕРИАЛОВ
            modelBuilder.Entity<MaterialVariant>(entity =>
            {
                entity.ToTable("MaterialVariants");
                entity.HasKey(m => m.MaterialVariantId);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Article).HasMaxLength(50);
                entity.Property(m => m.Specification).HasMaxLength(100);
                entity.Property(m => m.PropertiesJson).HasMaxLength(500);
                entity.Property(m => m.Price).HasColumnType("decimal(18,2)");
                entity.Property(m => m.StockQuantity).HasColumnType("decimal(18,2)");
                entity.Property(m => m.TotalCost).HasColumnType("decimal(18,2)");
                entity.Property(m => m.StorageLocation).HasMaxLength(100);
                entity.Property(m => m.Notes).HasMaxLength(500);

                entity.HasOne(m => m.MaterialType)
                      .WithMany(mt => mt.Variants)
                      .HasForeignKey(m => m.MaterialTypeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(m => m.Supplier)
                      .WithMany()
                      .HasForeignKey(m => m.SupplierId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.Manufacturer)
                      .WithMany()
                      .HasForeignKey(m => m.ManufacturerId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.WarehouseSection)
                      .WithMany()
                      .HasForeignKey(m => m.WarehouseSectionId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(m => m.Name);
                entity.HasIndex(m => m.Article);
                entity.HasIndex(m => m.Specification);
            });

            modelBuilder.Entity<MaterialMovement>(entity =>
            {
                entity.ToTable("MaterialMovements");
                entity.HasKey(m => m.MaterialMovementId);
                entity.Property(m => m.Quantity).HasColumnType("decimal(18,2)");
                entity.Property(m => m.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(m => m.TotalCost).HasColumnType("decimal(18,2)");
                entity.Property(m => m.MovementDate).IsRequired();
                entity.Property(m => m.Notes).HasMaxLength(500);

                entity.HasOne(m => m.MaterialVariant)
                      .WithMany(mv => mv.Movements)
                      .HasForeignKey(m => m.MaterialVariantId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(m => m.Manufacturer)
                      .WithMany()
                      .HasForeignKey(m => m.ManufacturerId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.ReceivedBy)
                      .WithMany()
                      .HasForeignKey(m => m.ReceivedByEmployeeId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.ReleasedBy)
                      .WithMany()
                      .HasForeignKey(m => m.ReleasedByEmployeeId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.RequestedBy)
                      .WithMany()
                      .HasForeignKey(m => m.RequestedByEmployeeId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.Order)
                      .WithMany()
                      .HasForeignKey(m => m.OrderId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.InventorySession)
                      .WithMany()
                      .HasForeignKey(m => m.InventorySessionId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(m => m.MovementDate);
            });

            // ЗАКАЗЫ
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(o => o.OrderId);
                entity.Property(o => o.OrderDate).IsRequired();
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(o => o.Notes).HasMaxLength(500);

                entity.HasOne(o => o.Client)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.ClientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Manager)
                      .WithMany(e => e.Orders)
                      .HasForeignKey(o => o.ManagerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(o => o.OrderDate);
                entity.HasIndex(o => o.Status);
            });

            modelBuilder.Entity<OrderMaterial>(entity =>
            {
                entity.ToTable("OrderMaterials");
                entity.HasKey(o => o.OrderMaterialId);
                entity.Property(o => o.Quantity).IsRequired();
                entity.Property(o => o.Note).HasMaxLength(500);

                entity.HasOne(o => o.Order)
                      .WithMany(o => o.OrderMaterials)
                      .HasForeignKey(o => o.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(o => o.MaterialVariant)
                      .WithMany(mv => mv.OrderMaterials)
                      .HasForeignKey(o => o.MaterialVariantId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // АУТЕНТИФИКАЦИЯ
            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.HasKey(a => a.AccountId);
                entity.Property(a => a.Username).IsRequired().HasMaxLength(50);
                entity.Property(a => a.PasswordHash).IsRequired().HasMaxLength(255);

                entity.HasOne(a => a.Role)
                      .WithMany()
                      .HasForeignKey(a => a.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Employee)
                      .WithOne(e => e.Account)
                      .HasForeignKey<Account>(a => a.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => a.Username).IsUnique();
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(r => r.RoleId);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(50);
                entity.Property(r => r.Description).HasMaxLength(255);
                entity.HasIndex(r => r.Name).IsUnique();
            });

            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.ToTable("ProductCategories");
                entity.HasKey(pc => pc.ProductCategoryId);
                entity.Property(pc => pc.Name).IsRequired().HasMaxLength(100);
                entity.Property(pc => pc.Description).HasMaxLength(255);
                entity.HasIndex(pc => pc.Name).IsUnique();
            });

            modelBuilder.Entity<ProductType>(entity =>
            {
                entity.ToTable("ProductTypes");
                entity.HasKey(pt => pt.ProductTypeId);
                entity.Property(pt => pt.Name).IsRequired().HasMaxLength(100);
                entity.Property(pt => pt.Description).HasMaxLength(255);

                entity.HasOne(pt => pt.Category)
                      .WithMany() // категория не имеет коллекции типов, можно добавить позже
                      .HasForeignKey(pt => pt.ProductCategoryId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(pt => new { pt.ProductCategoryId, pt.Name }).IsUnique(); // уникальность в пределах категории
            });

            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(p => p.ProductId);
                entity.Property(p => p.Article).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Width).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Height).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Depth).HasColumnType("decimal(18,2)");
                entity.Property(p => p.ParametersJson).HasMaxLength(1000);
                entity.Property(p => p.Description).HasMaxLength(1000);
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(p => p.Category)
                      .WithMany()
                      .HasForeignKey(p => p.ProductCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Type)
                      .WithMany()
                      .HasForeignKey(p => p.ProductTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Unit)
                      .WithMany()
                      .HasForeignKey(p => p.UnitId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(p => p.Article).IsUnique();
                entity.HasIndex(p => p.Name);
            });

            // ProductMaterial
            modelBuilder.Entity<ProductMaterial>(entity =>
            {
                entity.ToTable("ProductMaterials");
                entity.HasKey(pm => pm.ProductMaterialId);
                entity.Property(pm => pm.Quantity).HasColumnType("decimal(18,2)");
                entity.Property(pm => pm.Note).HasMaxLength(500);

                entity.HasOne(pm => pm.Product)
                      .WithMany(p => p.ProductMaterials)
                      .HasForeignKey(pm => pm.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pm => pm.MaterialVariant)
                      .WithMany(mv => mv.ProductMaterials)
                      .HasForeignKey(pm => pm.MaterialVariantId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(pm => new { pm.ProductId, pm.MaterialVariantId }).IsUnique();
            });

            // ЛОГИРОВАНИЕ ДЕЙСТВИЙ
            modelBuilder.Entity<UserActionLog>(entity =>
            {
                entity.ToTable("UserActionLogs");
                entity.HasKey(l => l.UserActionLogId);

                entity.Property(l => l.Timestamp).IsRequired();
                entity.Property(l => l.Username).HasMaxLength(50);
                entity.Property(l => l.RoleName).HasMaxLength(50);
                entity.Property(l => l.Controller).HasMaxLength(100);
                entity.Property(l => l.Action).HasMaxLength(100);
                entity.Property(l => l.HttpMethod).HasMaxLength(10);
                entity.Property(l => l.Path).HasMaxLength(500);
                entity.Property(l => l.IpAddress).HasMaxLength(50);
                entity.Property(l => l.ErrorMessage).HasColumnType("text");

                entity.HasOne(l => l.Employee)
                      .WithMany()
                      .HasForeignKey(l => l.EmployeeId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(l => l.Timestamp);
                entity.HasIndex(l => l.SessionId);
                entity.HasIndex(l => l.EmployeeId);
                entity.HasIndex(l => l.IsError);
            });

            // ТЕСТИРОВАНИЕ
            modelBuilder.Entity<TestCategory>(entity =>
            {
                entity.ToTable("TestCategories");
                entity.HasKey(c => c.TestCategoryId);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.Icon).HasMaxLength(10);
                entity.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<TestCase>(entity =>
            {
                entity.ToTable("TestCases");
                entity.HasKey(tc => tc.TestCaseId);
                entity.Property(tc => tc.Code).IsRequired().HasMaxLength(20);
                entity.Property(tc => tc.Title).IsRequired().HasMaxLength(300);
                entity.Property(tc => tc.Description).HasMaxLength(1000);
                entity.Property(tc => tc.ExpectedResult).HasMaxLength(500);
                entity.Property(tc => tc.ExecutorKey).HasMaxLength(100);

                entity.HasOne(tc => tc.Category)
                      .WithMany(c => c.TestCases)
                      .HasForeignKey(tc => tc.TestCategoryId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(tc => tc.Code).IsUnique();
                entity.HasIndex(tc => tc.TestCategoryId);
            });

            modelBuilder.Entity<TestRun>(entity =>
            {
                entity.ToTable("TestRuns");
                entity.HasKey(r => r.TestRunId);
                entity.Property(r => r.Notes).HasMaxLength(1000);

                entity.HasOne(r => r.Category)
                      .WithMany()
                      .HasForeignKey(r => r.TestCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Admin)
                      .WithMany()
                      .HasForeignKey(r => r.AdminEmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(r => r.StartedAt);
                entity.HasIndex(r => r.Status);
                entity.HasIndex(r => r.AdminEmployeeId);
            });

            modelBuilder.Entity<TestResult>(entity =>
            {
                entity.ToTable("TestResults");
                entity.HasKey(tr => tr.TestResultId);
                entity.Property(tr => tr.ActualResult).HasMaxLength(1000);
                entity.Property(tr => tr.Notes).HasMaxLength(1000);

                entity.HasOne(tr => tr.Run)
                      .WithMany(r => r.Results)
                      .HasForeignKey(tr => tr.TestRunId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(tr => tr.TestCase)
                      .WithMany(tc => tc.Results)
                      .HasForeignKey(tr => tr.TestCaseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(tr => new { tr.TestRunId, tr.TestCaseId }).IsUnique();
            });

            // РЕВИЗИИ ОСТАТКОВ
            modelBuilder.Entity<InventorySession>(entity =>
            {
                entity.ToTable("InventorySessions");
                entity.HasKey(e => e.InventorySessionId);
                entity.Property(e => e.StartedAt).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.Notes).HasMaxLength(1000);

                entity.HasOne(e => e.Employee)
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.StartedAt);
                entity.HasIndex(e => e.EmployeeId);
            });

            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.ToTable("InventoryItems");
                entity.HasKey(e => e.InventoryItemId);
                entity.Property(e => e.ExpectedQuantity).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ActualQuantity).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Notes).HasMaxLength(500);

                entity.HasOne(e => e.Session)
                      .WithMany(s => s.Items)
                      .HasForeignKey(e => e.InventorySessionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.MaterialVariant)
                      .WithMany()
                      .HasForeignKey(e => e.MaterialVariantId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Один материал не может быть дважды в одной сессии
                entity.HasIndex(e => new { e.InventorySessionId, e.MaterialVariantId }).IsUnique();
                entity.HasIndex(e => e.MaterialVariantId);
            });
        }
    }
}