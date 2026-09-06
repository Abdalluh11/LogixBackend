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
    public class HotWelcomeKitService : GenericQueryService<HotWelcomeKit, HotWelcomeKitDto>, IHotWelcomeKitService
    {

        private readonly IHotel_RepositoryManager hotel_RepositoryManager;
        private readonly IMapper mapper;
        private readonly ISessionHelper session;

        public HotWelcomeKitService(IQueryRepository<HotWelcomeKit> queryRepository, IHotel_RepositoryManager hotel_RepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {

            this.hotel_RepositoryManager = hotel_RepositoryManager;
            this.mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<HotWelcomeKitDto>> Add(HotWelcomeKitDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
            {
                return await Result<HotWelcomeKitDto>.FailAsync("لايوجد بيانات ");
            }

            try
            {
                var item = mapper.Map<HotWelcomeKit>(entity);
                var fint = await hotel_RepositoryManager.HotWelcomeKitRepository.AddAndReturn(item);

                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var result = mapper.Map<HotWelcomeKitDto>(fint);

                return await Result<HotWelcomeKitDto>.SuccessAsync(result, "تمت الاضافه بنجاح ");
            }
            catch (Exception ex)
            {
                return await Result<HotWelcomeKitDto>.FailAsync($"faild  is Msseage :{ex.Message}");
            }
        }

        public Task<IResult<IEnumerable<HotWelcomeKit>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<HotWelcomeKit>>> GetAllVW(Expression<Func<HotWelcomeKit, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<HotWelcomeKit>> GetOneVW(Expression<Func<HotWelcomeKit, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id == null || Id == 0)
            {
                return await Result<IResult>.FailAsync($"Idont found id:{Id}");
            }
            try
            {
                var item = await hotel_RepositoryManager.HotWelcomeKitRepository.GetById(Id);
                item.IsDeleted = false;
                hotel_RepositoryManager.HotWelcomeKitRepository.Update(item);
                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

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

        public async Task<IResult<HotWelcomeKitEditDto>> Update(HotWelcomeKitEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
            {
                return await Result<HotWelcomeKitEditDto>.FailAsync("ليتم تعديلها لايوجد بيانات ");
            }

            try
            {
                long Id;
                Id = entity.Id;
                var items = await hotel_RepositoryManager.HotWelcomeKitRepository.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    hotel_RepositoryManager.HotWelcomeKitRepository.Update(items);
                    await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    return await Result<HotWelcomeKitEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<HotWelcomeKitEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception ex)
            {
                return await Result<HotWelcomeKitEditDto>.FailAsync($"faild  is Msseage :{ex.Message}");
            }
        }
    }
}
