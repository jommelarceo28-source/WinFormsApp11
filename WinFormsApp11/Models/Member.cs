namespace WinFormsApp11.Models
{
    public enum MemberType
    {
        Student,
        Regular
    }

    public enum MemberChoice
    {
        Daily,
        Monthly,
        Yearly
    }

    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public MemberType MemberType { get; set; }
        public MemberChoice MemberChoice { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public Member()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
            JoinDate = DateTime.Now;
            CalculateExpirationDate();
        }

        public void CalculateExpirationDate()
        {
            ExpirationDate = MemberChoice switch
            {
                MemberChoice.Daily => JoinDate.AddDays(1),
                MemberChoice.Monthly => JoinDate.AddMonths(1),
                MemberChoice.Yearly => JoinDate.AddYears(1),
                _ => JoinDate.AddMonths(1)
            };
        }

        public bool IsExpired => DateTime.Now > ExpirationDate;
        public bool NeedsRenewal => (ExpirationDate - DateTime.Now).TotalDays <= 7 && !IsExpired;
    }
}
