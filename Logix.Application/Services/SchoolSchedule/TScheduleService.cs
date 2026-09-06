using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TScheduleService : GenericQueryService<TSchedule, TScheduleDto, TScheduleFullVw>, ITScheduleService
    {
        private readonly IQueryRepository<TSchedule> queryRepository;
        private readonly ISchoolScheduleRepositoryManager schoolScheduleRepository;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;
        public TScheduleService(IQueryRepository<TSchedule> queryRepository, ISchoolScheduleRepositoryManager schoolScheduleRepository, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.queryRepository = queryRepository;
            this.schoolScheduleRepository = schoolScheduleRepository;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }
        public async Task<IResult<TScheduleDto>> Add(TScheduleDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TScheduleDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");
            try
            {
                var item = mapper.Map<TSchedule>(entity);
                var newitem = await schoolScheduleRepository.TScheduleRepository.AddAndReturn(item);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = mapper.Map<TScheduleDto>(newitem);
                return await Result<TScheduleDto>.SuccessAsync(newdto, "add  Success");
            }
            catch (Exception exc)
            {
                return await Result<TScheduleDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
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
                var itemre = await schoolScheduleRepository.TClassRoomRepository.GetById(Id);
                // itemre.IsDeleted = false;
                schoolScheduleRepository.TClassRoomRepository.Remove(itemre);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }
        public async Task<IResult<TScheduleEditDto>> Update(TScheduleEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<TScheduleEditDto>.FailAsync($"{entity},لا يوجد بيانات لتعديلها");
            try
            {
                int Id = entity.Id;
                var items = await schoolScheduleRepository.TScheduleRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    schoolScheduleRepository.TScheduleRepository.Update(items);
                    await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<TScheduleEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<TScheduleEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<TScheduleEditDto>.FailAsync($"Falid Message :{ex.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TTeacherScheduleVw>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await queryRepository.GetAllFrom<TTeacherScheduleVw>();


                if (items == null) return await Result<IEnumerable<TTeacherScheduleVw>>.FailAsync("No Data Found");
                // var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TTeacherScheduleVw>>.SuccessAsync(items, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TTeacherScheduleVw>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

    }
}
