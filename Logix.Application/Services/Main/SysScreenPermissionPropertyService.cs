using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.Main
{
    public class SysScreenPermissionPropertyService : GenericQueryService<SysScreenPermissionProperty, SysScreenPermissionPropertyDto, SysScreenPermissionProperty>, ISysScreenPermissionPropertyService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysScreenPermissionPropertyService(IQueryRepository<SysScreenPermissionProperty> queryRepository,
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

        public async Task<IResult<SysScreenPermissionPropertyDto>> Add(SysScreenPermissionPropertyDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysScreenPermissionPropertyDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var newEntity = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.AddAndReturn(_mapper.Map<SysScreenPermissionProperty>(entity));

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysScreenPermissionPropertyDto>(newEntity);

                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<SysScreenPermissionPropertyDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<SysScreenPermissionPropertyDto>> GetByProperty(long propertyId, long facilityId)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetByProperty(propertyId, facilityId);

                if (item == null) return Result<SysScreenPermissionPropertyDto>.Fail($"--- there is no Data with this id: {propertyId}---");
                var newEntity = _mapper.Map<SysScreenPermissionPropertyDto>(item);
                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(newEntity, "");
            }
            catch (Exception exp)
            {
                return await Result<SysScreenPermissionPropertyDto>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public async Task<IResult<SysScreenPermissionPropertiesVw>> GetByPropertyVw(long propertyId, long userId)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetByPropertyVw(propertyId, userId);

                if (item == null) return Result<SysScreenPermissionPropertiesVw>.Fail($"--- there is no Data with this id: {propertyId}---");

                return await Result<SysScreenPermissionPropertiesVw>.SuccessAsync(item, "");
            }
            catch (Exception exp)
            {
                return await Result<SysScreenPermissionPropertiesVw>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetById(Id);
                if (item == null) return Result<SysScreenPermissionPropertyDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysScreenPermissionPropertyRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(_mapper.Map<SysScreenPermissionPropertyDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysScreenPermissionPropertyDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<SysScreenPermissionPropertyDto>> Update(SysScreenPermissionPropertyDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
