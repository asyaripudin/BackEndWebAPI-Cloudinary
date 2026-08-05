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
        }
    }
}
