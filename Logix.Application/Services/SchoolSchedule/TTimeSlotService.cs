using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TTimeSlotService : GenericQueryService<TTimeSlot, TTimeSlotDto>, ITTimeSlotService
    {
        private readonly IQueryRepository<TTimeSlot> queryRepository;
        private readonly ISchoolScheduleRepositoryManager schoolScheduleRepository;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;

        public TTimeSlotService(IQueryRepository<TTimeSlot> queryRepository, ISchoolScheduleRepositoryManager schoolScheduleRepository, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.queryRepository = queryRepository;
            this.schoolScheduleRepository = schoolScheduleRepository;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }
        public async Task<IResult<TTimeSlotDto>> Add(TTimeSlotDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<TTimeSlotDto>.FailAsync("لا يوجد بيانات لإضافتها");

            // التحقق من صحة البيانات
            if (!entity.DayOfWeek.HasValue || entity.DayOfWeek < 1 || entity.DayOfWeek > 7)
                return await Result<TTimeSlotDto>.FailAsync("اليوم يجب أن يكون بين 1 و 7");

            if (!entity.PeriodNumber.HasValue || entity.PeriodNumber < 1)
                return await Result<TTimeSlotDto>.FailAsync("رقم الحصة يجب أن يكون 1 أو أكبر");

            try
            {
                // تحويل DTO إلى Entity
                var item = mapper.Map<TTimeSlot>(entity);

                // إضافة السجل
                var newItem = await schoolScheduleRepository.TTimeSlotRepository.AddAndReturn(item);

                // حفظ التغييرات في قاعدة البيانات
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);

                // إعادة تحويله إلى DTO
                var newDto = mapper.Map<TTimeSlotDto>(newItem);

                return await Result<TTimeSlotDto>.SuccessAsync(newDto, "تمت الإضافة بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<TTimeSlotDto>.FailAsync($"حدث خطأ: {ex.Message}");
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
                var itemre = await schoolScheduleRepository.TTimeSlotRepository.GetById(Id);
                // itemre.IsDeleted = false;
                schoolScheduleRepository.TTimeSlotRepository.Remove(itemre);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }

        public async Task<IResult<TTimeSlotEditDto>> Update(TTimeSlotEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<TTimeSlotEditDto>.FailAsync("لا يوجد بيانات لتعديلها");

            // تحقق من صلاحية البيانات
            if (entity.DayOfWeek < 1 || entity.DayOfWeek > 7)
                return await Result<TTimeSlotEditDto>.FailAsync("اليوم يجب أن يكون بين 1 و 7");

            if (entity.PeriodNumber.HasValue && entity.PeriodNumber < 1)
                return await Result<TTimeSlotEditDto>.FailAsync("رقم الحصة يجب أن يكون 1 أو أكبر");

            try
            {
                int Id = entity.Id;

                // جلب الكائن من قاعدة البيانات حسب Id
                var item = await schoolScheduleRepository.TTimeSlotRepository.GetById(Id);
                if (item != null)
                {
                    // تحديث البيانات باستخدام AutoMapper
                    mapper.Map(entity, item);

                    // تنفيذ التحديث في الريبو
                    schoolScheduleRepository.TTimeSlotRepository.Update(item);

                    // حفظ التغييرات في قاعدة البيانات
                    await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);

                    // يمكنك تحويل الكائن المحفوظ إلى DTO جديد إذا تريد
                    var updatedDto = mapper.Map<TTimeSlotEditDto>(item);

                    return await Result<TTimeSlotEditDto>.SuccessAsync(updatedDto, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<TTimeSlotEditDto>.FailAsync($"لم يتم العثور على السجل بالرقم: {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<TTimeSlotEditDto>.FailAsync($"حدث خطأ: {ex.Message}");
            }
        }
    }
}
