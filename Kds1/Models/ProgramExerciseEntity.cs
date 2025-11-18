using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kds1.Models
{
    /// <summary>
    /// Program egzersizi entity modeli
    /// </summary>
    [Table("ProgramExercises")]
    public class ProgramExerciseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SessionId { get; set; }

        [ForeignKey("SessionId")]
        public SessionEntity? Session { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Sets { get; set; }

        [Required]
        [StringLength(50)]
        public string Reps { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Rest { get; set; } = string.Empty;

        [Required]
        public int Duration { get; set; }

        [Required]
        public double Score { get; set; }
    }
}


