using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccFinancialYearService : IGenericQueryService<AccFinancialYearDto, AccFinancialYearVw>, IGenericWriteService<AccFinancialYearDto, AccFinancialYearEditDto>
    {

    }
}
