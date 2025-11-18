using System;
using System.Collections.Generic;
using System.Linq;
using Kds1.Models;
using Kds1.Data;
using Microsoft.EntityFrameworkCore;

namespace Kds1.Services
{
    /// <summary>
    /// Fitness program oluşturma servisi
    /// </summary>
    public class FitnessProgramService
    {
        private readonly TOPSISService _topsisService;
        private readonly ApplicationDbContext _context;
        private static readonly string[] WeekDays = new[]
        {
            "Pazartesi","Salı","Çarşamba","Perşembe","Cuma","Cumartesi","Pazar"
        };

        public FitnessProgramService(TOPSISService topsisService, ApplicationDbContext context)
        {
            _topsisService = topsisService;
            _context = context;
        }

        // Egzersiz veritabanı
        private readonly Dictionary<string, List<Exercise>> _exerciseDatabase = new()
        {
            {
                "weight_loss", new List<Exercise>
                {
                    new() { Name = "HIIT Kardiyovasküler", Intensity = 9, Duration = 30, Calories = 400, Difficulty = 7, Equipment = 1 },
                    new() { Name = "Koşu", Intensity = 8, Duration = 45, Calories = 350, Difficulty = 6, Equipment = 0 },
                    new() { Name = "Bisiklet", Intensity = 7, Duration = 60, Calories = 300, Difficulty = 5, Equipment = 2 },
                    new() { Name = "Yürüyüş", Intensity = 5, Duration = 60, Calories = 200, Difficulty = 3, Equipment = 0 },
                    new() { Name = "Yüzme", Intensity = 8, Duration = 45, Calories = 350, Difficulty = 7, Equipment = 2 },
                    new() { Name = "Dans", Intensity = 6, Duration = 45, Calories = 250, Difficulty = 4, Equipment = 0 },
                    new() { Name = "Jump Rope", Intensity = 8, Duration = 20, Calories = 250, Difficulty = 6, Equipment = 1 }
                }
            },
            {
                "muscle_gain", new List<Exercise>
                {
                    new() { Name = "Bench Press", Intensity = 8, Duration = 45, Calories = 200, Difficulty = 7, Equipment = 3 },
                    new() { Name = "Squat", Intensity = 9, Duration = 45, Calories = 250, Difficulty = 8, Equipment = 2 },
                    new() { Name = "Deadlift", Intensity = 9, Duration = 45, Calories = 280, Difficulty = 9, Equipment = 3 },
                    new() { Name = "Pull-ups", Intensity = 8, Duration = 30, Calories = 150, Difficulty = 8, Equipment = 1 },
                    new() { Name = "Push-ups", Intensity = 7, Duration = 30, Calories = 120, Difficulty = 6, Equipment = 0 },
                    new() { Name = "Dumbbell Rows", Intensity = 7, Duration = 40, Calories = 180, Difficulty = 6, Equipment = 2 },
                    new() { Name = "Overhead Press", Intensity = 8, Duration = 35, Calories = 160, Difficulty = 7, Equipment = 2 },
                    new() { Name = "Lunges", Intensity = 7, Duration = 30, Calories = 140, Difficulty = 6, Equipment = 0 }
                }
            },
            {
                "endurance", new List<Exercise>
                {
                    new() { Name = "Uzun Mesafe Koşu", Intensity = 7, Duration = 60, Calories = 400, Difficulty = 7, Equipment = 0 },
                    new() { Name = "Bisiklet (Uzun)", Intensity = 6, Duration = 90, Calories = 450, Difficulty = 6, Equipment = 2 },
                    new() { Name = "Yüzme (Uzun)", Intensity = 7, Duration = 60, Calories = 400, Difficulty = 7, Equipment = 2 },
                    new() { Name = "Kürek Çekme", Intensity = 8, Duration = 45, Calories = 350, Difficulty = 8, Equipment = 2 },
                    new() { Name = "Yürüyüş (Uzun)", Intensity = 4, Duration = 120, Calories = 300, Difficulty = 4, Equipment = 0 },
                    new() { Name = "Circuit Training", Intensity = 7, Duration = 50, Calories = 350, Difficulty = 7, Equipment = 1 }
                }
            },
            {
                "strength", new List<Exercise>
                {
                    new() { Name = "Powerlifting", Intensity = 10, Duration = 60, Calories = 300, Difficulty = 10, Equipment = 3 },
                    new() { Name = "Olympic Lifts", Intensity = 10, Duration = 60, Calories = 320, Difficulty = 10, Equipment = 3 },
                    new() { Name = "Strongman Training", Intensity = 9, Duration = 75, Calories = 400, Difficulty = 9, Equipment = 3 },
                    new() { Name = "Calisthenics", Intensity = 8, Duration = 45, Calories = 200, Difficulty = 8, Equipment = 0 },
                    new() { Name = "Kettlebell Training", Intensity = 8, Duration = 45, Calories = 250, Difficulty = 7, Equipment = 2 }
                }
            },
            {
                "flexibility", new List<Exercise>
                {
                    new() { Name = "Yoga", Intensity = 4, Duration = 60, Calories = 150, Difficulty = 5, Equipment = 0 },
                    new() { Name = "Pilates", Intensity = 5, Duration = 45, Calories = 180, Difficulty = 6, Equipment = 1 },
                    new() { Name = "Stretching", Intensity = 3, Duration = 30, Calories = 80, Difficulty = 3, Equipment = 0 },
                    new() { Name = "Tai Chi", Intensity = 3, Duration = 45, Calories = 100, Difficulty = 4, Equipment = 0 },
                    new() { Name = "Barre", Intensity = 5, Duration = 45, Calories = 200, Difficulty = 6, Equipment = 1 }
                }
            },
            {
                "general", new List<Exercise>
                {
                    new() { Name = "CrossFit", Intensity = 9, Duration = 60, Calories = 400, Difficulty = 9, Equipment = 2 },
                    new() { Name = "Functional Training", Intensity = 7, Duration = 45, Calories = 250, Difficulty = 7, Equipment = 1 },
                    new() { Name = "Full Body Circuit", Intensity = 7, Duration = 40, Calories = 280, Difficulty = 6, Equipment = 1 },
                    new() { Name = "Bodyweight Training", Intensity = 6, Duration = 35, Calories = 200, Difficulty = 5, Equipment = 0 },
                    new() { Name = "TRX Training", Intensity = 7, Duration = 45, Calories = 220, Difficulty = 7, Equipment = 1 }
                }
            }
        };

