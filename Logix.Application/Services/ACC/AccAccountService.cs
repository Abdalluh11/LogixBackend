using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.ACC
{

    public class AccAccountService : GenericQueryService<AccAccount, AccAccountDto, AccAccountsVw>, IAccAccountService
    {


        private readonly IAccRepositoryManager accRepositoryManager;
        private readonly ISessionHelper session;

        public AccAccountService(IQueryRepository<AccAccount> queryRepository, IAccRepositoryManager accRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localize) : base(queryRepository, mapper, localize)
        {


            this.accRepositoryManager = accRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<AccAccountDto>> Add(AccAccountDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccAccountDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<AccAccount>(entity);
                var newEntity = await accRepositoryManager.AccAccountRepository.AddAndReturn(item);

                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<AccAccountDto>(newEntity);


                return await Result<AccAccountDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<AccAccountDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

      
        public Task<IResult<IEnumerable<AccAccountDto>>> GetAll(System.Linq.Expressions.Expression<Func<AccAccountDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<AccAccountDto>>> GetAll(System.Linq.Expressions.Expression<Func<AccAccountDto, bool>> expression, int skip, int take, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<R>>> GetAll<R>(System.Linq.Expressions.Expression<Func<AccAccountDto, R>> selector, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<R>>> GetAll<R>(System.Linq.Expressions.Expression<Func<AccAccountDto, R>> selector, System.Linq.Expressions.Expression<Func<AccAccountDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<AccAccountEditDto>> GetEditID(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<AccAccountDto>> GetOne(System.Linq.Expressions.Expression<Func<AccAccountDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<R>> GetOne<R>(System.Linq.Expressions.Expression<Func<AccAccountDto, R>> selector, System.Linq.Expressions.Expression<Func<AccAccountDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccAccountRepository.GetById(Id);
            if (item == null) return Result<AccAccountDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            accRepositoryManager.AccAccountRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccAccountDto>.SuccessAsync(_mapper.Map<AccAccountDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccAccountDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccAccountRepository.GetById(Id);
            if (item == null) return Result<AccAccountDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            accRepositoryManager.AccAccountRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccAccountDto>.SuccessAsync(_mapper.Map<AccAccountDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccAccountDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<AccAccountEditDto>> Update(AccAccountEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccAccountEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await accRepositoryManager.AccAccountRepository.GetById(entity.AccAccountId);

            if (item == null) return await Result<AccAccountEditDto>.FailAsync($"--- there is no Data with this id: {entity.AccAccountId}---");
            item.IsDeleted = false;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            _mapper.Map(entity, item);

            accRepositoryManager.AccAccountRepository.Update(item);

            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccAccountEditDto>.SuccessAsync(_mapper.Map<AccAccountEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<AccAccountEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

       

        public async Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccAccountRepository.GetById(Id);
            if (item == null) return Result<AccAccountDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = false;
            item.AccAccountParentId = item.AccAccountId;
            accRepositoryManager.AccAccountRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccAccountDto>.SuccessAsync(_mapper.Map<AccAccountDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccAccountDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


    }

}
