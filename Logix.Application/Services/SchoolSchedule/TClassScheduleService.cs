using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.SchoolSchedule;
using Logix.Application.Wrapper;
using Logix.Domain.SchoolSchedule;

namespace Logix.Application.Services.SchoolSchedule
{
    public class TClassScheduleService : GenericQueryService<TSchedule, TScheduleDto, TClassScheduleVw>, ITClassScheduleService
    {
        public TClassScheduleService(IQueryRepository<TSchedule> queryRepository, IMapper mapper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
        }

        public Task<IResult<TScheduleDto>> Add(TScheduleDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<TScheduleEditDto>> Update(TScheduleEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
