using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.ACC
{
    public class AccPeriodsService : GenericQueryService<AccPeriod, AccPeriodsDto, AccPeriodDateVws>, IAccPeriodsService
    {
        private readonly IAccRepositoryManager accRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public AccPeriodsService(IQueryRepository<AccPeriod> queryRepository, IAccRepositoryManager AccRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.accRepositoryManager = AccRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }

        public Task<IResult<AccPeriodsDto>> Add(AccPeriodsDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<AccPeriodsEditDto>> Update(AccPeriodsEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
