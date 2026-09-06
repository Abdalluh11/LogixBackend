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
    public class HotWaitlistService : GenericQueryService<HotWaitlist, HotWaitlistDto>, IHotWaitlistService
    {
        private readonly IHotel_RepositoryManager hotel_RepositoryManager;
        private readonly IMapper mapper;
        private readonly ISessionHelper session;

        public HotWaitlistService(IQueryRepository<HotWaitlist> queryRepository, IHotel_RepositoryManager hotel_RepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.hotel_RepositoryManager = hotel_RepositoryManager;
            this.mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<HotWaitlistDto>> Add(HotWaitlistDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HotWaitlistDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");

            try
            {
                var item = mapper.Map<HotWaitlist>(entity);
                var newitem = await hotel_RepositoryManager.HotWaitlistRepositroy.AddAndReturn(item);

                await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = mapper.Map<HotWaitlistDto>(newitem);
                return await Result<HotWaitlistDto>.SuccessAsync(newdto, "add  Success");
            }
            catch (Exception exc)
            {
                return await Result<HotWaitlistDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }


        public Task<IResult<IEnumerable<HotWaitlist>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<HotWaitlist>>> GetAllVW(Expression<Func<HotWaitlist, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }



        public Task<IResult<HotWaitlist>> GetOneVW(Expression<Func<HotWaitlist, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id == null || Id == 0) return await Result<IResult>.FailAsync($"Idont found id:{Id}");

            try
            {
                var item = await hotel_RepositoryManager.HotWaitlistRepositroy.GetById(Id);
                item.IsDeleted = false;
                hotel_RepositoryManager.HotWaitlistRepositroy.Update(item);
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

        public async Task<IResult<HotWaitlistEditDto>> Update(HotWaitlistEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HotWaitlistEditDto>.FailAsync($"data {entity}");
            try
            {
                long Id;
                Id = entity.Id;
                var items = await hotel_RepositoryManager.HotWaitlistRepositroy.GetById(Id);
                if (items != null)
                {
                    mapper.Map(entity, items);
                    hotel_RepositoryManager.HotWaitlistRepositroy.Update(items);
                    await hotel_RepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    return await Result<HotWaitlistEditDto>.SuccessAsync(entity, "تم تعديل البيانات بنجاح");
                }
                else
                {
                    return await Result<HotWaitlistEditDto>.FailAsync($"filad the : {Id}");
                }
            }
            catch (Exception exc)
            {
                return await Result<HotWaitlistEditDto>.FailAsync($"faild Message :{exc.Message}");
            }

        }

    }
}
