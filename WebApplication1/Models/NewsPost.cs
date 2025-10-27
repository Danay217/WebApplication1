    using System;
    using System.ComponentModel.DataAnnotations;

    namespace WebApplication1.Models
    {
        // Модель для хранения новостных постов в базе данных
        public class NewsPost
        {
            public int Id { get; set; }

            // Добавляем required, чтобы устранить предупреждение CS8610
            [Required(ErrorMessage = "Заголовок обязателен.")]
            public required string Title { get; set; }

            // Добавляем required, чтобы устранить предупреждение CS8610
            [Required(ErrorMessage = "Краткое описание обязательно.")]
            public required string Description { get; set; }

            // Добавляем required, чтобы устранить предупреждение CS8610
            public required string Content { get; set; }

            // Добавляем required, чтобы устранить предупреждение CS8610
            public required string Author { get; set; }

            public required string ImageUrl { get; set; }

            public DateTime PublishDate { get; set; } = DateTime.Now;
        }
    }
