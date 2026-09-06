using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.Main
{
    public class SysCustomerGroupAccountService : GenericQueryService<SysCustomerGroupAccount, SysCustomerGroupAccountDto, SysCustomerGroupAccountsVw>, ISysCustomerGroupAccountService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IAccRepositoryManager _accRepositoryManager;
   
        private readonly ISessionHelper session;

        public SysCustomerGroupAccountService(IQueryRepository<SysCustomerGroupAccount> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,
            IAccRepositoryManager accRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._accRepositoryManager = accRepositoryManager;
    
            this.session = session;
           
        }

        public async Task<IResult<SysCustomerGroupAccountDto>> Add(SysCustomerGroupAccountDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysCustomerGroupAccountDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

            try
            {
                //check account
                if (!string.IsNullOrEmpty(entity.AccAccountCode))
                {
                    var account = await _accRepositoryManager.AccAccountRepository.GetOne(a => a.AccAccountCode == entity.AccAccountCode && a.IsDeleted == false);
                    if (account != null)
                        entity.AccountId = account.AccAccountId;
                    else
                        return await Result<SysCustomerGroupAccountDto>.FailAsync($"{_localization.Get("Resource1", "AccountNotExsists")}");
                }
                var item = _mapper.Map<SysCustomerGroupAccount>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                var newEntity = await _mainRepositoryManager.SysCustomerGroupAccountRepository.AddAndReturn(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysCustomerGroupAccountDto>(newEntity);

                return await Result<SysCustomerGroupAccountDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysCustomerGroupAccountDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysCustomerGroupAccountRepository.GetById(Id);
                if (item == null) return Result<SysCustomerGroupAccountDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");
                item.IsDeleted = true;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;

                _mainRepositoryManager.SysCustomerGroupAccountRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysCustomerGroupAccountDto>.SuccessAsync(_mapper.Map<SysCustomerGroupAccountDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysCustomerGroupAccountDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysCustomerGroupAccountRepository.GetById(Id);
                if (item == null) return Result<SysCustomerGroupAccountDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");
                item.IsDeleted = true;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;

                _mainRepositoryManager.SysCustomerGroupAccountRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysCustomerGroupAccountDto>.SuccessAsync(_mapper.Map<SysCustomerGroupAccountDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysCustomerGroupAccountDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<SysCustomerGroupAccountDto>> Update(SysCustomerGroupAccountDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysCustomerGroupAccountDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<SysCustomerGroupAccount>(entity);
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                _mainRepositoryManager.SysCustomerGroupAccountRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysCustomerGroupAccountDto>.SuccessAsync(entity, "item updated successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysCustomerGroupAccountDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }
    }
}
