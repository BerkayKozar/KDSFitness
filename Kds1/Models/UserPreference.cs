using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kds1.Models
{
    /// <summary>
    /// Kullanıcı tercihleri entity modeli
    /// </summary>
    [Table("UserPreferences")]
    public class UserPreference
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Hedef seçimi zorunludur")]
        [StringLength(50)]
        [Display(Name = "Hedef")]
        public string Goal { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deneyim seviyesi seçimi zorunludur")]
        [StringLength(50)]
        [Display(Name = "Deneyim Seviyesi")]
        public string Experience { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ekipman seçimi zorunludur")]
        [StringLength(50)]
        [Display(Name = "Ekipman")]
        public string Equipment { get; set; } = string.Empty;

        [Required(ErrorMessage = "Haftalık gün sayısı zorunludur")]
        [Range(1, 7, ErrorMessage = "Haftalık gün sayısı 1-7 arasında olmalıdır")]
        [Display(Name = "Haftalık Antrenman Gün Sayısı")]
        public double WeeklyDays { get; set; } = 4;

        [StringLength(500)]
        [Display(Name = "Kısıtlamalar")]
        public string? Constraints { get; set; }

        [Required]
        [StringLength(200)]
        public string SelectedDays { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}


