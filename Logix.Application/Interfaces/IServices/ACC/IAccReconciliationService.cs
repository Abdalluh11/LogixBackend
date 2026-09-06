using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccReconciliationService : IGenericQueryService<AccReconciliationDto, AccReconciliation>, IGenericWriteService<AccReconciliationDto, AccReconciliationEditDto>

    {
    }
}
