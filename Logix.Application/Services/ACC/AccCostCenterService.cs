using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.ACC
{
    //================================= GenericQueryService<Model, Dto, Vw>
    // the first is for the Model , second is for the Dto of this model, third is for Database Views if any (third is optional)
    public class AccCostCenterService : GenericQueryService<AccCostCenter, AccCostCenterDto, AccCostCenterVws>, IAccCostCenterService
    {
        private readonly IAccRepositoryManager accRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public AccCostCenterService(IQueryRepository<AccCostCenter> queryRepository, IAccRepositoryManager AccRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.accRepositoryManager = AccRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }
        public async Task<IResult<AccCostCenterDto>> Add(AccCostCenterDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccCostCenterDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<AccCostCenter>(entity);
                var newEntity = await accRepositoryManager.AccCostCenterRepository.AddAndReturn(item);

                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<AccCostCenterDto>(newEntity);


                return await Result<AccCostCenterDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<AccCostCenterDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<AccCostCenterEditDto>> Update(AccCostCenterEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccCostCenterEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await accRepositoryManager.AccCostCenterRepository.GetById(entity.CcId);

            if (item == null) return await Result<AccCostCenterEditDto>.FailAsync($"--- there is no Data with this id: {entity.PeriodId}---");
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;

            _mapper.Map(entity, item);

            accRepositoryManager.AccCostCenterRepository.Update(item);

            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccCostCenterEditDto>.SuccessAsync(_mapper.Map<AccCostCenterEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<AccCostCenterEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccCostCenterRepository.GetById(Id);
            if (item == null) return Result<AccCostCenterDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            accRepositoryManager.AccCostCenterRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccCostCenterDto>.SuccessAsync(_mapper.Map<AccCostCenterDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccCostCenterDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccCostCenterRepository.GetById(Id);
            if (item == null) return Result<AccCostCenterDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            accRepositoryManager.AccCostCenterRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccCostCenterDto>.SuccessAsync(_mapper.Map<AccCostCenterDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccCostCenterDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
        public async Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccCostCenterRepository.GetById(Id);
            if (item == null) return Result<AccCostCenterDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = false;
            item.CcParentId = item.CcId;
            accRepositoryManager.AccCostCenterRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccCostCenterDto>.SuccessAsync(_mapper.Map<AccCostCenterDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccCostCenterDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }
}
