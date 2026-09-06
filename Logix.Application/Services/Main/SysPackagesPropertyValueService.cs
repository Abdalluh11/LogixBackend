using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysPackagesPropertyValueService : GenericQueryService<SysPackagesPropertyValue, SysPackagesPropertyValueDto>, ISysPackagesPropertyValueService
    {
        public SysPackagesPropertyValueService(IQueryRepository<SysPackagesPropertyValue> queryRepository, IMapper mapper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
        }

        public Task<IResult<IEnumerable<SysPackagesPropertyValue>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<SysPackagesPropertyValue>>> GetAllVW(Expression<Func<SysPackagesPropertyValue, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<SysPackagesPropertyValue>> GetOneVW(Expression<Func<SysPackagesPropertyValue, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
