using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kds1.Models
{
    /// <summary>
    /// Oluşturulan fitness programı entity modeli
    /// </summary>
    [Table("FitnessPrograms")]
    public class FitnessProgramEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserPreferenceId { get; set; }

        [ForeignKey("UserPreferenceId")]
        public UserPreference? UserPreference { get; set; }

        [Required]
        [StringLength(50)]
        public string Goal { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Experience { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Equipment { get; set; } = string.Empty;

        [Required]
        public double WeeklyDays { get; set; }

        [Required]
        [StringLength(200)]
        public string SelectedDays { get; set; } = string.Empty;

        [Required]
        public int SessionsPerWeek { get; set; }

        [Required]
        public int ExercisesPerSession { get; set; }

        [Required]
        public double TopScore { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<SessionEntity> Sessions { get; set; } = new List<SessionEntity>();
    }
}


