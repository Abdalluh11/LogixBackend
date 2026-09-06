using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;

namespace Logix.Application.Helpers.Acc
{
    public interface IGetRefranceByCodeHelper
    {
        //Task<long> GetRefranceByCode(long AccountType, string Code = "");
    }

    public class GetRefranceByCodeHelper : IGetRefranceByCodeHelper
    {
        private readonly IMainServiceManager serviceManager;
        private readonly ISessionHelper _session;
        private readonly IAccRepositoryManager accRepositoryManager;
        private readonly IMainRepositoryManager mainRepositoryManager;
        //private readonly IHrRepositoryManager hrRepositoryManager;

        public GetRefranceByCodeHelper(IMainServiceManager serviceManager, ISessionHelper session, IAccRepositoryManager accRepositoryManager, IMainRepositoryManager mainRepositoryManager)
        {
            this.serviceManager = serviceManager;
            _session = session;
            this.accRepositoryManager = accRepositoryManager;
            this.mainRepositoryManager = mainRepositoryManager;
            //this.hrRepositoryManager = hrRepositoryManager;
        }

        //public async Task<long> GetRefranceByCode(long AccountType, string Code)
        //{
        //    try
        //    {
        //        long AccAccountID = 0;
        //        var ParentID = await accRepositoryManager.AccReferenceTypeRepository.GetOne(s => s.ParentId, x => x.ReferenceTypeId == AccountType);
        //        switch (ParentID)
        //        {
        //            case 1: // حساب
        //                {
        //                    AccAccountID = await accRepositoryManager.AccAccountsSubHelpeVwRepository.GetOne(s => s.AccAccountId, x => x.IsSub == false && x.IsActive == true && x.FacilityId == _session.FacilityId &&x.AccAccountCode==Code);
        //                    break;
        //                }
        //            case 2: // 'عميل
        //                {
        //                    AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.Id, x => x.CusTypeId == 2 &&  x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 3: // 'مورد
        //                {
        //                    AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.Id, x => x.CusTypeId == 1 && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 4: // '' مشروع
        //                {
        //                    AccAccountID = 0;
        //                    break;
        //                }
        //            case 5: //''أصول ثابتة
        //                {
        //                    AccAccountID = 0;
        //                    break;
        //                }



        //            case 7: //' 'صناديق
        //                {
        //                    AccAccountID = await accRepositoryManager.AccCashOnHandRepository.GetOne(s => s.AccAccountId ??0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.Code ==int.Parse(Code));
        //                    break;
        //                }


        //            case 8: // 'مستحقات الموظفين
        //                {
        //                    AccAccountID = await mainRepositoryManager.InvestEmployeeRepository.GetOne(s => s.Id, x => x.IsDeleted == false && x.EmpId == Code);
        //                    break;
        //                }
        //            case 18: // 'الفرص
        //                {
        //                    AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.Id, x => x.CusTypeId == 4 && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 19: // 'الأعضاء
        //                {
        //                    AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.Id, x => x.CusTypeId == 6 && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 20: // 'مقاول
        //                {
        //                    AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.Id, x => x.CusTypeId == 3 && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 50: // ''طلاب
        //                {
        //                    AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.Id, x => x.CusTypeId == 10 && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }



        //        };
        //        return AccAccountID;
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"=== Exp in get of {GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
        //        throw exp;
        //    }
        //}
    }
}
