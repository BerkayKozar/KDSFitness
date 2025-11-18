using System.Collections.Generic;

namespace Kds1.Models
{
    /// <summary>
    /// Oluşturulan fitness programı modeli
    /// </summary>
    public class FitnessProgram
    {
        public string Goal { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Equipment { get; set; } = string.Empty;
        public double WeeklyDays { get; set; }
        public List<string> SelectedDays { get; set; } = new List<string>();
        public int SessionsPerWeek { get; set; }
        public int ExercisesPerSession { get; set; }
        public List<Session> Sessions { get; set; } = new List<Session>();
        public double TopScore { get; set; }
    }
}


