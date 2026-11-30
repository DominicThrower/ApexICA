namespace Apex.Events.Data
{
    public class Staffing
    {
        public int StaffingId { get; set; }
        public string AssignedRole { get; set; } = string.Empty;

        //Navigation for Staff
        public int StaffId { get; set; }
        public Staff Staff { get; set; } = null!;

        //Navigation for Event
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
    }
}
