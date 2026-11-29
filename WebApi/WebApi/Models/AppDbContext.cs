using Microsoft.EntityFrameworkCore;
using WebApi.Models.WebApi.Models;

namespace WebApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Karyawan> Karyawan { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // TABLE KARYAWAN
            // =========================
            modelBuilder.Entity<Karyawan>(entity =>
            {
                // Nama tabel
                entity.ToTable("Karyawan");

                // Primary Key
                entity.HasKey(e => e.Nik);

                // Panjang kolom
                entity.Property(e => e.Nik)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Nama)
                    .HasMaxLength(100);

                entity.Property(e => e.JenisKelamin)
                    .HasMaxLength(1)

                    // Default Value
                    .HasDefaultValue("L");

                entity.Property(e => e.TempatLahir)
                    .HasMaxLength(100);

                entity.Property(e => e.Status)
                    .HasMaxLength(20);

                entity.Property(e => e.Alamat)
                    .HasMaxLength(255);

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.NoTelp)
                    .HasMaxLength(20);

               
            });

            // =========================
            // TABLE USERS
            // =========================
            modelBuilder.Entity<Users>(entity =>
            {
                // Nama tabel
                entity.ToTable("Users");

                // Primary Key
                entity.HasKey(e => e.Username);

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Password)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.Role)
                    .HasMaxLength(20);

                // Default Value
                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                // Default GETDATE()
                entity.Property(e => e.CreatedOn)
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.Nik)
                    .HasMaxLength(20);

                // Foreign Key
                entity.HasOne(e => e.Karyawan)
                    .WithOne(k => k.User)
                    .HasForeignKey<Users>(e => e.Nik)
                    .HasConstraintName("FK_USERS_KARYAWAN")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Customer - Order
            modelBuilder.Entity<Customer>(entity =>
            {
                // Nama tabel
                entity.ToTable("Customers");

                // Primary Key
                entity.HasKey(e => e.CustomerId);

                entity.Property(e => e.CustomerId)
                     .HasMaxLength(8)
                     .IsUnicode(false)
                     .IsRequired();

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.Phone)
                    .HasMaxLength(20);

                entity.Property(e => e.Address)
                    .HasMaxLength(255);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);
            });
            //tabel Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");

                entity.HasKey(e => e.ProductId);

                entity.Property(e => e.ProductId)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(e => e.ProductName)
                    .HasMaxLength(150)
                    .IsRequired();

                // Relasi Category
                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(e => e.CategoryId)
                    .HasConstraintName("FK_Products_Categories")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.Price)
                    .HasPrecision(18, 2);

                entity.Property(e => e.Stock)
                    .HasDefaultValue(0);

                entity.Property(e => e.Photo)
                    .HasMaxLength(500);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasMany(e => e.OrderDetails)
                    .WithOne(d => d.Product)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_OrderDetails_Products")
                    .OnDelete(DeleteBehavior.Restrict);
            });
            //tabel Order
            modelBuilder.Entity<Product>(entity =>
            {
                // Nama tabel
                entity.ToTable("Products");

                // Primary Key
                entity.HasKey(e => e.ProductId);

                entity.Property(e => e.ProductId)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(e => e.ProductName)
                    .HasMaxLength(150)
                    .IsRequired();

                // Harga
                entity.Property(e => e.Price)
                    .HasPrecision(18, 2);

                // Stok
                entity.Property(e => e.Stock)
                    .HasDefaultValue(0);

                // Foto
                entity.Property(e => e.Photo)
                    .HasMaxLength(500);

                // Status
                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                // Tanggal dibuat
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                // Relasi OrderDetails
                entity.HasMany(e => e.OrderDetails)
                    .WithOne(d => d.Product)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_OrderDetails_Products")
                    .OnDelete(DeleteBehavior.Restrict);
                // Replace ambiguous usage of 'Category' navigation property in Product entity configuration
                // with explicit property access using string overloads to avoid CS0229.

                // Replace this block:
                /*
                entity.HasOne(e => e.Category)
                   .WithMany(c => c.Products)
                   .HasForeignKey(e => e.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
                */

                // With this:
                entity.HasOne<Category>("Category")
                    .WithMany("Products")
                    .HasForeignKey("CategoryId")
                    .OnDelete(DeleteBehavior.Restrict);
            });
            //tabel OrderDetail
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                // Nama tabel
                entity.ToTable("OrderDetails");

                // Primary Key
                entity.HasKey(e => e.OrderDetailId);

                entity.Property(e => e.UnitPrice)
                    .HasPrecision(18, 2);

                entity.Property(e => e.SubTotal)
                    .HasPrecision(18, 2);

                entity.Property(e => e.ProductId)
                     .HasMaxLength(8)
                     .IsUnicode(false)
                     .IsRequired();

                // Relationship dengan Product
                entity.HasOne(e => e.Product)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(e => e.ProductId)
                    .HasConstraintName("FK_OrderDetails_Products")
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship dengan Order
                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(e => e.OrderId)
                    .HasConstraintName("FK_OrderDetails_Orders")
                    .OnDelete(DeleteBehavior.Restrict);


            });

        }
    }
}
