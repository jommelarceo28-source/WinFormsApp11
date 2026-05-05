namespace WinFormsApp11.Models
{
    public class Staff
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public Staff()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
        }
    }
}
