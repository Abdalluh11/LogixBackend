using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Domain.HR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.HR;
using Logix.Application.Wrapper;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.Application.Services.HR
{
    public class HrHolidayService : GenericQueryService<HrHoliday, HrHolidayDto, HrHolidayVw>, IHrHolidayService
    {
        private readonly IHRepositoryManager hRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public HrHolidayService(IQueryRepository<HrHoliday> queryRepository, IHRepositoryManager hRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {


            this.hRepositoryManager = hRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }

        public async Task<IResult<HrHolidayDto>> Add(HrHolidayDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<HrHolidayDto>.FailAsync($"Error in Add of the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<HrHoliday>(entity);
                var newitem = await hRepositoryManager.HrHolidayRepository.AddAndReturn(item);

                await hRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var newdto = _mapper.Map<HrHolidayDto>(newitem);
                return await Result<HrHolidayDto>.SuccessAsync(newdto, "add sucssed");
            }
            catch (Exception exc)
            {
                return await Result<HrHolidayDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public Task<IResult<HrHolidayEditDto>> GetEditID(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id == null)
            {
                return await Result.FailAsync($"faild found data {Id},Maaseg{Id}");
            }

            try
            {
                var remov = await hRepositoryManager.HrHolidayRepository.GetById(Id);
                remov.IsDeleted = false;
                var tt = _mapper.Map<HrHoliday>(remov);
                hRepositoryManager.HrHolidayRepository.Update(tt);
                await hRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result.SuccessAsync("Access");

            }
            catch (Exception exc)
            {
                return await Result.FailAsync(exc.ToString());
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        //public async Task<IResult<HrHolidayEditDto>> GtById(long Id, CancellationToken cancellationToken = default)
        //{
        //    if (Id == null) return await Result<HrHolidayEditDto>.FailAsync("filed paramr found");
        //    try
        //    {
        //        var data = hRepositoryManager.HrHolidayRepository.GetById(Id);
        //        var eidtdto = _mapper.Map<HrHolidayEditDto>(data);
        //        await Result<HrHolidayEditDto>.SuccessAsync(eidtdto, "sucssed");
        //    }catch(Exception exc)
        //    {
        //        await Result<HrHolidayEditDto>.FailAsync($"field{Id}, Meesage:{ exc.Message}");
        //    }



        //}

        public async Task<IResult<HrHolidayEditDto>> Update(HrHolidayEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<HrHolidayEditDto>.FailAsync("not update ");

            try
            {
                long Id = 0;
                Id = entity.HolidayId;
                var item = await hRepositoryManager.HrHolidayRepository.GetById(Id);
                if (item != null)
                {
                    _mapper.Map(entity, item);

                    hRepositoryManager.HrHolidayRepository.Update(item);
                    await hRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    var result = _mapper.Map<HrHolidayEditDto>(item);
                    return await Result<HrHolidayEditDto>.SuccessAsync(result);
                }
                else
                {
                    return await Result<HrHolidayEditDto?>.FailAsync("Massge falid");
                }


            }
            catch (Exception exc)
            {
                return await Result<HrHolidayEditDto>.FailAsync($"EXp{entity} ,Meesage {exc.Message}");
            }


        }

        Task<IResult<IEnumerable<HrHolidayVw>>> IHrHolidayService.GetEditID(long Id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        //{

        //}
    }
}
