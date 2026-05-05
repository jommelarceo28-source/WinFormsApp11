namespace WinFormsApp11.Models
{
    public class Owner
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public DateTime CreatedAt { get; set; }

        public Owner()
        {
            CreatedAt = DateTime.Now;
        }
    }
}
