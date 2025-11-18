using System.Collections.Generic;

namespace Kds1.Models
{
    /// <summary>
    /// Antrenman oturumu modeli
    /// </summary>
    public class Session
    {
        public int SessionNumber { get; set; }
        public string? DayName { get; set; }
        public List<ProgramExercise> Exercises { get; set; } = new List<ProgramExercise>();
    }
}


