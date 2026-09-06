using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TTeacherAssignmentService : GenericQueryService<TTeacherAssignment, TTeacherAssignmentDto, TTeacherAssignmentVw>, ITTeacherAssignmentService
    {
        private readonly IQueryRepository<TTeacherAssignment> queryRepository;
        private readonly ISchoolScheduleRepositoryManager schoolScheduleRepository;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;
        public TTeacherAssignmentService(IQueryRepository<TTeacherAssignment> queryRepository, ISchoolScheduleRepositoryManager schoolScheduleRepository, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.queryRepository = queryRepository;
            this.schoolScheduleRepository = schoolScheduleRepository;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }
        public async Task<IResult<TTeacherAssignmentDto>> Add(TTeacherAssignmentDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TTeacherAssignmentDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");
            try
            {
                var item = mapper.Map<TTeacherAssignment>(entity);
                var newitem = await schoolScheduleRepository.TTeacherAssignmentRepository.AddAndReturn(item);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = mapper.Map<TTeacherAssignmentDto>(newitem);
                return await Result<TTeacherAssignmentDto>.SuccessAsync(newdto, "add  Success");
            }
            catch (Exception exc)
            {
                return await Result<TTeacherAssignmentDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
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
                var itemre = await schoolScheduleRepository.TTeacherAssignmentRepository.GetById(Id);
                // itemre.IsDeleted = false;
                schoolScheduleRepository.TTeacherAssignmentRepository.Remove(itemre);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }
        public async Task<IResult<TTeacherAssignmentEditDto>> Update(TTeacherAssignmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TTeacherAssignmentEditDto>.FailAsync($"{entity},لا يوجد بيانات لتعديلها");
            try
            {
                int Id = entity.Id;
                var items = await schoolScheduleRepository.TTeacherAssignmentRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    schoolScheduleRepository.TTeacherAssignmentRepository.Update(items);
                    await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<TTeacherAssignmentEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<TTeacherAssignmentEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<TTeacherAssignmentEditDto>.FailAsync($"Falid Message :{ex.Message}");
            }
        }
    }
}
