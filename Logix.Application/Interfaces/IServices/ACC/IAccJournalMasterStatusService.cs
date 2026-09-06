using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccJournalMasterStatusService : IGenericQueryService<AccJournalMasterStatusDto, AccJournalMasterStatus>, IGenericWriteService<AccJournalMasterStatusDto, AccJournalMasterStatusEditDto>

    {
    }
}
