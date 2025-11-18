using System.ComponentModel.DataAnnotations;

namespace Kds1.Models
{
    /// <summary>
    /// Kullanıcı tercihleri modeli
    /// </summary>
    public class UserPreferences
    {
        [Required(ErrorMessage = "Hedef seçimi zorunludur")]
        [Display(Name = "Hedef")]
        public string Goal { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deneyim seviyesi seçimi zorunludur")]
        [Display(Name = "Deneyim Seviyesi")]
        public string Experience { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ekipman seçimi zorunludur")]
        [Display(Name = "Ekipman")]
        public string Equipment { get; set; } = string.Empty;

        [Required(ErrorMessage = "Haftalık süre zorunludur")]
        [Range(1, 20, ErrorMessage = "Haftalık süre 1-20 saat arasında olmalıdır")]
        [Display(Name = "Haftalık Süre (Saat)")]
        public double WeeklyHours { get; set; } = 5;

        [Display(Name = "Kısıtlamalar")]
        public string? Constraints { get; set; }
    }
}

