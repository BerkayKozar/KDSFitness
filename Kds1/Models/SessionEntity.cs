using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kds1.Models
{
    /// <summary>
    /// Antrenman oturumu entity modeli
    /// </summary>
    [Table("Sessions")]
    public class SessionEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FitnessProgramId { get; set; }

        [ForeignKey("FitnessProgramId")]
        public FitnessProgramEntity? FitnessProgram { get; set; }

        [Required]
        public int SessionNumber { get; set; }

        [StringLength(50)]
        public string? DayName { get; set; }

        // Navigation property
        public virtual ICollection<ProgramExerciseEntity> Exercises { get; set; } = new List<ProgramExerciseEntity>();
    }
}


