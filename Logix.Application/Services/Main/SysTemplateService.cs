using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.Main
{
    public class SysTemplateService : GenericQueryService<SysTemplate, SysTemplateDto, SysTemplateVw>, ISysTemplateService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysTemplateService(IQueryRepository<SysTemplate> queryRepository,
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

        public async Task<IResult<SysTemplateDto>> Add(SysTemplateDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysTemplateDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");
            try
            {
                var item = _mapper.Map<SysTemplate>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                var newEntity = await _mainRepositoryManager.SysTemplateRepository.AddAndReturn(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysTemplateDto>(newEntity);

                return await Result<SysTemplateDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysTemplateDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysTemplateRepository.GetById(Id);
                if (item == null) return Result<SysTemplateDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysTemplateRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysTemplateDto>.SuccessAsync(_mapper.Map<SysTemplateDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysTemplateDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysTemplateRepository.GetById(Id);
                if (item == null) return Result<SysTemplateDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysTemplateRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysTemplateDto>.SuccessAsync(_mapper.Map<SysTemplateDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysTemplateDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<SysTemplateEditDto>> Update(SysTemplateEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysTemplateEditDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));
            try
            {
                var item = await _mainRepositoryManager.SysTemplateRepository.GetById(entity.Id ?? 0);

                if (item == null) return await Result<SysTemplateEditDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));

                if (entity.TypeId == 1)
                    entity.Url = null;

                if (entity.TypeId == 2)
                    entity.Detailes = null;

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;

                _mainRepositoryManager.SysTemplateRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysTemplateEditDto>.SuccessAsync(_mapper.Map<SysTemplateEditDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysTemplateEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
