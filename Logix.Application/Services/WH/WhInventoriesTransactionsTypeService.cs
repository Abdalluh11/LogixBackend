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
    public class WhInventoriesTransactionsTypeService : GenericQueryService<WhInventoriesTransactionsType, WhInventoryTransTypeDto>, IWhInventoriesTransactionsTypeService
    {
        public WhInventoriesTransactionsTypeService(IQueryRepository<WhInventoriesTransactionsType> queryRepository,
                                                    IMapper mapper,
                                                    ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
        }

        public Task<IResult<WhInventoryTransTypeDto>> Add(WhInventoryTransTypeDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<WhInventoryTransTypeEditDto>> Update(WhInventoryTransTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
