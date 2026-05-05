using System;

namespace Library.Data.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int TotalCopies { get; set; }
        public int CopiesAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
