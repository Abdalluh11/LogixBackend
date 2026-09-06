using AutoMapper;
using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.Mapping.ACC
{
    public class AccAccountProfile: Profile
    {
        public AccAccountProfile()
        {
            CreateMap<AccAccountDto, AccAccount>().ReverseMap();
            CreateMap<AccAccountEditDto, AccAccount>().ReverseMap();
            CreateMap<AccAccountEditDto, AccAccountDto>().ReverseMap();
          ;
        }
    }
    
}