        // Deneyim seviyesi çarpanları
        private readonly Dictionary<string, (double intensity, double difficulty, double duration)> _experienceMultipliers = new()
        {
            { "beginner", (0.7, 0.6, 0.8) },
            { "intermediate", (1.0, 1.0, 1.0) },
            { "advanced", (1.3, 1.4, 1.2) }
        };

        // Ekipman eşleştirme
        private readonly Dictionary<string, int> _equipmentMapping = new()
        {
            { "none", 0 },
            { "basic", 1 },
            { "gym", 3 }
        };

        /// <summary>
        /// Ekipman skorunu hesaplar
        /// </summary>
        private double GetEquipmentScore(string equipment, Exercise exercise)
        {
            int userEquipment = _equipmentMapping.GetValueOrDefault(equipment, 0);
            int exerciseEquipment = exercise.Equipment;

            if (exerciseEquipment <= userEquipment)
            {
                return 10 - (userEquipment - exerciseEquipment);
            }
            else
            {
                return Math.Max(0, 10 - (exerciseEquipment - userEquipment) * 3);
            }
        }

        /// <summary>
        /// Kullanıcı tercihlerine göre fitness programı oluşturur ve veritabanına kaydeder
        /// </summary>
        public async Task<FitnessProgramEntity> GenerateProgramAsync(UserPreference userPreference)
        {
            string goal = userPreference.Goal;
            string experience = userPreference.Experience;
            string equipment = userPreference.Equipment;
            double weeklyDays = Math.Max(1, userPreference.WeeklyDays);
            var selectedDays = NormalizeSelectedDays(ParseCsv(userPreference.SelectedDays), (int)Math.Round(weeklyDays));
            string constraints = (userPreference.Constraints ?? "").ToLower();

            // Hedef için egzersizleri al
            List<Exercise> exercises = _exerciseDatabase.GetValueOrDefault(goal, _exerciseDatabase["general"]);

            // Kısıtlamalara göre filtrele
            if (constraints.Contains("sırt") || constraints.Contains("bel"))
            {
                exercises = exercises.Where(e => !e.Name.ToLower().Contains("deadlift")).ToList();
            }
            if (constraints.Contains("diz") || constraints.Contains("knee"))
            {
                exercises = exercises.Where(e => 
                    !e.Name.ToLower().Contains("squat") && 
                    !e.Name.ToLower().Contains("lunge")).ToList();
            }

            // TOPSIS için karar matrisi oluştur
            double[][] decisionMatrix = new double[exercises.Count][];
            var (intensityMult, difficultyMult, durationMult) = _experienceMultipliers[experience];

            int sessionsPerWeek = selectedDays.Count;
            double availableMinutesPerSession = Math.Max(30, (weeklyDays * 60) / sessionsPerWeek);

            for (int i = 0; i < exercises.Count; i++)
            {
                Exercise exercise = exercises[i];
                double adjustedIntensity = exercise.Intensity * intensityMult;
                double adjustedDifficulty = exercise.Difficulty * difficultyMult;
                double adjustedDuration = exercise.Duration * durationMult;
                double equipmentScore = GetEquipmentScore(equipment, exercise);

                // Süre uyumu hesapla
                double durationMatch = 10 - Math.Abs(adjustedDuration - availableMinutesPerSession) / 10;

                decisionMatrix[i] = new double[]
                {
                    adjustedIntensity,           // Kriter 1: Yoğunluk (faydalı)
                    exercise.Calories,           // Kriter 2: Kalori (faydalı)
                    equipmentScore,              // Kriter 3: Ekipman uyumu (faydalı)
                    10 - adjustedDifficulty,      // Kriter 4: Zorluk kolaylığı (faydalı, ters çevrilmiş)
                    Math.Max(0, durationMatch)   // Kriter 5: Süre uyumu (faydalı)
                };
            }

            // Kriter ağırlıkları (hedefe göre)
            double[] weights = goal switch
            {
                "weight_loss" => new double[] { 0.2, 0.4, 0.1, 0.1, 0.2 },
                "muscle_gain" => new double[] { 0.3, 0.2, 0.2, 0.2, 0.1 },
                "endurance" => new double[] { 0.2, 0.2, 0.1, 0.2, 0.3 },
                "strength" => new double[] { 0.4, 0.1, 0.2, 0.2, 0.1 },
                _ => new double[] { 0.25, 0.25, 0.15, 0.15, 0.2 }
            };

            // Tüm kriterler faydalı
            bool[] isBeneficial = new bool[] { true, true, true, true, true };

            // TOPSIS çalıştır
            double[] scores = _topsisService.Solve(decisionMatrix, weights, isBeneficial);
            var rankings = _topsisService.RankAlternatives(scores);

            // Program için egzersizleri seç
            int exercisesPerSession = experience switch
            {
                "beginner" => 4,
                "intermediate" => 5,
                _ => 6
            };

            List<Session> sessions = new();
            HashSet<int> usedIndices = new();

            // En iyi egzersizleri oturumlara dağıt
            for (int session = 0; session < sessionsPerWeek; session++)
            {
                Session sessionObj = new() { SessionNumber = session + 1, DayName = selectedDays[session] };
                int count = 0;

                foreach (var (index, score) in rankings)
                {
                    if (count >= exercisesPerSession) break;
                    if (usedIndices.Contains(index)) continue;

                    Exercise exercise = exercises[index];
                    var (_, _, durationMultiplier) = _experienceMultipliers[experience];

                    sessionObj.Exercises.Add(new ProgramExercise
                    {
                        Name = exercise.Name,
                        Sets = experience switch
                        {
                            "beginner" => 3,
                            "intermediate" => 4,
                            _ => 5
                        },
                        Reps = experience switch
                        {
                            "beginner" => "8-10",
                            "intermediate" => "10-12",
                            _ => "12-15"
                        },
                        Rest = experience switch
                        {
                            "beginner" => "60-90 sn",
                            "intermediate" => "45-60 sn",
                            _ => "30-45 sn"
                        },
                        Duration = (int)Math.Round(exercise.Duration * durationMultiplier),
                        Score = Math.Round(score * 100, 1)
                    });

                    usedIndices.Add(index);
                    count++;
                }

                sessions.Add(sessionObj);
            }

            // Veritabanına kaydet
            var fitnessProgramEntity = new FitnessProgramEntity
            {
                UserPreferenceId = userPreference.Id,
                Goal = goal,
                Experience = experience,
                Equipment = equipment,
                WeeklyDays = weeklyDays,
                SelectedDays = string.Join(",", selectedDays),
                SessionsPerWeek = sessionsPerWeek,
                ExercisesPerSession = exercisesPerSession,
                TopScore = Math.Round(rankings[0].score * 100, 1),
                CreatedAt = DateTime.Now
            };

            // Sessions ve Exercises ekle
            foreach (var session in sessions)
            {
                var sessionEntity = new SessionEntity
                {
                    SessionNumber = session.SessionNumber,
                    DayName = session.DayName,
                    Exercises = session.Exercises.Select(ex => new ProgramExerciseEntity
                    {
                        Name = ex.Name,
                        Sets = ex.Sets,
                        Reps = ex.Reps,
                        Rest = ex.Rest,
                        Duration = ex.Duration,
                        Score = ex.Score
                    }).ToList()
                };
                fitnessProgramEntity.Sessions.Add(sessionEntity);
            }

            _context.FitnessPrograms.Add(fitnessProgramEntity);
            await _context.SaveChangesAsync();

            return fitnessProgramEntity;
        }

