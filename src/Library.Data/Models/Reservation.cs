using System;

namespace Library.Data.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime ReservedAt { get; set; }
        public bool Fulfilled { get; set; }
    }
}
