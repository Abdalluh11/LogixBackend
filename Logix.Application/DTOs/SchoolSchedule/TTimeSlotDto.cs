using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TTimeSlotDto
    {
        [Key]
        public int Id { get; set; }

        public int? DayOfWeek { get; set; }
        public int? PeriodNumber { get; set; }

        // خاصية لعرض اسم اليوم (عربي)
        public string DayName => DayOfWeek switch
        {
            1 => "الأحد",
            2 => "الاثنين",
            3 => "الثلاثاء",
            4 => "الأربعاء",
            5 => "الخميس",
            //6 => "الجمعة",
            //7 => "السبت",
            //_ => "غير محدد"
        };

        // خاصية لعرض اسم الحصة (عربي)
        public string PeriodName => PeriodNumber switch
        {
            1 => "الحصة الأولى",
            2 => "الحصة الثانية",
            3 => "الحصة الثالثة",
            4 => "الحصة الرابعة",
            5 => "الحصة الخامسة",
            6 => "الحصة السادسة",
            7 => "الحصة السابعة",
            8 => "الحصة الثامنة",
            _ => $"الحصة {PeriodNumber}"
        };
    }

    public partial class TTimeSlotfilterDto
    {
        public int Id { get; set; }

        public int? DayOfWeek { get; set; }

        public int? PeriodNumber { get; set; }

    }
    public partial class TTimeSlotEditDto
    {

        public int Id { get; set; }

        public int? DayOfWeek { get; set; }

        public int? PeriodNumber { get; set; }
        public string DayName => DayOfWeek switch
        {
            1 => "الأحد",
            2 => "الاثنين",
            3 => "الثلاثاء",
            4 => "الأربعاء",
            5 => "الخميس",
            6 => "الجمعة",
            7 => "السبت",
            //_ => "غير محدد"
        };

        // خاصية لعرض اسم الحصة (عربي)
        public string PeriodName => PeriodNumber switch
        {
            1 => "الحصة الأولى",
            2 => "الحصة الثانية",
            3 => "الحصة الثالثة",
            4 => "الحصة الرابعة",
            5 => "الحصة الخامسة",
            6 => "الحصة السادسة",
            7 => "الحصة السابعة",
            8 => "الحصة الثامنة",
            _ => $"الحصة {PeriodNumber}"
        };
    }
}



