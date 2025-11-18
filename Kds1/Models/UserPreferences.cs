using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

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

        [Required(ErrorMessage = "Haftalık gün sayısı zorunludur")]
        [Range(1, 7, ErrorMessage = "Haftalık gün sayısı 1-7 arasında olmalıdır")]
        [Display(Name = "Haftalık Antrenman Gün Sayısı")]
        public double WeeklyDays { get; set; } = 4;

        [Display(Name = "Antrenman Günleri")]
        public List<string> SelectedDays { get; set; } = new();

        [Display(Name = "Kısıtlamalar")]
        public string? Constraints { get; set; }
    }
}


