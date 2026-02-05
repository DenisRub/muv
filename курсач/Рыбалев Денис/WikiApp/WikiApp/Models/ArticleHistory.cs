using System;

namespace WikiApp.Models
{
    /// <summary>
    /// Модель истории изменений статьи
    /// </summary>
    public class ArticleHistory
    {
        public int HistoryID { get; set; }
        public int ArticleID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int Version { get; set; }
        public string ChangeDescription { get; set; }
        public string ModifiedByName { get; set; } // Для отображения
    }
}