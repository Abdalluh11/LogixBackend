using Logix.Application.DTOs.Hotel;
using Logix.Application.Services;
using Logix.Domain.Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices.Hotel
{
    public interface IHotWelcomeKitService : IGenericQueryService<HotWelcomeKitDto>, IGenericWriteService<HotWelcomeKitDto, HotWelcomeKitEditDto>
    {

    }
}
