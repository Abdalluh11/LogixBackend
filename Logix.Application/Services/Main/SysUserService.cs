using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;
using Logix.Application.Wrapper;
using System.Globalization;

namespace Logix.Application.Services.Main
{
    public class SysUserService : GenericQueryService<SysUser, SysUserDto, SysUserVw>, ISysUserService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly ISessionHelper session;

        public SysUserService(IQueryRepository<SysUser> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization
            ) : base(queryRepository, mapper, localization)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this.session = session;
        }

        public async Task<IResult<SysUserDto>> Add(SysUserDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysUserDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");
            try
            {
                entity.CreatedBy = session.UserId;

                string add = await _mainRepositoryManager.SysUserRepository.AddByProcedure(entity);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var newEntity = await _mainRepositoryManager.SysUserRepository.GetOne(u => u.Id == Convert.ToInt64(add));
                var entityMap = _mapper.Map<SysUserDto>(newEntity);

                return await Result<SysUserDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysUserDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysUserRepository.GetById(Id);
                if (item == null) return Result<SysUserDto>.Fail($"{_localization.Get("Messages","NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;
                item.Isdel = true;

                _mainRepositoryManager.SysUserRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysUserDto>.SuccessAsync(_mapper.Map<SysUserDto>(item), _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysUserDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<SysUserEditDto>> Update(SysUserEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysUserEditDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));
            try
            {
                entity.ModifiedBy = session.UserId;

                string add = await _mainRepositoryManager.SysUserRepository.EditByProcedure(entity);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var newEntity = await _mainRepositoryManager.SysUserRepository.GetOne(u => u.Id == entity.Id);
                var entityMap = _mapper.Map<SysUserEditDto>(newEntity);

                return await Result<SysUserEditDto>.SuccessAsync(entityMap);
            }
            catch (Exception exp)
            {
                return await Result<SysUserEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult<SysUserLoginTimeDto>> UpdateUserLoginTime(SysUserLoginTimeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysUserLoginTimeDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));
            try
            {
                var item = await _mainRepositoryManager.SysUserRepository.GetById(entity.Id);

                if (item == null) return await Result<SysUserLoginTimeDto>.FailAsync(_localization.Get("Messages","NoIdInUpdate"));

                item.Ips = entity.Ips;
                if (!string.IsNullOrEmpty(entity.TimeFrom))
                    item.TimeFrom = TimeSpan.ParseExact(entity.TimeFrom, "hh\\:mm", CultureInfo.InvariantCulture);
                else
                    item.TimeFrom = null;

                if (!string.IsNullOrEmpty(entity.TimeTo))
                    item.TimeTo = TimeSpan.ParseExact(entity.TimeTo, "hh\\:mm", CultureInfo.InvariantCulture);
                else
                    item.TimeTo = null;

                _mainRepositoryManager.SysUserRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysUserLoginTimeDto>.SuccessAsync(entity, _localization.Get("Messages","success"));
            }
            catch (Exception exp)
            {
                return await Result<SysUserLoginTimeDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
