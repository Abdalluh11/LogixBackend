using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Hotel;
using Logix.Domain.Hotel;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Hotel;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.Hotel
{
    public class HotVisitReasonService : GenericQueryService<HotVisitReason, HotVisitReasonDto>, IHotVisitReasonService
    {

        private readonly IHotel_RepositoryManager hotel_RepositoryManager;
        private readonly IMapper mapper;
        private readonly ISessionHelper sessionHelper;

        public HotVisitReasonService(IQueryRepository<HotVisitReason> queryRepository, IHotel_RepositoryManager hotel_RepositoryManager, IMapper mapper, ISessionHelper sessionHelper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.hotel_RepositoryManager = hotel_RepositoryManager;
            this.mapper = mapper;
            this.sessionHelper = sessionHelper;
        }

        public async Task<IResult<HotVisitReasonDto>> Add(HotVisitReasonDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<HotVisitReasonDto>.FailAsync($"لايوجد بيانات ");
            try
            {
                var item = mapper.Map<HotVisitReason>(entity);
                var newitem = await hotel_RepositoryManager.HotVisitReasonRepsoitroy.AddAndReturn(item);
                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var additem = mapper.Map<HotVisitReasonDto>(newitem);

                return await Result<HotVisitReasonDto>.SuccessAsync(additem, "نم الاضافه لنجاح");


            }
            catch (Exception ex)
            {
                return await Result<HotVisitReasonDto>.FailAsync($"EXP in {GetType}, Message :{ex.Message}");
            }

        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");

            try
            {
                var itemre = await hotel_RepositoryManager.HotVisitReasonRepsoitroy.GetById(Id);
                itemre.IsDeleted = false;
                hotel_RepositoryManager.HotVisitReasonRepsoitroy.Update(itemre);
                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync(ex.Message);
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<HotVisitReasonEditDto>> Update(HotVisitReasonEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HotVisitReasonEditDto>.FailAsync($"{entity},لا يوجد بيانات لتعديلها");
            try
            {
                long Id = entity.Id;
                var items = await hotel_RepositoryManager.HotVisitReasonRepsoitroy.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    hotel_RepositoryManager.HotVisitReasonRepsoitroy.Update(items);
                    await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<HotVisitReasonEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<HotVisitReasonEditDto>.FailAsync($"filad the : {Id}");
                }
            }

            catch (Exception ex)
            {
                return await Result<HotVisitReasonEditDto>.FailAsync($"Falid Message :{ex.Message}");
            }
        }
    }
}
