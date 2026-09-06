using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;
using System.Linq.Expressions;

namespace Logix.Application.Services.ACC
{
    public class AccAccountsLevelService : GenericQueryService<AccAccountsLevel, AccAccountsLevelDto, AccAccountsLevel>, IAccAccountsLevelService
    {


        private readonly IAccRepositoryManager accRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public AccAccountsLevelService(IQueryRepository<AccAccountsLevel> queryRepository, IAccRepositoryManager accRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {


            this.accRepositoryManager = accRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }

        public Task<IResult<AccAccountsLevelDto>> Add(AccAccountsLevelDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<AccAccountsLevel>>> GetAllVW(Expression<Func<AccAccountsLevel, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<AccAccountsLevel>> GetOneVW(Expression<Func<AccAccountsLevel, bool>> expression, CancellationToken cancellationToken = default)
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

        public Task<IResult<AccAccountsLevelEditDto>> Update(AccAccountsLevelEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Updatedigit(long level, int digit, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccAccountsLevelRepository.GetById(level);
            if (item == null) return Result<AccAccountsLevelDto>.Fail($"--- there is no Data with this id: {level}---");
            item.NoOfDigit = digit;
            accRepositoryManager.AccAccountsLevelRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccAccountsLevelDto>.SuccessAsync(_mapper.Map<AccAccountsLevelDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccAccountsLevelDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }
}
