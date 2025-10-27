using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

// Пространство имен для всех моделей и ViewModel
namespace WebApplication1.Models
{
    // ===============================================
    // МОДЕЛИ БАЗЫ ДАННЫХ (для ApplicationDbContext)
    // ===============================================

    // Модель для сохранения сообщений из формы контактов
    public class ContactMessage
    {
        public int Id { get; set; }

        // Добавлен атрибут AllowNull, чтобы избежать предупреждения CS8618
        [AllowNull]
        public string Name { get; set; }

        [EmailAddress]
        [AllowNull]
        public string Email { get; set; }

        // ДОБАВЛЕНО: Номер телефона
        [Phone]
        [AllowNull]
        public string Phone { get; set; }

        [AllowNull]
        public string Subject { get; set; }

        // В контроллере используется .Message
        [AllowNull]
        public string Message { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.Now;
    }

    // Модель для поста в блоге/новостях
    
    // ===============================================
    // ВСПОМОГАТЕЛЬНЫЕ МОДЕЛИ
    // ===============================================

    // Общая модель для отображения преимущества/услуги
    public class ServiceBenefit
    {
        [AllowNull]
        public string IconClass { get; set; } // Например, flaticon-036-parking

        [Required]
        [AllowNull]
        public string Title { get; set; }

        [AllowNull]
        public string Description { get; set; }
    }

    // Модель для комнаты
    public class Room
    {
        [Required]
        [AllowNull]
        public string Title { get; set; }

        [AllowNull]
        public string ShortDescription { get; set; }

        [AllowNull]
        public string PriceDisplay { get; set; } // Например, "$350 / ночь"

        [AllowNull]
        public string ImageUrl { get; set; }

        public List<string> Features { get; set; } = new List<string>(); // Список удобств
    }

    // Модель для отдельного отзыва
    public class ReviewDetail
    {
        [AllowNull]
        public string ClientName { get; set; }

        [AllowNull]
        public string ClientCity { get; set; }

        [AllowNull]
        public string ReviewText { get; set; }

        public int Rating { get; set; } // От 1 до 5

        [AllowNull]
        public string ClientAvatarUrl { get; set; }
    }

    // Модель для отдельной особенности/свойства отеля
    public class PropertyFeature
    {
        [AllowNull]
        public string Title { get; set; }

        [AllowNull]
        public string Description { get; set; }

        [AllowNull]
        public string IconClass { get; set; }
    }


    // ===============================================
    // VIEW MODELS (для передачи данных в View)
    // ===============================================

    // ViewModel для страницы "Комнаты"
    public class RoomsViewModel
    {
        [AllowNull]
        public string BreadcrumbTitle { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();

        // Элементы формы бронирования (для боковой панели)
        [AllowNull]
        public string CheckinPlaceholder { get; set; } = "Дата заезда";

        [AllowNull]
        public string CheckoutPlaceholder { get; set; } = "Дата выезда";
    }

    // ViewModel для страницы "О нас"
    public class AboutUsViewModel
    {
        public string? BreadcrumbTitle { get; set; } = "О Нас";

        // блок сверху
        public string? MainHeading { get; set; } = "О нашем отеле";
        public string? MainDescription { get; set; }

        public List<ServiceBenefit> Benefits { get; set; } = new();

        // нижняя видео-секция
        public string? VideoSectionHeading { get; set; } = "Видео об отеле";
        public string? VideoSectionDescription { get; set; }
        public string? VideoUrl { get; set; } = "#";
    }

    // ViewModel для страницы "Услуги"
    public class ServicesViewModel
    {
        [AllowNull]
        public string BreadcrumbTitle { get; set; } = "Наши Услуги";

        // Устраняет ошибку CS0117, которая была в HomeContoller.cs
        public List<ServiceBenefit> Services { get; set; } = new List<ServiceBenefit>();
    }

    // ViewModel для страницы "Отзывы"
    public class ReviewsViewModel
    {
        [AllowNull]
        public string BreadcrumbTitle { get; set; } = "Отзывы Гостей";

        public List<ReviewDetail> Reviews { get; set; } = new List<ReviewDetail>();
    }

    // ViewModel для страницы "Свойства Отеля"
    public class PropertiesViewModel
    {
        [AllowNull]
        public string BreadcrumbTitle { get; set; } = "Свойства Отеля";

        public List<PropertyFeature> Features { get; set; } = new List<PropertyFeature>();
    }

    // ViewModel для формы контактов (используется в Contact POST/GET)
    // Отдельная модель для привязки формы (лучше, чем использовать модель БД)
    public class ContactFormViewModel
    {
        [Required(ErrorMessage = "Требуется Имя")]
        [AllowNull]
        public string Name { get; set; }

        [Required(ErrorMessage = "Требуется Email")]
        [EmailAddress(ErrorMessage = "Неверный формат Email")]
        [AllowNull]
        public string Email { get; set; }

        // ДОБАВЛЕНО: Номер телефона с валидацией
        [Required(ErrorMessage = "Требуется Номер Телефона")]
        [Phone(ErrorMessage = "Неверный формат Номера Телефона")]
        [AllowNull]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Требуется Тема")]
        [AllowNull]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Требуется Сообщение")]
        [AllowNull]
        public string Message { get; set; } // В HomeContoller.cs используется как model.Message
    }

    // ViewModel для страницы "Новости"
    public class NewsViewModel
    {
        [AllowNull]
        public string BreadcrumbTitle { get; set; } = "Новости и Блог";

        public List<NewsPost> Posts { get; set; } = new List<NewsPost>();
    }

    // Стандартная ViewModel ошибки
    public class ErrorViewModel
    {
        [AllowNull]
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
