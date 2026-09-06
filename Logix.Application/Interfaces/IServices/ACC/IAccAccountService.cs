using Logix.Application.DTOs.ACC;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices.ACC
{


    public interface IAccAccountService : IGenericQueryService<AccAccountDto, AccAccountsVw>, IGenericWriteService<AccAccountDto, AccAccountEditDto>

    {
        Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
