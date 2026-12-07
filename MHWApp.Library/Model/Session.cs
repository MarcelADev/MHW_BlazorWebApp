namespace MHWApp.Library.Model
{
    public class Session
    {
        public required int Id { get; set; }

        public required string Name { get; set; }

        public DateTime? Date { get; set; }

        public int? MaxDays { get; set; }

        public int DayCount { get; set; } = 0;

        public ICollection<Hunter> Hunters { get; set; } = [];
    }
}
