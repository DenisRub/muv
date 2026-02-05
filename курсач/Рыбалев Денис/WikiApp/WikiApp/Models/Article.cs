using System;
using System.Collections.Generic;

namespace WikiApp.Models
{
    public class Article
    {
        public int ArticleID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int CategoryID { get; set; }
        public int AuthorID { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsPublished { get; set; }
        public int Version { get; set; }

        // Дополнительные поля для отображения
        public string CategoryName { get; set; }
        public string AuthorName { get; set; }
        public List<string> Tags { get; set; } = new List<string>();

        // Новое свойство для идентификации владельца
        public int CreatedByUserID { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public Article()
        {
            CreatedDate = DateTime.Now;
            ModifiedDate = DateTime.Now;
            IsPublished = true;
            Version = 1;
        }
    }
}