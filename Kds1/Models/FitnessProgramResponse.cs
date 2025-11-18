namespace Kds1.Models
{
    /// <summary>
    /// API yanıt modeli
    /// </summary>
    public class FitnessProgramResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public FitnessProgram? Program { get; set; }
    }
}


