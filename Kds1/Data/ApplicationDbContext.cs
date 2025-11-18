using Microsoft.EntityFrameworkCore;
using Kds1.Models;

namespace Kds1.Data
{
    /// <summary>
    /// Veritabanı bağlam sınıfı
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Kullanıcı tercihleri
        public DbSet<UserPreference> UserPreferences { get; set; }

        // Oluşturulan programlar
        public DbSet<FitnessProgramEntity> FitnessPrograms { get; set; }

        // Program oturumları
        public DbSet<SessionEntity> Sessions { get; set; }

        // Program egzersizleri
        public DbSet<ProgramExerciseEntity> ProgramExercises { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UserPreference yapılandırması
            modelBuilder.Entity<UserPreference>(entity =>
            {
                entity.ToTable("UserPreferences");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Goal).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Experience).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Equipment).IsRequired().HasMaxLength(50);
                entity.Property(e => e.WeeklyDays).IsRequired();
                entity.Property(e => e.Constraints).HasMaxLength(500);
                entity.Property(e => e.SelectedDays).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            // FitnessProgramEntity yapılandırması
            modelBuilder.Entity<FitnessProgramEntity>(entity =>
            {
                entity.ToTable("FitnessPrograms");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Goal).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Experience).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Equipment).IsRequired().HasMaxLength(50);
                entity.Property(e => e.WeeklyDays).IsRequired();
                entity.Property(e => e.TopScore).IsRequired();
                entity.Property(e => e.SelectedDays).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CreatedAt).IsRequired();

                // UserPreference ile ilişki
                entity.HasOne(e => e.UserPreference)
                      .WithMany()
                      .HasForeignKey(e => e.UserPreferenceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // SessionEntity yapılandırması
            modelBuilder.Entity<SessionEntity>(entity =>
            {
                entity.ToTable("Sessions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SessionNumber).IsRequired();
                entity.Property(e => e.DayName).HasMaxLength(50);

                // FitnessProgram ile ilişki
                entity.HasOne(e => e.FitnessProgram)
                      .WithMany(p => p.Sessions)
                      .HasForeignKey(e => e.FitnessProgramId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ProgramExerciseEntity yapılandırması
            modelBuilder.Entity<ProgramExerciseEntity>(entity =>
            {
                entity.ToTable("ProgramExercises");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Reps).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Rest).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Sets).IsRequired();
                entity.Property(e => e.Duration).IsRequired();
                entity.Property(e => e.Score).IsRequired();

                // Session ile ilişki
                entity.HasOne(e => e.Session)
                      .WithMany(s => s.Exercises)
                      .HasForeignKey(e => e.SessionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}


