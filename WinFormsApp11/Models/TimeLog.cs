namespace WinFormsApp11.Models
{
    public class TimeLog
    {
        public int Id { get; set; }
        public int StaffId { get; set; }
        public Staff Staff { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }
        public DateTime LogDate { get; set; }

        public TimeLog()
        {
            LogDate = DateTime.Now;
        }

        public TimeSpan? GetDuration()
        {
            if (TimeOut.HasValue)
                return TimeOut.Value - TimeIn;
            return null;
        }
    }
}
