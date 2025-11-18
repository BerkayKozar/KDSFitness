using Kds1.Models;
using Kds1.Services;
using Kds1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace Kds1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FitnessProgramService _fitnessService;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            FitnessProgramService fitnessService,
            ApplicationDbContext context)
        {
            _logger = logger;
            _fitnessService = fitnessService;
            _context = context;
        }

        public IActionResult Index()
        {
            return View(new UserPreferences { WeeklyDays = 4, SelectedDays = new List<string>() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateProgram(UserPreferences model)
        {
            model.SelectedDays ??= new List<string>();
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            int desiredDays = (int)Math.Round(model.WeeklyDays);
            if (model.SelectedDays.Count != desiredDays)
            {
                ModelState.AddModelError("SelectedDays", $"Lütfen tam olarak {desiredDays} gün seçin.");
                return View("Index", model);
            }

            try
            {
                // Kullanıcı tercihlerini veritabanına kaydet
                var userPreference = new UserPreference
                {
                    Goal = model.Goal,
                    Experience = model.Experience,
                    Equipment = model.Equipment,
                    WeeklyDays = model.WeeklyDays,
                    SelectedDays = string.Join(",", model.SelectedDays),
                    Constraints = model.Constraints,
                    CreatedAt = DateTime.Now
                };

                _context.UserPreferences.Add(userPreference);
                await _context.SaveChangesAsync();

                // Program oluştur ve veritabanına kaydet
                var program = await _fitnessService.GenerateProgramAsync(userPreference);

                // Programı view'a gönder
                var programDto = new FitnessProgram
                {
                    Goal = program.Goal,
                    Experience = program.Experience,
                    Equipment = program.Equipment,
                    WeeklyDays = program.WeeklyDays,
                    SelectedDays = SplitDays(program.SelectedDays),
                    SessionsPerWeek = program.SessionsPerWeek,
                    ExercisesPerSession = program.ExercisesPerSession,
                    TopScore = program.TopScore,
                    Sessions = program.Sessions.Select(s => new Session
                    {
                        SessionNumber = s.SessionNumber,
                        DayName = s.DayName,
                        Exercises = s.Exercises.Select(e => new ProgramExercise
                        {
                            Name = e.Name,
                            Sets = e.Sets,
                            Reps = e.Reps,
                            Rest = e.Rest,
                            Duration = e.Duration,
                            Score = e.Score
                        }).ToList()
                    }).ToList()
                };

                ViewBag.Program = programDto;
                ViewBag.Success = true;

                _logger.LogInformation(
                    "Fitness programı oluşturuldu: ProgramId={ProgramId}, Hedef={Goal}",
                    program.Id, program.Goal);

                var nextModel = new UserPreferences
                {
                    Goal = model.Goal,
                    Equipment = model.Equipment,
                    Constraints = model.Constraints,
                    WeeklyDays = model.WeeklyDays,
                    SelectedDays = new List<string>(model.SelectedDays)
                };

                return View("Index", nextModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Program oluşturulurken hata oluştu");
                ModelState.AddModelError("", "Program oluşturulurken bir hata oluştu: " + ex.Message);
                return View("Index", model);
            }
        }

        private static List<string> SplitDays(string? csv)
        {
            return string.IsNullOrWhiteSpace(csv)
                ? new List<string>()
                : csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(d => d.Trim())
                     .Where(d => !string.IsNullOrWhiteSpace(d))
                     .ToList();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
