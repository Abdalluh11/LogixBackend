using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.DTOs;
namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccCostCenterService : IGenericQueryService<AccCostCenterDto, AccCostCenterVws>, IGenericWriteService<AccCostCenterDto, AccCostCenterEditDto>
    {
        Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
