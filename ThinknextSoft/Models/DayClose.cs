namespace ThinknextSoft.Models
{
    public class DayClose
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }

        public bool IsClosed { get; set; }

        public decimal OpeningCash { get; set; }
        public decimal OpeningBank { get; set; }

        public decimal ClosingCash { get; set; }
        public decimal ClosingBank { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? ClosedAt { get; set; }
        public string? UserID { get; set; }
    }
}
