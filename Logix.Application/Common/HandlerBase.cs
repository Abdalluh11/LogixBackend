using AutoMapper;

namespace Logix.Application.Common
{
    public abstract class HandlerBase(ILocalizationService localization,
                                      IMapper mapper)
    {
        protected readonly ILocalizationService _localize = localization;
        protected readonly IMapper _mapper = mapper;
    }
}
