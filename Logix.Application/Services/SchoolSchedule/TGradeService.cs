using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TGradeService : GenericQueryService<TGrade, TGradesDto, TGradeVw>, ITGradeService
    {
        private readonly IQueryRepository<TGrade> queryRepository;
        private readonly ISchoolScheduleRepositoryManager schoolScheduleRepository;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;

        public TGradeService(IQueryRepository<TGrade> queryRepository, ISchoolScheduleRepositoryManager schoolScheduleRepository, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.queryRepository = queryRepository;
            this.schoolScheduleRepository = schoolScheduleRepository;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }
        //public async Task<IResult<TGradesDto>> Add(TGradesDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<TGradesDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");
        //    try
        //    {
        //        var item = mapper.Map<TGrade>(entity);
        //        var newitem = await schoolScheduleRepository.TGradeRepository.AddAndReturn(item);
        //        await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
        //        var newdto = mapper.Map<TGradesDto>(newitem);
        //        return await Result<TGradesDto>.SuccessAsync(newdto, "add  Success");
        //    }
        //    catch (Exception exc)
        //    {
        //        return await Result<TGradesDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
        //    }
        //}
        public async Task<IResult<TGradesDto>> Add(TGradesDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<TGradesDto>.FailAsync("Error in Add of the passed entity is NULL !!!.");

            try
            {
                // تحويل DTO إلى Entity
                var item = mapper.Map<TGrade>(entity);

                // حفظ الصف أولاً
                var newitem = await schoolScheduleRepository.TGradeRepository.AddAndReturn(item);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);

                // إنشاء الشعب تلقائياً بعد حفظ الصف
                if (entity.NumberOfSections > 0)
                {
                    string[] letters = { "أ", "ب", "ج", "د", "هـ", "و", "ز", "ح" };

                    for (int i = 0; i < entity.NumberOfSections; i++)
                    {
                        var section = new TClassRoom
                        {
                            GradeId = newitem.Id,
                            SectionName = letters.Length > i ? letters[i] : "شعبة " + (i + 1)
                        };

                        await schoolScheduleRepository.TClassRoomRepository.Add(section);
                    }
                    // حفظ الشعب بعد إضافتها
                    await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                }
                var newdto = mapper.Map<TGradesDto>(newitem);
                return await Result<TGradesDto>.SuccessAsync(newdto, "Add Success");
            }
            catch (Exception exc)
            {
                return await Result<TGradesDto>.FailAsync($"EXP in {this.GetType()}, Message: {exc.Message}");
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
                var itemre = await schoolScheduleRepository.TGradeRepository.GetById(Id);
                // itemre.IsDeleted = false;
                schoolScheduleRepository.TGradeRepository.Remove(itemre);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }


        //public async Task<IResult<TGradeEditDto>> Update(TGradeEditDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null)
        //        return await Result<TGradeEditDto>.FailAsync("لا يوجد بيانات لتعديلها");

        //    try
        //    {
        //        int Id = entity.Id;

        //        var grade = await schoolScheduleRepository.TGradeRepository.GetById(Id);

        //        if (grade == null)
        //            return await Result<TGradeEditDto>.FailAsync($"Failed the : {Id}");

        //        // حفظ العدد القديم قبل التعديل
        //        int oldNumberOfSections = grade.NumberOfSections;

        //        // تحديث بيانات الصف
        //        mapper.Map(entity, grade);
        //        schoolScheduleRepository.TGradeRepository.Update(grade);
        //        await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);

        //        // جلب الشعب الحالية
        //        var existingSections = await schoolScheduleRepository.TClassRoomRepository
        //                                    .GetAll(x => x.GradeId == grade.Id);
        //        int currentCount = existingSections.Count();
        //        // 🔹 إذا زاد العدد
        //        if (entity.NumberOfSections > currentCount)
        //        {
        //            for (int i = currentCount + 1; i <= entity.NumberOfSections; i++)
        //            {
        //                await schoolScheduleRepository.TClassRoomRepository.Add(new TClassRoom
        //                {
        //                    GradeId = grade.Id,
        //                    SectionName = "شعبة " + i
        //                });
        //            }
        //        }
        //        // 🔹 إذا نقص العدد
        //        else if (entity.NumberOfSections < currentCount)
        //        {
        //            var sectionsToRemove = existingSections
        //                                   .OrderByDescending(x => x.Id)
        //                                   .Take(currentCount - entity.NumberOfSections);
        //            foreach (var section in sectionsToRemove)
        //            {
        //                schoolScheduleRepository.TClassRoomRepository.Remove(section);
        //            }
        //        }
        //        await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
        //        return await Result<TGradeEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Result<TGradeEditDto>.FailAsync($"Failed Message : {ex.Message}");
        //    }
        //}
        public async Task<IResult<TGradeEditDto>> Update(TGradeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<TGradeEditDto>.FailAsync("لا يوجد بيانات لتعديلها");
            try
            {
                var grade = await schoolScheduleRepository.TGradeRepository.GetById(entity.Id);
                if (grade == null)
                    return await Result<TGradeEditDto>.FailAsync($"لم يتم العثور على الصف بالرقم {entity.Id}");
                // حفظ العدد القديم
                int oldNumberOfSections = grade.NumberOfSections;
                // تحديث بيانات الصف
                mapper.Map(entity, grade);
                schoolScheduleRepository.TGradeRepository.Update(grade);
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                // جلب الشعب الحالية
                var existingSections = (await schoolScheduleRepository.TClassRoomRepository
                                        .GetAll(x => x.GradeId == grade.Id))
                                        .OrderBy(x => x.Id)
                                        .ToList();
                int currentCount = existingSections.Count;
                string[] letters = { "أ", "ب", "ج", "د", "هـ", "و", "ز", "ح" };
                // 🔹 إذا زاد العدد
                if (entity.NumberOfSections > currentCount)
                {
                    for (int i = currentCount; i < entity.NumberOfSections; i++)
                    {
                        var section = new TClassRoom
                        {
                            GradeId = grade.Id,
                            SectionName = letters.Length > i ? letters[i] : "شعبة " + (i + 1)
                        };
                        await schoolScheduleRepository.TClassRoomRepository.Add(section);
                    }
                }
                // 🔹 إذا نقص العدد
                else if (entity.NumberOfSections < currentCount)
                {
                    var sectionsToRemove = existingSections
                                           .OrderByDescending(x => x.Id)
                                           .Take(currentCount - entity.NumberOfSections);
                    foreach (var section in sectionsToRemove)
                    {
                        schoolScheduleRepository.TClassRoomRepository.Remove(section);
                    }
                }
                await schoolScheduleRepository.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<TGradeEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<TGradeEditDto>.FailAsync($"Failed Message : {ex.Message}");
            }
        }
    }
}
