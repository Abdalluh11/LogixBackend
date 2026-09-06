using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.ACC
{
    public class AccFinancialYearService : GenericQueryService<AccFinancialYear, AccFinancialYearDto, AccFinancialYearVw>, IAccFinancialYearService
    {
        private readonly IAccRepositoryManager accRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public AccFinancialYearService(IQueryRepository<AccFinancialYear> queryRepository, IAccRepositoryManager AccRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.accRepositoryManager = AccRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }
        public async Task<IResult<AccFinancialYearDto>> Add(AccFinancialYearDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccFinancialYearDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<AccFinancialYear>(entity);
                var newEntity = await accRepositoryManager.AccFinancialYearRepository.AddAndReturn(item);

                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<AccFinancialYearDto>(newEntity);


                return await Result<AccFinancialYearDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<AccFinancialYearDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<AccFinancialYearEditDto>> Update(AccFinancialYearEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccFinancialYearEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await accRepositoryManager.AccFinancialYearRepository.GetById(entity.FinYear);

            if (item == null) return await Result<AccFinancialYearEditDto>.FailAsync($"--- there is no Data with this id: {entity.FinYear}---");
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;

            _mapper.Map(entity, item);

            accRepositoryManager.AccFinancialYearRepository.Update(item);

            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFinancialYearEditDto>.SuccessAsync(_mapper.Map<AccFinancialYearEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<AccFinancialYearEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccFinancialYearRepository.GetById(Id);
            if (item == null) return Result<AccFinancialYearDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            accRepositoryManager.AccFinancialYearRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFinancialYearDto>.SuccessAsync(_mapper.Map<AccFinancialYearDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccFinancialYearDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await accRepositoryManager.AccFinancialYearRepository.GetById(Id);
            if (item == null) return Result<AccFinancialYearDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            accRepositoryManager.AccFinancialYearRepository.Update(item);
            try
            {
                await accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFinancialYearDto>.SuccessAsync(_mapper.Map<AccFinancialYearDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<AccFinancialYearDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
