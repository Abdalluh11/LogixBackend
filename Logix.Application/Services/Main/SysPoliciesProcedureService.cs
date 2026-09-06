using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.Main
{
    public class SysPoliciesProcedureService : GenericQueryService<SysPoliciesProcedure, SysPoliciesProcedureDto, SysPoliciesProceduresVw>, ISysPoliciesProcedureService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysPoliciesProcedureService(IQueryRepository<SysPoliciesProcedure> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.localization = localization;
        }

        public async Task<IResult<SysPoliciesProcedureDto>> Add(SysPoliciesProcedureDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysPoliciesProcedureDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

            try
            {
                entity.FacilityId = session.FacilityId;

                var item = _mapper.Map<SysPoliciesProcedure>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                var newEntity = await _mainRepositoryManager.SysPoliciesProcedureRepository.AddAndReturn(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysPoliciesProcedureDto>(newEntity);

                return await Result<SysPoliciesProcedureDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysPoliciesProcedureDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<SysPoliciesProcedureEditDto>> Update(SysPoliciesProcedureEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysPoliciesProcedureEditDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));

            try
            {
                var item = await _mainRepositoryManager.SysPoliciesProcedureRepository.GetById(entity.Id);

                if (item == null) return await Result<SysPoliciesProcedureEditDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));

                _mapper.Map(entity, item);

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _mainRepositoryManager.SysPoliciesProcedureRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysPoliciesProcedureEditDto>.SuccessAsync(_mapper.Map<SysPoliciesProcedureEditDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysPoliciesProcedureEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysPoliciesProcedureRepository.GetById(Id);
                if (item == null) return Result<SysPoliciesProcedureDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysPoliciesProcedureRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysPoliciesProcedureDto>.SuccessAsync(_mapper.Map<SysPoliciesProcedureDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysPoliciesProcedureDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysPoliciesProcedureRepository.GetById(Id);
                if (item == null) return Result<SysPoliciesProcedureDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysPoliciesProcedureRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysPoliciesProcedureDto>.SuccessAsync(_mapper.Map<SysPoliciesProcedureDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysPoliciesProcedureDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }
}
