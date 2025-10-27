using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks; // Для Task и async

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // Используем ApplicationDbContext

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // --- Главная страница ---
        public IActionResult Index()
        {
            return View();
        }

        // --- Комнаты ---
        public IActionResult Rooms()
        {
            var model = new RoomsViewModel
            {
                Rooms = new List<Room>
                {
                    new Room {
                        Title = "Премиум-люкс",
                        ShortDescription = "Просторный номер с видом на океан.",
                        PriceDisplay = "$350 / ночь",
                        ImageUrl = "room-1.jpg",
                        Features = new List<string> { "2 Кровати", "Бесплатный Wi-Fi", "Завтрак включен" }
                    },
                    new Room {
                        Title = "Семейный номер",
                        ShortDescription = "Комфорт для всей семьи.",
                        PriceDisplay = "$250 / ночь",
                        ImageUrl = "room-2.jpg",
                        Features = new List<string> { "3 Кровати", "Бесплатный Wi-Fi", "Кондиционер" }
                    }
                }
            };
            return View(model);
        }

        // --- О нас ---
        public IActionResult AboutUs()
        {
            var model = new AboutUsViewModel
            {
                MainDescription = "Наш отель 'Sona' предлагает роскошный отдых и персонализированный сервис.",
                Benefits = new List<ServiceBenefit>
                {
                    new ServiceBenefit { Title = "Лучшие цены", IconClass = "flaticon-036-parking", Description = "Гарантируем лучшую цену." },
                    new ServiceBenefit { Title = "Чистые номера", IconClass = "flaticon-033-dinner", Description = "Ежедневная уборка включена." },
                    new ServiceBenefit { Title = "Бассейн", IconClass = "flaticon-026-bed", Description = "Круглосуточный доступ к бассейну." },
                    new ServiceBenefit { Title = "Ресторан", IconClass = "flaticon-044-calendar", Description = "Изысканная кухня." }
                }
            };
            return View(model);
        }

        // --- Услуги ---
        public IActionResult Services()
        {
            var model = new ServicesViewModel
            {
                Services = new List<ServiceBenefit>
                {
                    new ServiceBenefit { Title = "Трансфер", IconClass = "flaticon-040-bell", Description = "Встреча в аэропорту." },
                    new ServiceBenefit { Title = "Парковка", IconClass = "flaticon-036-parking", Description = "Бесплатная парковка для гостей." },
                    new ServiceBenefit { Title = "Wi-Fi", IconClass = "flaticon-033-dinner", Description = "Высокоскоростной интернет." },
                    new ServiceBenefit { Title = "Ресторан", IconClass = "flaticon-026-bed", Description = "Круглосуточный ресторан." }
                }
            };
            return View(model);
        }

        // --- Контакты (GET) ---
        [HttpGet]
        public IActionResult Contact()
        {
            // Передаем пустую ViewModel для заполнения формы
            return View(new ContactFormViewModel());
        }

        // --- Контакты (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        // ИСПОЛЬЗУЕМ ViewModel для привязки модели, чтобы избежать конфликтов
        public async Task<IActionResult> Contact(ContactFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Создаем модель БД из ViewModel
                    var message = new ContactMessage
                    {
                        Name = model.Name,
                        Email = model.Email,
                        Subject = model.Subject,
                        Message = model.Message, // Маппинг Content из ViewModel в Message модели БД
                        SubmissionDate = DateTime.Now
                    };

                    _context.ContactMessages.Add(message);
                    await _context.SaveChangesAsync();

                    // Сообщение об успехе и редирект на чистую форму
                    TempData["SuccessMessage"] = "Ваше сообщение успешно отправлено!";
                    return RedirectToAction(nameof(Contact));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при сохранении контактного сообщения.");
                    ModelState.AddModelError("", "Произошла ошибка при отправке сообщения. Попробуйте снова.");
                }
            }
            // Если модель недействительна или произошла ошибка
            return View(model);
        }

        // --- Новости (Блог) ---
        public IActionResult News()
        {
            var model = new NewsViewModel
            {
                // Загружаем данные из базы данных
                Posts = _context.NewsPosts.ToList()
            };
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
