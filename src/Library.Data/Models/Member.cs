using System;

namespace Library.Data.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public decimal OutstandingFines { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
