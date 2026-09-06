using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccReceivablesPayablesTransactionService : IGenericQueryService<AccReceivablesPayablesTransactionDto, AccReceivablesPayablesTransaction>, IGenericWriteService<AccReceivablesPayablesTransactionDto, AccReceivablesPayablesTransactionEditDto>

    {
    }
}
