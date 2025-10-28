// UserController.cs - COMPLETE FILE WITH NEW CHANGE PASSWORD METHOD

using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Holoul.Areas.Identity.Data;
using Holoul.Hubs;
using Holoul.Models;
using Holoul.services;
using Holoul.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Holoul.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        private readonly EDbContext _context;
        private readonly UserManager<HoloulUser> _userManager;
        private readonly SignInManager<HoloulUser> _signInManager; // ADDED THIS DEPENDENCY
        private readonly GeminiService _geminiService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<UserController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHubContext<SolutionHub> _hubContext;
        private readonly string _youTubeApiKey;

        // CONSTRUCTOR UPDATED to include SignInManager
        public UserController(
            EDbContext context,
            UserManager<HoloulUser> userManager,
            SignInManager<HoloulUser> signInManager, // ADDED THIS PARAMETER
            GeminiService geminiService,
            IWebHostEnvironment environment,
            ILogger<UserController> logger,
            IConfiguration conf,
            IHttpClientFactory httpClientFactory,
            IHubContext<SolutionHub> hubContext)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager; // ASSIGNED THE SERVICE
            _geminiService = geminiService;
            _environment = environment;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _hubContext = hubContext;
            _youTubeApiKey = conf.GetValue<string>("YOUTUBE_API_KEY");
        }

        // --- All your other actions remain unchanged ---
        #region Existing Actions (No Changes Needed)

        public async Task<IActionResult> Solutions(string categoryId, string promot)
        {
            IQueryable<Aisolution> solutionsQuery = _context.Aisolutions
                .Where(s => s.IsSolve == true && s.IsAccept == true)
                .Include(s => s.AisolutionImages.Take(1))
                .Include(s => s.Catigory)
                .OrderByDescending(s => s.Date);

            // Apply filters
            if (!string.IsNullOrEmpty(categoryId))
            {
                int? parsedCategoryId = int.TryParse(categoryId, out int id) ? id : (int?)null;
                solutionsQuery = solutionsQuery.Where(s => s.CatigoryId == parsedCategoryId);
                ViewBag.SelectedCategoryId = categoryId;
            }

            if (!string.IsNullOrEmpty(promot))
            {
                solutionsQuery = solutionsQuery.Where(s => s.Promot.Contains(promot));
                ViewBag.SelectedPromot = promot;
            }

            // Get initial solutions
            var initialSolutions = await solutionsQuery.Take(3).ToListAsync();

            // Populate ViewBag for Categories
            ViewBag.Categories = await _context.Categorys.ToListAsync();

            return View(initialSolutions);
        }

        public async Task<IActionResult> LoadSolutions(int skip = 3, int take = 3, string categoryId = null, string promotSearch = null)
        {
            IQueryable<Aisolution> solutionsQuery = _context.Aisolutions
                .Where(s => s.IsSolve == true && s.IsAccept == true)
                .Include(s => s.AisolutionImages.Take(1))
                .Include(s => s.Catigory)
                .OrderByDescending(s => s.Date);

            // Apply filters
            if (!string.IsNullOrEmpty(categoryId))
            {
                int? parsedCategoryId = int.TryParse(categoryId, out int id) ? id : (int?)null;
                solutionsQuery = solutionsQuery.Where(s => s.CatigoryId == parsedCategoryId);
            }

            if (!string.IsNullOrEmpty(promotSearch))
            {
                solutionsQuery = solutionsQuery.Where(s => s.Promot.Contains(promotSearch));
            }

            var solutions = await solutionsQuery.Skip(skip).Take(take).ToListAsync();

            if (solutions == null || !solutions.Any())
            {
                return Content("");
            }

            return PartialView("_SolutionCardPartial", solutions);
        }


        public async Task<IActionResult> SolutionDetails(int id)
        {
            var solution = await _context.Aisolutions
                .Include(s => s.AisolutionImages)
                .Include(s => s.Catigory)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsSolve == true && s.IsAccept == true);

            if (solution == null)
            {
                return NotFound();
            }

            return View(solution);
        }


        public IActionResult solutionfortheproblem()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> solutionfortheproblem([FromForm] ProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");
            string prompt = $"اجب عن هذا السؤال: {model.ProblemDescription}";
            try
            {
                foreach (var part in await _geminiService.GenerateTextAsync(prompt, model.ProblemImage, "General"))
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveSolutionPart", part);
                }
                await _hubContext.Clients.All.SendAsync("CompleteSolution");
            }
            catch (Exception ex)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveSolutionPart", $"خطأ: {ex.Message}");
            }
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateSolution(int solutionId, bool isSolved)
        {
            try
            {
                var solution = await _context.Aisolutions.FindAsync(solutionId);
                if (solution == null)
                {
                    return Json(new { success = false, message = "الحل غير موجود" });
                }
                solution.IsSolve = isSolved;
                _context.Aisolutions.Update(solution);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"تم تقييم الحل {solutionId} كـ {(isSolved ? "مفيد" : "غير مفيد")}");
                return Json(new { success = true, message = "تم حفظ التقييم بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطأ أثناء تقييم الحل {solutionId}");
                return Json(new { success = false, message = "حدث خطأ أثناء حفظ التقييم" });
            }
        }

        [HttpGet]
        public IActionResult submitaproblem(string category)
        {
            var model = new ProblemViewModel
            {
                Category = category ?? "General Problem"
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> submitaproblem(ProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                model.AiSolution = await _geminiService.GenerateTextAsync(model.ProblemDescription, model.ProblemImage, model.Category);

                // محاولة جلب رابط يوتيوب
                try
                {
                    model.YouTubeLink = await GetFirstYoutubeLinkAsync(model.ProblemDescription);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "فشل في جلب رابط يوتيوب.");
                }

                var firstText = model.AiSolution.FirstOrDefault(x => x.Type == "text")?.Content;
                if (firstText != null && (firstText.StartsWith("HTTP Error") || firstText.StartsWith("Parsing Error")))
                {
                    ModelState.AddModelError("", "فشل في جلب الحل من خدمة Gemini: " + firstText);
                    return View(model);
                }

                // تجهيز الخطوات
                var solutionSteps = new List<SolutionStepViewModel>();
                SolutionStepViewModel? currentStep = null;

                foreach (var item in model.AiSolution)
                {
                    if (item.Type == "text")
                    {
                        currentStep = new SolutionStepViewModel
                        {
                            Text = item.Content
                        };
                        solutionSteps.Add(currentStep);
                    }
                    else if (item.Type == "image" && currentStep != null)
                    {
                        currentStep.ImageBase64 = item.Content;
                    }
                }

                model.SolutionSteps = solutionSteps;

                var fullText = string.Join("\n\n", solutionSteps.Select(s => s.Text));

                // حفظ الصور كملفات فعلية
                var images = new List<AisolutionImage>();
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "solutions");
                Directory.CreateDirectory(uploadsFolder); // يتأكد أن المجلد موجود

                foreach (var step in solutionSteps)
                {
                    if (!string.IsNullOrEmpty(step.ImageBase64))
                    {
                        try
                        {
                            string base64Data = step.ImageBase64;

                            // استخراج النوع إن وجد
                            string extension = ".jpg";
                            if (base64Data.StartsWith("data:image/"))
                            {
                                var mimeType = base64Data.Substring(5, base64Data.IndexOf(';') - 5);
                                extension = mimeType switch
                                {
                                    "png" => ".png",
                                    "gif" => ".gif",
                                    _ => ".jpg"
                                };
                                base64Data = base64Data.Substring(base64Data.IndexOf(",") + 1);
                            }

                            byte[] imageBytes = Convert.FromBase64String(base64Data);
                            string fileName = Guid.NewGuid().ToString() + extension;
                            string filePath = Path.Combine(uploadsFolder, fileName);

                            await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

                            images.Add(new AisolutionImage
                            {
                                ImageBase64 = Path.Combine("uploads", "solutions", fileName).Replace("\\", "/")
                            });
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "فشل في حفظ صورة خطوة.");
                        }
                    }
                }

                // إنشاء كائن الحل
                var aiSolution = new Aisolution
                {
                    Promot = model.ProblemDescription,
                    Text = fullText,
                    YouTubeVideoUrl = model.YouTubeLink,
                    IsSolve = null,
                    IsAccept = false,
                    CatigoryId = model.CategoryId,
                    Date = DateOnly.FromDateTime(DateTime.Now),
                    AisolutionImages = images
                };

                _context.Aisolutions.Add(aiSolution);
                await _context.SaveChangesAsync();
                model.SolutionId = aiSolution.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء الاتصال بخدمة Gemini.");
                ModelState.AddModelError("", "حدث خطأ أثناء الاتصال بخدمة الذكاء الاصطناعي.");
                return View(model);
            }

            return View("solutionfortheproblem", model);
        }




        public IActionResult MyReport() { return View(); }
        public async Task<IActionResult> index() { var userEmail = HttpContext.Session.GetString("UserEmail"); ViewBag.Email = userEmail; var categories = await _context.Categorys.ToListAsync(); var usersCount = await _context.Users.CountAsync(); var categoriesCount = await _context.Categorys.CountAsync(); var viewModel = new HomeViewModel { Categories = categories, UsersCount = usersCount, CategoriesCount = categoriesCount }; return View(viewModel); }
        public async Task<IActionResult> categories() { var allCategories = await _context.Categorys.ToListAsync(); return View(allCategories); }
        public IActionResult contact() { return View(); }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult contact(FeedBack feedback) { if (ModelState.IsValid) { try { _context.FeedBacks.Add(feedback); _context.SaveChanges(); ViewBag.SuccessMessage = "Thank you for your feedback! we will answer it soon <3"; ModelState.Clear(); return View(new FeedBack()); } catch (Exception ex) { _logger.LogError(ex, "Error saving feedback."); ViewBag.Errormsg = "Something went wrong!"; } } return View(feedback); }
        public async Task<IActionResult> MyReports() { var user = await _userManager.GetUserAsync(User); if (user == null) return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'."); var feedbacks = await _context.FeedBacks.Where(f => f.Email == user.Email).OrderByDescending(f => f.CreatedAt).ToListAsync(); return View(feedbacks); }
        private async Task<string?> GetFirstYoutubeLinkAsync(string query) { var client = _httpClientFactory.CreateClient(); var requestUrl = $"https://www.googleapis.com/youtube/v3/search?part=snippet&type=video&maxResults=1&q={Uri.EscapeDataString(query)}&key={_youTubeApiKey}"; var response = await client.GetAsync(requestUrl); response.EnsureSuccessStatusCode(); dynamic json = JsonConvert.DeserializeObject(await response.Content.ReadAsStringAsync()); if (json.items != null && json.items.Count > 0) { string videoId = json.items[0].id.videoId; return $"https://www.youtube.com/watch?v={videoId}"; } return null; }

        #endregion

        #region Profile Actions

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var model = new ProfileViewModel();
            await PrepareProfileViewModel(model, user);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            if (!ModelState.IsValid)
            {
                await PrepareProfileViewModel(model, user);
                return View(model);
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Your personal information has been updated.";
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await PrepareProfileViewModel(model, user);
            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            // نعرض صفحة فارغة جاهزة لإدخال البيانات
            var model = new ProfileViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            // التحقق من أن الحقول ليست فارغة
            if (string.IsNullOrEmpty(model.OldPassword) || string.IsNullOrEmpty(model.NewPassword) || string.IsNullOrEmpty(model.ConfirmPassword))
            {
                ModelState.AddModelError(string.Empty, "All password fields are required.");
                // إذا كان هناك خطأ، أعد عرض نفس الصفحة مع رسالة الخطأ
                return View(model);
            }

            // التحقق من تطابق كلمة المرور الجديدة وتأكيدها
            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "The new password and confirmation password do not match.");
                // إذا كان هناك خطأ، أعد عرض نفس الصفحة مع رسالة الخطأ
                return View(model);
            }

            var changePasswordResult = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                foreach (var error in changePasswordResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                // إذا كان هناك خطأ من Identity، أعد عرض نفس الصفحة مع رسائل الخطأ
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            _logger.LogInformation("User changed their password successfully.");
            TempData["SuccessMessage"] = "Your password has been changed successfully.";

            // عند النجاح، أعد توجيه المستخدم إلى صفحة البروفايل الرئيسية
            return RedirectToAction("Profile");
        }

        // Helper method to populate the view model to avoid duplicating code.
        private async Task PrepareProfileViewModel(ProfileViewModel model, HoloulUser user)
        {
            model.FirstName = user.FirstName;
            model.LastName = user.LastName;
            model.Email = user.Email;
            model.Feedbacks = await _context.FeedBacks
                .Where(f => f.Email == user.Email)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        #endregion
    }
}