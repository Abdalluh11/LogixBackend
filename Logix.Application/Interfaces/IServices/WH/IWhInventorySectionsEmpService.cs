using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Application.Interfaces.IServices.WH
{
    public interface IWhInventorySectionsEmpService : IGenericQueryService<WhInventorySectionsEmpDto, WhInventorySectionsEmpVw>, IGenericWriteService<WhInventorySectionsEmpDto,WhInventorySectionsEmpEditDto>
    {
    }
}
