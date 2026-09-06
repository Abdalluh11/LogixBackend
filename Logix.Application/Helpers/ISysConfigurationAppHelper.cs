using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Domain.Main;

namespace Logix.Application.Helpers
{
    public interface ISysConfigurationAppHelper
    {
        Task<string> GetValue(long propertyId, long facilityId = 0);
        Task<SysPropertyValueDto> GetById(long propertyId, long facilityId = 0);
        Task<bool> CheckDate(string curDate);

    }



    public class SysConfigurationAppHelper : ISysConfigurationAppHelper
    {
        private readonly IMainRepositoryManager mainRepositoryManager;
        private readonly ISessionHelper _session;
        private readonly IMapper _mapper;

        public SysConfigurationAppHelper(IMainRepositoryManager mainRepositoryManager, ISessionHelper session, IMapper _mapper)
        {
            this.mainRepositoryManager = mainRepositoryManager;
            _session = session;
            this._mapper = _mapper;
        }
        public async Task<string> GetValue(long propertyId, long facilityId = 0)
        {
            try
            {
                long fId = facilityId == 0 ? _session.FacilityId : facilityId;

                if (fId == 0)
                {
                    return string.Empty;
                }

                SysPropertyValue get = await mainRepositoryManager.SysPropertyValueRepository.GetByProperty(propertyId, fId);
                return get != null ? string.IsNullOrEmpty(get.PropertyValue) ? string.Empty : get.PropertyValue : string.Empty;
            }
            catch (Exception exp)
            {
                Console.WriteLine($"=== Exp in get of {GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
                throw;
                //return string.Empty;
            }
        }

        public async Task<SysPropertyValueDto?> GetById(long propertyId, long facilityId = 0)
        {
            try
            {
                long tempFacility = facilityId;
                if (_session.FacilityId != 0)
                {
                    tempFacility = _session.FacilityId;
                    //return default;
                }

                SysPropertyValue get = await mainRepositoryManager.SysPropertyValueRepository.GetByProperty(propertyId, tempFacility);
                if (get != null)
                {
                    SysPropertyValueDto entityMap = _mapper.Map<SysPropertyValueDto>(get);
                    return entityMap;
                }

                return default;
            }
            catch (Exception exp)
            {
                Console.WriteLine($"=== Exp in get of {GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
                throw;
                //return string.Empty;
            }
        }

        public async Task<bool> CheckDate(string curDate)
        {
            bool ret;
            try
            {
                //------------------------------------نوع التقويم المعتمد
                string CalendarType = "0";
                SysPropertyValue Calendar = await mainRepositoryManager.SysPropertyValueRepository.GetByProperty(19, _session.FacilityId);
                if (Calendar != null)
                {
                    CalendarType = Calendar.PropertyValue;
                }


                int year = int.Parse(curDate[..4]);
                if (CalendarType == "1")
                {
                    if (year is >= 1900 and <= 2100)
                    {
                        ret = true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    if (year is >= 1300 and <= 1500)
                    {
                        ret = true;
                    }
                    else
                    {
                        return false;
                    }
                }

                int month = int.Parse(curDate.Substring(5, 2));
                if (month is < 1 or > 12)
                {
                    return false;
                }

                int day = int.Parse(curDate.Substring(8, 2));
                if (day is < 1 or > 31)
                {
                    return false;
                }

                if (curDate[4] != '/' || curDate[7] != '/')
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Invalid date specified", ex);
            }

            return ret;
        }
    }
}
