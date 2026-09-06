using AutoMapper;
using Logix.Application.DTOs.Hotel;
using Logix.Domain.Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.Mapping.Hotel
{
    public class HotWelcomeKitProfile :Profile
    {
        public HotWelcomeKitProfile()
        {
            CreateMap<HotWelcomeKitDto, HotWelcomeKit>().ReverseMap();
            CreateMap<HotWelcomeKitEditDto, HotWelcomeKit>().ReverseMap();

        }
    }
}