        /// <summary>
        /// Kullanıcı tercihlerine göre fitness programı oluşturur (DTO döndürür)
        /// </summary>
        public FitnessProgram GenerateProgram(UserPreferences preferences)
        {
            var desiredDays = (int)Math.Round(preferences.WeeklyDays);
            var selectedDaysInput = NormalizeSelectedDays(preferences.SelectedDays, desiredDays);

            var userPreference = new UserPreference
            {
                Goal = preferences.Goal,
                Experience = preferences.Experience,
                Equipment = preferences.Equipment,
                WeeklyDays = preferences.WeeklyDays,
                SelectedDays = string.Join(",", selectedDaysInput),
                Constraints = preferences.Constraints,
                CreatedAt = DateTime.Now
            };

            string goal = userPreference.Goal;
            string experience = userPreference.Experience;
            string equipment = userPreference.Equipment;
            double weeklyDays = Math.Max(1, userPreference.WeeklyDays);
            var selectedDays = selectedDaysInput;
            string constraints = (userPreference.Constraints ?? "").ToLower();

            // Get exercises for the goal
            List<Exercise> exercises = _exerciseDatabase.GetValueOrDefault(goal, _exerciseDatabase["general"]);

            // Filter exercises based on constraints
            if (constraints.Contains("sırt") || constraints.Contains("bel"))
            {
                exercises = exercises.Where(e => !e.Name.ToLower().Contains("deadlift")).ToList();
            }
            if (constraints.Contains("diz") || constraints.Contains("knee"))
            {
                exercises = exercises.Where(e => 
                    !e.Name.ToLower().Contains("squat") && 
                    !e.Name.ToLower().Contains("lunge")).ToList();
            }

            // Build decision matrix for TOPSIS
            double[][] decisionMatrix = new double[exercises.Count][];
            var (intensityMult, difficultyMult, durationMult) = _experienceMultipliers[experience];

            int sessionsPerWeek = selectedDays.Count;
            double availableMinutesPerSession = Math.Max(30, (weeklyDays * 60) / sessionsPerWeek);

            for (int i = 0; i < exercises.Count; i++)
            {
                Exercise exercise = exercises[i];
                double adjustedIntensity = exercise.Intensity * intensityMult;
                double adjustedDifficulty = exercise.Difficulty * difficultyMult;
                double adjustedDuration = exercise.Duration * durationMult;
                double equipmentScore = GetEquipmentScore(equipment, exercise);

                // Calculate duration match
                double durationMatch = 10 - Math.Abs(adjustedDuration - availableMinutesPerSession) / 10;

                decisionMatrix[i] = new double[]
                {
                    adjustedIntensity,
                    exercise.Calories,
                    equipmentScore,
                    10 - adjustedDifficulty,
                    Math.Max(0, durationMatch)
                };
            }

            // Weights for criteria
            double[] weights = goal switch
            {
                "weight_loss" => new double[] { 0.2, 0.4, 0.1, 0.1, 0.2 },
                "muscle_gain" => new double[] { 0.3, 0.2, 0.2, 0.2, 0.1 },
                "endurance" => new double[] { 0.2, 0.2, 0.1, 0.2, 0.3 },
                "strength" => new double[] { 0.4, 0.1, 0.2, 0.2, 0.1 },
                _ => new double[] { 0.25, 0.25, 0.15, 0.15, 0.2 }
            };

            bool[] isBeneficial = new bool[] { true, true, true, true, true };

            // Run TOPSIS
            double[] scores = _topsisService.Solve(decisionMatrix, weights, isBeneficial);
            var rankings = _topsisService.RankAlternatives(scores);

            // Select top exercises for the program
            int exercisesPerSession = experience switch
            {
                "beginner" => 4,
                "intermediate" => 5,
                _ => 6
            };

            List<Session> sessions = new();
            HashSet<int> usedIndices = new();

            for (int session = 0; session < sessionsPerWeek; session++)
            {
                Session sessionObj = new() { SessionNumber = session + 1, DayName = selectedDays[session] };
                int count = 0;

                foreach (var (index, score) in rankings)
                {
                    if (count >= exercisesPerSession) break;
                    if (usedIndices.Contains(index)) continue;

                    Exercise exercise = exercises[index];
                    var (_, _, durationMultiplier) = _experienceMultipliers[experience];

                    sessionObj.Exercises.Add(new ProgramExercise
                    {
                        Name = exercise.Name,
                        Sets = experience switch
                        {
                            "beginner" => 3,
                            "intermediate" => 4,
                            _ => 5
                        },
                        Reps = experience switch
                        {
                            "beginner" => "8-10",
                            "intermediate" => "10-12",
                            _ => "12-15"
                        },
                        Rest = experience switch
                        {
                            "beginner" => "60-90 sn",
                            "intermediate" => "45-60 sn",
                            _ => "30-45 sn"
                        },
                        Duration = (int)Math.Round(exercise.Duration * durationMultiplier),
                        Score = Math.Round(score * 100, 1)
                    });

                    usedIndices.Add(index);
                    count++;
                }

                sessions.Add(sessionObj);
            }

            return new FitnessProgram
            {
                Goal = goal,
                Experience = experience,
                Equipment = equipment,
                WeeklyDays = weeklyDays,
                SessionsPerWeek = sessionsPerWeek,
                ExercisesPerSession = exercisesPerSession,
                Sessions = sessions,
                SelectedDays = selectedDays,
                TopScore = Math.Round(rankings[0].score * 100, 1)
            };
        }

