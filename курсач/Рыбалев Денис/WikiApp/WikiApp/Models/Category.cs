using System;

namespace WikiApp.Models
{
    /// <summary>
    /// Модель категории статей
    /// </summary>
    public class Category
    {
        public int CategoryID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public Category()
        {
            CreatedDate = DateTime.Now;
        }
    }
}