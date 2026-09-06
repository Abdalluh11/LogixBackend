namespace Logix.Application.DTOs.SchoolSchedule
{
    public class TScheduleSearchDto
    {
        public string? SearchTerm { get; set; }
        public string? DayName { get; set; }
        public int TeacherId { get; set; } = 0;
        public int ClassRoomId { get; set; } = 0;
    }
}
