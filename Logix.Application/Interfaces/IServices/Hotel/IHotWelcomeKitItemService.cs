using Logix.Application.DTOs.Hotel;
using Logix.Domain.Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices.Hotel
{
    public interface IHotWelcomeKitItemService : IGenericQueryService<HotWelcomeKitItemDto>, IGenericWriteService<HotWelcomeKitItemDto, HotWelcomeKitItemEditDto>
    {
      
    }
}
