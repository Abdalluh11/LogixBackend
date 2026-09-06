using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Domain.HR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.HR;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.HR
{
    public class HrEmpWorkTimeService : GenericQueryService<HrEmpWorkTime, HrEmpWorkTimeDto, HrEmpWorkTime>, IHrEmpWorkTimeService
    {
        private readonly IHRepositoryManager hRepositoryManager;
        private readonly IMapper _mapper;

        private readonly ISessionHelper session;

        public HrEmpWorkTimeService(IQueryRepository<HrEmpWorkTime> queryRepository, IHRepositoryManager hRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {


            this.hRepositoryManager = hRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }

        public async Task<IResult<HrEmpWorkTimeDto>> Add(HrEmpWorkTimeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HrEmpWorkTimeDto>.FailAsync("لايوجد بيانات");

            try
            {
                var item = _mapper.Map<HrEmpWorkTime>(entity);
                item.OutAm = DateTime.Now.ToString();
                var faina = await hRepositoryManager.HrEmpWorkTimeRepository.AddAndReturn(item);
                await hRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var result = _mapper.Map<HrEmpWorkTimeDto>(faina);

                return await Result<HrEmpWorkTimeDto>.SuccessAsync(result);

            }
            catch (Exception ex)
            {
                return await Result<HrEmpWorkTimeDto>.FailAsync("failde");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id == null || Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");

            try
            {
                var item = await hRepositoryManager.HrEmpWorkTimeRepository.GetById(Id);
                item.IsDeleted = false;
                hRepositoryManager.HrEmpWorkTimeRepository.Update(item);
                await hRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<IResult>.SuccessAsync("success remov");

            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.ToString());
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<HrEmpWorkTimeEditDto>> Update(HrEmpWorkTimeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HrEmpWorkTimeEditDto>.FailAsync($"data {entity}");

            try
            {
                long Id;
                Id = entity.EmpWorkId;
                var items = await hRepositoryManager.HrEmpWorkTimeRepository.GetById(Id);
                if (items == null) return await Result<HrEmpWorkTimeEditDto>.FailAsync("filad");

                _mapper.Map(items, entity);
                hRepositoryManager.HrEmpWorkTimeRepository.Update(items);
                await hRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<HrEmpWorkTimeEditDto>.SuccessAsync(entity);
            }
            catch (Exception exc)
            {
                return await Result<HrEmpWorkTimeEditDto>.FailAsync($"faild{exc}");
            }
        }
    }
}