        private static List<string> NormalizeSelectedDays(IEnumerable<string>? selectedDays, int desiredCount)
        {
            var normalized = (selectedDays ?? Enumerable.Empty<string>())
                .Select(NormalizeDayName)
                .Where(d => !string.IsNullOrWhiteSpace(d))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(d => Array.IndexOf(WeekDays, d) switch
                {
                    -1 => int.MaxValue,
                    var idx => idx
                })
                .ToList();

            desiredCount = Math.Clamp(desiredCount, 1, WeekDays.Length);

            if (normalized.Count < desiredCount)
            {
                foreach (var day in WeekDays)
                {
                    if (normalized.Count >= desiredCount) break;
                    if (!normalized.Any(d => d.Equals(day, StringComparison.OrdinalIgnoreCase)))
                    {
                        normalized.Add(day);
                    }
                }
            }
            else if (normalized.Count > desiredCount)
            {
                normalized = normalized.Take(desiredCount).ToList();
            }

            return normalized;
        }

        private static IEnumerable<string> ParseCsv(string? csv)
        {
            return string.IsNullOrWhiteSpace(csv)
                ? Enumerable.Empty<string>()
                : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }

        private static string NormalizeDayName(string? day)
        {
            if (string.IsNullOrWhiteSpace(day))
            {
                return string.Empty;
            }

            var trimmed = day.Trim();
            var match = WeekDays.FirstOrDefault(d => d.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
            return match ?? char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();
        }
    }
}

