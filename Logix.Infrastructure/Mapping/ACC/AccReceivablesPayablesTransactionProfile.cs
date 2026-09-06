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
    public class AccReceivablesPayablesTransactionProfile : Profile
    {
        public AccReceivablesPayablesTransactionProfile()
        {
            CreateMap<AccReceivablesPayablesTransactionDto, AccReceivablesPayablesTransaction>().ReverseMap();
            CreateMap<AccReceivablesPayablesTransactionEditDto, AccReceivablesPayablesTransaction>().ReverseMap();

        }
    
    }
}
