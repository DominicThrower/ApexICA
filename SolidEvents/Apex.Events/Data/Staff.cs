namespace Apex.Events.Data
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // Navigation property: One Staff -> Many Staffing assignments
        public IList<Staffing> Staffings { get; set; } = new List<Staffing>();
    }
}
