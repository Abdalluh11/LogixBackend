using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;


namespace Logix.Application.Services.SchoolSchedule
{
    public class TTeacherService : GenericQueryService<TTeacher, TTeacherDto, TTecherVw>, ITTeacherService
    {
        private readonly ISchoolScheduleRepositoryManager schoolScheduleRepositoryManager;
        private readonly IQueryRepository<TTeacher> queryRepository;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;

        public TTeacherService(IQueryRepository<TTeacher> queryRepository, ILocalizationService localization, ISchoolScheduleRepositoryManager schoolScheduleRepositoryManager, IMapper mapper, ISessionHelper sessionHelper)
            : base(queryRepository, mapper, localization)
        {
            this.queryRepository = queryRepository;
            this.schoolScheduleRepositoryManager = schoolScheduleRepositoryManager;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }
        public async Task<IResult<TTeacherDto>> Add(TTeacherDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TTeacherDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");
            try
            {
                var item = mapper.Map<TTeacher>(entity);
                var newitem = await schoolScheduleRepositoryManager.TeacherRepository.AddAndReturn(item);
                await schoolScheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = mapper.Map<TTeacherDto>(newitem);
                return await Result<TTeacherDto>.SuccessAsync(newdto, "add  Success");
            }
            catch (Exception ex)
            {
                return await Result<TTeacherDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {ex.Message}");
            }
        }
        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            if (Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");
            try
            {
                var itemre = await schoolScheduleRepositoryManager.TeacherRepository.GetById(Id);
                schoolScheduleRepositoryManager.TeacherRepository.Remove(itemre);
                await schoolScheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }
        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        public async Task<IResult<TTeacherEditDto>> Update(TTeacherEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TTeacherEditDto>.FailAsync($"{entity},لا يوجد بيانات لتعديلها");
            try
            {
                int Id = entity.Id;
                var items = await schoolScheduleRepositoryManager.TeacherRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    schoolScheduleRepositoryManager.TeacherRepository.Update(items);
                    await schoolScheduleRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<TTeacherEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<TTeacherEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<TTeacherEditDto>.FailAsync($"Falid Message :{ex.Message}");
            }
        }
    }
}