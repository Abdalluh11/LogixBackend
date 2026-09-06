using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TSchoolService : GenericQueryService<TSchool, TSchoolsDto>, ITSchoolService
    {
        private readonly ISchoolScheduleRepositoryManager schoolScheduleRepositoryManager;
        private readonly ISessionHelper sessionHelper;
        private readonly IMapper mapper;
        public TSchoolService(IQueryRepository<TSchool> queryRepository, ISchoolScheduleRepositoryManager schoolScheduleRepositoryManager, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.schoolScheduleRepositoryManager = schoolScheduleRepositoryManager;
            this.sessionHelper = sessionHelper;
            this.mapper = mapper;
        }
        public async Task<IResult<TSchoolsDto>> Add(TSchoolsDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TSchoolsDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");
            try
            {
                var item = mapper.Map<TSchool>(entity);
                var newitem = await schoolScheduleRepositoryManager.TSchoolRepository.AddAndReturn(item);
                await schoolScheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = mapper.Map<TSchoolsDto>(newitem);
                return await Result<TSchoolsDto>.SuccessAsync(newdto, "add  Success");
            }
            catch (Exception exc)
            {
                return await Result<TSchoolsDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            if (Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");
            try
            {
                var itemre = await schoolScheduleRepositoryManager.TSchoolRepository.GetById(Id);
                // itemre.IsDeleted = false;
                schoolScheduleRepositoryManager.TSchoolRepository.Remove(itemre);
                await schoolScheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }
        public async Task<IResult<TSchoolsEditDto>> Update(TSchoolsEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TSchoolsEditDto>.FailAsync($"{entity},لا يوجد بيانات لتعديلها");
            try
            {
                int Id = entity.Id;
                var items = await schoolScheduleRepositoryManager.TSchoolRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    schoolScheduleRepositoryManager.TSchoolRepository.Update(items);
                    await schoolScheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<TSchoolsEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<TSchoolsEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<TSchoolsEditDto>.FailAsync($"Falid Message :{ex.Message}");
            }
        }
    }
}
