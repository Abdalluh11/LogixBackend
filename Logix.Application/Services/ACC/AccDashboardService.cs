using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;

namespace Logix.Application.Services.ACC
{
    public class AccDashboardService : IAccDashboardService
    {
        private readonly IAccRepositoryManager accRepositoryManager;
        private readonly IMapper mapper;
        private readonly ISessionHelper session;

        public AccDashboardService(IAccRepositoryManager accRepositoryManager, IMapper mapper, ISessionHelper session)
        {
            this.accRepositoryManager = accRepositoryManager;
            this.mapper = mapper;
            this.session = session;
        }
        //public async Task<IResult<IEnumerable<AccStatisticsDto>>> GetStatistics(long facilityId, long finYearId)
        //{
        //    if(facilityId == 0 || finYearId == 0) return await Result<IEnumerable<AccStatisticsDto>>.FailAsync("خطأ, يرجى ادخال البيانات المطلوبة");
        //    try
        //    {
        //        IEnumerable<AccStatisticsDto> statisticsList = new List<AccStatisticsDto>
        //         {
        //             new AccStatisticsDto
        //             {
        //                 Color = "green",
        //                 Count = accRepositoryManager.AccJournalMasterRepository.GetCount(j=>j.FlagDelete == false && j.FacilityId == facilityId && j.FinYear == finYearId),
        //                 Icon = "icon-bar-chart",
        //                 StatusId = 4,
        //                 StatusName = "إجمالي عدد القيود",
        //                 StatusName2 = "Entries"
        //             },

        //             new AccStatisticsDto
        //             {
        //                 Color = "red",
        //                 Count = accRepositoryManager.AccJournalMasterRepository.GetCount(j=>j.FlagDelete == false && j.FacilityId == facilityId && j.FinYear == finYearId && j.StatusId ==1),
        //                 Icon = "icon-bar-chart",
        //                 StatusId = 2,
        //                 StatusName = "القيود غير المرحلة",
        //                 StatusName2 = "Entries Pending"
        //             },

        //            new AccStatisticsDto
        //             {
        //                 Color = "blue",
        //                 Count = accRepositoryManager.AccJournalMasterRepository.GetCount(j=>j.FlagDelete == false && j.FacilityId == facilityId && j.FinYear == finYearId && j.StatusId ==3),
        //                 Icon = "icon-bar-chart",
        //                 StatusId = 6,
        //                 StatusName = "القيود تحت المراجعة",
        //                 StatusName2 = "Entries under review"
        //             },

        //            new AccStatisticsDto
        //             {
        //                 Color = "yellow",
        //                 Count = accRepositoryManager.AccJournalMasterRepository.GetCount(j=>j.FlagDelete == false && j.FacilityId == facilityId && j.FinYear == finYearId && j.StatusId ==0),
        //                 Icon = "icon-bar-chart",
        //                 StatusId = 5,
        //                 StatusName = "القيود المحفوظة مؤقتاً",
        //                 StatusName2 = "Entries Temporarily saved"
        //             }

        //         };

        //        return await Result<IEnumerable<AccStatisticsDto>>.SuccessAsync( statisticsList, "");

        //    }
        //    catch(Exception ex)
        //    {
        //        return await Result<IEnumerable<AccStatisticsDto>>.FailAsync($"Exp in acc GetStatistics: {ex.Message}");
        //    }

        //}


        //public int CheckPage(long screenId)
        //{
        //    try
        //    {
        //        if (screenId == 70)
        //        {
        //            long facilityId = session.GetData<SysUser>("user").FacilityId ?? 0;
        //            long finYearId = session.GetData<long>("finYear");
        //            var count = accRepositoryManager.AccJournalMasterRepository.GetCount(j => j.FlagDelete == false && j.FacilityId == facilityId && j.FinYear == finYearId && j.StatusId == 1);
        //            return count;
        //        }

        //        return -1;
        //    }
        //    catch (Exception ex)
        //    {
        //        return -1;
        //    }
        //}

    }
}
