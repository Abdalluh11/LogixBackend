using AutoMapper;
using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Infrastructure.Mapping.ACC
{
    public  class AccJournalMasterStatusProfile:Profile
    {
     public AccJournalMasterStatusProfile()
        {
            CreateMap<AccJournalMasterStatusDto, AccJournalMasterStatus>().ReverseMap();
            CreateMap<AccJournalMasterStatusEditDto, AccJournalMasterStatus>().ReverseMap();

        }
    }
}