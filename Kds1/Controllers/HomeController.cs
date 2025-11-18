using Kds1.Models;
using Kds1.Services;
using Kds1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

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
            return View(new UserPreferences { WeeklyHours = 5 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateProgram(UserPreferences model)
        {
            if (!ModelState.IsValid)
            {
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
                    WeeklyHours = model.WeeklyHours,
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
                    WeeklyHours = program.WeeklyHours,
                    SessionsPerWeek = program.SessionsPerWeek,
                    ExercisesPerSession = program.ExercisesPerSession,
                    TopScore = program.TopScore,
                    Sessions = program.Sessions.Select(s => new Session
                    {
                        SessionNumber = s.SessionNumber,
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

                return View("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Program oluşturulurken hata oluştu");
                ModelState.AddModelError("", "Program oluşturulurken bir hata oluştu: " + ex.Message);
                return View("Index", model);
            }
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
