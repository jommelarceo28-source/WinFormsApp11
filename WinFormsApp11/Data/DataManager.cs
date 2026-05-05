using WinFormsApp11.Models;
using System.Text.Json;
using System.IO;

namespace WinFormsApp11.Data
{
    public class DataManager
    {
        private static readonly string DataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string MembersFile = Path.Combine(DataDirectory, "members.json");
        private static readonly string StaffFile = Path.Combine(DataDirectory, "staff.json");
        private static readonly string TimeLogsFile = Path.Combine(DataDirectory, "timelogs.json");
        private static readonly string OwnersFile = Path.Combine(DataDirectory, "owners.json");

        public DataManager()
        {
            InitializeDataDirectory();
        }

        private void InitializeDataDirectory()
        {
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            // Initialize files if they don't exist
            if (!File.Exists(MembersFile))
                File.WriteAllText(MembersFile, "[]");
            if (!File.Exists(StaffFile))
                File.WriteAllText(StaffFile, "[]");
            if (!File.Exists(TimeLogsFile))
                File.WriteAllText(TimeLogsFile, "[]");
            if (!File.Exists(OwnersFile))
                File.WriteAllText(OwnersFile, "[]");
        }

        // Owner Methods
        public List<Owner> GetAllOwners()
        {
            try
            {
                var json = File.ReadAllText(OwnersFile);
                return JsonSerializer.Deserialize<List<Owner>>(json) ?? new List<Owner>();
            }
            catch
            {
                return new List<Owner>();
            }
        }

        public Owner? AuthenticateOwner(string username, string password)
        {
            var owners = GetAllOwners();
            return owners.FirstOrDefault(o => o.Username == username && o.Password == password);
        }

        public void AddOwner(Owner owner)
        {
            var owners = GetAllOwners();
            owner.Id = owners.Count > 0 ? owners.Max(o => o.Id) + 1 : 1;
            owners.Add(owner);
            SaveOwners(owners);
        }

        private void SaveOwners(List<Owner> owners)
        {
            var json = JsonSerializer.Serialize(owners, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(OwnersFile, json);
        }

        // Member Methods
        public List<Member> GetAllMembers()
        {
            try
            {
                var json = File.ReadAllText(MembersFile);
                return JsonSerializer.Deserialize<List<Member>>(json) ?? new List<Member>();
            }
            catch
            {
                return new List<Member>();
            }
        }

        public Member? GetMemberById(int id)
        {
            return GetAllMembers().FirstOrDefault(m => m.Id == id);
        }

        public void AddMember(Member member)
        {
            var members = GetAllMembers();
            member.Id = members.Count > 0 ? members.Max(m => m.Id) + 1 : 1;
            members.Add(member);
            SaveMembers(members);
        }

        public void UpdateMember(Member member)
        {
            var members = GetAllMembers();
            var existingMember = members.FirstOrDefault(m => m.Id == member.Id);
            if (existingMember != null)
            {
                var index = members.IndexOf(existingMember);
                members[index] = member;
                SaveMembers(members);
            }
        }

        public void DeleteMember(int id)
        {
            var members = GetAllMembers();
            members.RemoveAll(m => m.Id == id);
            SaveMembers(members);
        }

        public List<Member> GetExpiredMembers()
        {
            return GetAllMembers().Where(m => m.IsExpired).ToList();
        }

        public List<Member> GetMembersNeedingRenewal()
        {
            return GetAllMembers().Where(m => m.NeedsRenewal).ToList();
        }

        private void SaveMembers(List<Member> members)
        {
            var json = JsonSerializer.Serialize(members, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(MembersFile, json);
        }

        // Staff Methods
        public List<Staff> GetAllStaff()
        {
            try
            {
                var json = File.ReadAllText(StaffFile);
                return JsonSerializer.Deserialize<List<Staff>>(json) ?? new List<Staff>();
            }
            catch
            {
                return new List<Staff>();
            }
        }

        public Staff? AuthenticateStaff(string username, string password)
        {
            var staff = GetAllStaff();
            return staff.FirstOrDefault(s => s.Username == username && s.Password == password && s.IsActive);
        }

        public void AddStaff(Staff staff)
        {
            var staffList = GetAllStaff();
            staff.Id = staffList.Count > 0 ? staffList.Max(s => s.Id) + 1 : 1;
            staffList.Add(staff);
            SaveStaff(staffList);
        }

        public void UpdateStaff(Staff staff)
        {
            var staffList = GetAllStaff();
            var existingStaff = staffList.FirstOrDefault(s => s.Id == staff.Id);
            if (existingStaff != null)
            {
                var index = staffList.IndexOf(existingStaff);
                staffList[index] = staff;
                SaveStaff(staffList);
            }
        }

        public void DeleteStaff(int id)
        {
            var staffList = GetAllStaff();
            staffList.RemoveAll(s => s.Id == id);
            SaveStaff(staffList);
        }

        private void SaveStaff(List<Staff> staff)
        {
            var json = JsonSerializer.Serialize(staff, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(StaffFile, json);
        }

        // TimeLog Methods
        public List<TimeLog> GetAllTimeLogs()
        {
            try
            {
                var json = File.ReadAllText(TimeLogsFile);
                return JsonSerializer.Deserialize<List<TimeLog>>(json) ?? new List<TimeLog>();
            }
            catch
            {
                return new List<TimeLog>();
            }
        }

        public TimeLog? GetActiveTimeLog(int staffId)
        {
            return GetAllTimeLogs().FirstOrDefault(t => t.StaffId == staffId && !t.TimeOut.HasValue);
        }

        public void AddTimeLog(TimeLog timeLog)
        {
            var timeLogs = GetAllTimeLogs();
            timeLog.Id = timeLogs.Count > 0 ? timeLogs.Max(t => t.Id) + 1 : 1;
            timeLogs.Add(timeLog);
            SaveTimeLogs(timeLogs);
        }

        public void UpdateTimeLog(TimeLog timeLog)
        {
            var timeLogs = GetAllTimeLogs();
            var existingLog = timeLogs.FirstOrDefault(t => t.Id == timeLog.Id);
            if (existingLog != null)
            {
                var index = timeLogs.IndexOf(existingLog);
                timeLogs[index] = timeLog;
                SaveTimeLogs(timeLogs);
            }
        }

        public List<TimeLog> GetTimeLogsByStaffId(int staffId)
        {
            return GetAllTimeLogs().Where(t => t.StaffId == staffId).ToList();
        }

        public List<TimeLog> GetTimeLogsByDate(DateTime date)
        {
            return GetAllTimeLogs().Where(t => t.LogDate.Date == date.Date).ToList();
        }

        private void SaveTimeLogs(List<TimeLog> timeLogs)
        {
            var json = JsonSerializer.Serialize(timeLogs, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(TimeLogsFile, json);
        }
    }
}
