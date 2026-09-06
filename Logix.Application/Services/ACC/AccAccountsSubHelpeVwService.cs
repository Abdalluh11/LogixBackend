using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;

namespace Logix.Application.Services.ACC
{
    public class AccAccountsSubHelpeVwService : GenericQueryService<AccAccountsSubHelpeVw, AccAccountsSubHelpeVw, AccAccountsSubHelpeVw>, IAccAccountsSubHelpeVwService
    {
        private readonly IAccRepositoryManager accRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public AccAccountsSubHelpeVwService(IQueryRepository<AccAccountsSubHelpeVw> queryRepository, IAccRepositoryManager AccRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.accRepositoryManager = AccRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }
    }

}
