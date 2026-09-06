using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TSubjectService : GenericQueryService<TSubject, TSubjectDto>, ITSubjectService
    {
        private readonly IQueryRepository<TSubject> queryRepository;
        private readonly ISchoolScheduleRepositoryManager scheduleRepositoryManager;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;

        public TSubjectService(IQueryRepository<TSubject> queryRepository, ISchoolScheduleRepositoryManager scheduleRepositoryManager, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.queryRepository = queryRepository;
            this.scheduleRepositoryManager = scheduleRepositoryManager;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }
        public async Task<IResult<TSubjectDto>> Add(TSubjectDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TSubjectDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");
            try
            {
                var item = mapper.Map<TSubject>(entity);
                var newitem = await scheduleRepositoryManager.TSubjectRepository.AddAndReturn(item);
                await scheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = mapper.Map<TSubjectDto>(newitem);
                return await Result<TSubjectDto>.SuccessAsync(newdto, "add  Success");
            }
            catch (Exception exc)
            {
                return await Result<TSubjectDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            if (Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");
            try
            {
                var itemre = await scheduleRepositoryManager.TSubjectRepository.GetById(Id);
                // itemre.IsDeleted = false;
                scheduleRepositoryManager.TSubjectRepository.Remove(itemre);
                await scheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }

        public async Task<IResult<TSubjectEditDto>> Update(TSubjectEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TSubjectEditDto>.FailAsync($"{entity},لا يوجد بيانات لتعديلها");
            try
            {
                int Id = entity.Id;
                var items = await scheduleRepositoryManager.TSubjectRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    scheduleRepositoryManager.TSubjectRepository.Update(items);
                    await scheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<TSubjectEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<TSubjectEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<TSubjectEditDto>.FailAsync($"Falid Message :{ex.Message}");
            }
        }
    }

}
