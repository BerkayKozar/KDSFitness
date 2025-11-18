namespace Kds1.Models
{
    /// <summary>
    /// Egzersiz modeli
    /// </summary>
    public class Exercise
    {
        public string Name { get; set; } = string.Empty;
        public int Intensity { get; set; }
        public int Duration { get; set; }
        public int Calories { get; set; }
        public int Difficulty { get; set; }
        public int Equipment { get; set; }
    }

    /// <summary>
    /// Program egzersizi (set, tekrar bilgileri ile)
    /// </summary>
    public class ProgramExercise
    {
        public string Name { get; set; } = string.Empty;
        public int Sets { get; set; }
        public string Reps { get; set; } = string.Empty;
        public string Rest { get; set; } = string.Empty;
        public int Duration { get; set; }
        public double Score { get; set; }
    }
}


