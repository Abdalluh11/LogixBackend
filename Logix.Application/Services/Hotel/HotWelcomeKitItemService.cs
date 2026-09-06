using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Hotel;
using Logix.Domain.Hotel;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Hotel;
using Logix.Application.Wrapper;
using System.Linq.Expressions;

namespace Logix.Application.Services.Hotel
{
    public class HotWelcomeKitItemService : GenericQueryService<HotWelcomeKitItem, HotWelcomeKitItemDto>, IHotWelcomeKitItemService
    {

        private readonly IHotel_RepositoryManager hotel_RepositoryManager;
        private readonly IMapper mapper;
        private readonly ISessionHelper session;

        public HotWelcomeKitItemService(IQueryRepository<HotWelcomeKitItem> queryRepository, IHotel_RepositoryManager hotel_RepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {

            this.hotel_RepositoryManager = hotel_RepositoryManager;
            this.mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<HotWelcomeKitItemDto>> Add(HotWelcomeKitItemDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HotWelcomeKitItemDto>.FailAsync($"Error in Add of :{this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = mapper.Map<HotWelcomeKitItem>(entity);
                var newEntity = await hotel_RepositoryManager.HotWelcomeKitItemRepository.AddAndReturn(item);
                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = mapper.Map<HotWelcomeKitItemDto>(newEntity);

                return await Result<HotWelcomeKitItemDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception ex)
            {
                // 1. تحديد الاستثناء الداخلي
                Exception innerEx = ex.InnerException;
                // 2. تجميع رسائل الخطأ 
                string errorMessage = ex.Message;

                // 3. إضافة رسالة الاستثناء الداخلي إذا كانت موجودة، لأنها تحتوي على تفاصيل DB
                if (innerEx != null)
                {
                    errorMessage += $" | Inner Exception: {innerEx.Message}";
                }

                // 4. إعادة رسالة خطأ أكثر تفصيلاً
                return await Result<HotWelcomeKitItemDto>.FailAsync($"EXP in :{this.GetType()}, Full Message: {errorMessage}");
            }
        }

        public Task<IResult<IEnumerable<HotWelcomeKitItem>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<HotWelcomeKitItem>>> GetAllVW(Expression<Func<HotWelcomeKitItem, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<HotWelcomeKitItem>> GetOneVW(Expression<Func<HotWelcomeKitItem, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id == null || Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");

            try
            {
                var item = await hotel_RepositoryManager.HotWelcomeKitItemRepository.GetById(Id);
                item.IsDeleted = false;
                hotel_RepositoryManager.HotWelcomeKitItemRepository.Update(item);
                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<IResult>.SuccessAsync("تم الحذف بنجاح ");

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

        public async Task<IResult<HotWelcomeKitItemEditDto>> Update(HotWelcomeKitItemEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HotWelcomeKitItemEditDto>.FailAsync($"data {entity}");

            try
            {
                long Id;
                Id = entity.Id;
                var items = await hotel_RepositoryManager.HotWelcomeKitItemRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    hotel_RepositoryManager.HotWelcomeKitItemRepository.Update(items);
                    await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    return await Result<HotWelcomeKitItemEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<HotWelcomeKitItemEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception exc)
            {
                return await Result<HotWelcomeKitItemEditDto>.FailAsync($"faild Message :{exc.Message}");
            }

        }
    }
}
