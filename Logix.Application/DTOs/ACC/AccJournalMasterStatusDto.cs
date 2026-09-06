namespace Logix.Application.DTOs.ACC
{
    public partial class AccJournalMasterStatusDto
    {
       
        public int Id { get; set; }
        
        public string? StatusName { get; set; }
       
        public string? StatusName2 { get; set; }
    }

    public partial class AccJournalMasterStatusEditDto
    {

        public int Id { get; set; }

        public string? StatusName { get; set; }

        public string? StatusName2 { get; set; }
    }
}
