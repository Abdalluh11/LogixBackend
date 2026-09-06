using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{
    public class WhInventorySectionsEmpService : GenericQueryService<WhInventorySectionsEmp, WhInventorySectionsEmpDto, WhInventorySectionsEmpVw>, IWhInventorySectionsEmpService
    {
        public WhInventorySectionsEmpService(IQueryRepository<WhInventorySectionsEmp> queryRepository,
                                            IMapper mapper, 
                                            ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
        }

        public Task<IResult<WhInventorySectionsEmpDto>> Add(WhInventorySectionsEmpDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WhInventorySectionsEmpEditDto>> Update(WhInventorySectionsEmpEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
