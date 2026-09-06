using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.ACC
{
    public class AccReconciliationService : GenericQueryService<AccReconciliation, AccReconciliationDto, AccReconciliation>, IAccReconciliationService
    {


        private readonly IAccRepositoryManager accRepositoryManager;
        private readonly IMainRepositoryManager mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public AccReconciliationService(IQueryRepository<AccReconciliation> queryRepository, IAccRepositoryManager accRepositoryManager, IMapper mapper, ISessionHelper session, IMainRepositoryManager mainRepositoryManager, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {


            this.accRepositoryManager = accRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.mainRepositoryManager = mainRepositoryManager;
        }

        public Task<IResult<AccReconciliationDto>> Add(AccReconciliationDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<AccReconciliationEditDto>> Update(AccReconciliationEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
