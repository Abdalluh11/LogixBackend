using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;

namespace Logix.Application.Helpers.Acc
{


    public interface IGetAccountIDByCodeHelper
    {
        //Task<long> GetAccountIDByCode(long AccountType, string Code = "");
        //Task<(string, string)> GetAccountNameByID(long AccountType, long Code = 0);

    }

    public class GetAccountIDByCodeHelper : IGetAccountIDByCodeHelper
    {
        private readonly IMainServiceManager serviceManager;
        private readonly ISessionHelper _session;
        private readonly IAccRepositoryManager accRepositoryManager;
        private readonly IMainRepositoryManager mainRepositoryManager;

        public GetAccountIDByCodeHelper(IMainServiceManager serviceManager, ISessionHelper session, IAccRepositoryManager accRepositoryManager, IMainRepositoryManager mainRepositoryManager)
        {
            this.serviceManager = serviceManager;
            _session = session;
            this.accRepositoryManager = accRepositoryManager;
            this.mainRepositoryManager = mainRepositoryManager;
        }

        //public async Task<long> GetAccountIDByCode(long AccountType, string Code)
        //{
        //    try
        //    {
        //        long AccAccountID = 0;
        //        var ParentID = await accRepositoryManager.AccReferenceTypeRepository.GetOne(s => s.ParentId, x => x.ReferenceTypeId == AccountType);
        //        switch (ParentID)
        //        {
        //            case 1: // حساب
        //                {
        //                    AccAccountID = await accRepositoryManager.AccAccountsSubHelpeVwRepository.GetOne(s => s.AccAccountId, x => x.IsSub == false && x.IsActive == true && x.FacilityId == _session.FacilityId && x.AccAccountCode==Code);
        //                    break;
        //                }
        //            case 2: // 'عميل
        //                {
        //                    if (ParentID == AccountType)
        //                    {
        //                        AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.AccAccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.CusTypeId == 2);
        //                    }
        //                    else
        //                    {


        //                    }
        //                    break;
        //                }
        //            case 3: // 'مورد
        //                {
        //                    if (ParentID == AccountType)
        //                    {
        //                        AccAccountID = await mainRepositoryManager.SysCustomerRepository.GetOne(s => s.AccAccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.CusTypeId == 1);
        //                    }
        //                    else
        //                    {

        //                    }
        //                    break;
        //                }

        //            case 5: //'حساب الأصل
        //                {
        //                    if (ParentID == AccountType)

        //                    {
        //                        AccAccountID = 0;

        //                    }
        //                    else
        //                    {
        //                        AccAccountID = 0;
        //                    }
        //                    break;
        //                }



        //            case 7: //' 'صناديق
        //                {
        //                    //AccAccountID = await accRepositoryManager.AccCashOnHandRepository.GetOne(s => s.AccAccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }

        //            case 8: // 'موظف
        //                {
        //                    //AccAccountID = await accRepositoryManager.AccCashOnHandRepository.GetOne(s => s.AccAccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 9: // 'مستحقات الموظفين
        //                {
        //                    AccAccountID = await mainRepositoryManager.InvestEmployeeRepository.GetOne(s => s.AccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.EmpId == Code);
        //                    break;
        //                }
        //            case 10: // ''سلف الموظفين
        //                {
        //                    AccAccountID = 0;
        //                    break;
        //                }
        //            case 11: // 'عهدة
        //                {
        //                    AccAccountID = 0;
        //                    break;
        //                }
        //            case 15: // 'نهاية خدمة الموظفين
        //                {
        //                    AccAccountID = 0;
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
        //public async Task<(string, string)> GetAccountNameByID(long AccountType, long Code)
        //{
        //    try
        //    {

        //        string AccountName = "";
        //        string AccountCode = "";
        //        var ParentID = await accRepositoryManager.AccReferenceTypeRepository.GetOne(s => s.ParentId, x => x.ReferenceTypeId == AccountType);
        //        switch (ParentID)
        //        {
        //            case 1: // حساب
        //                {
        //                   var AccAccount = await accRepositoryManager.AccAccountsSubHelpeVwRepository.GetOne(x => x.IsSub == false && x.IsActive == true && x.FacilityId == _session.FacilityId && x.AccAccountId == Code);
        //                     AccountName = AccAccount.AccAccountName;
        //                     AccountCode = AccAccount.AccAccountCode;

        //                    break;
        //                }
        //            case 2: // 'عميل
        //                {
        //                    if (ParentID == AccountType)
        //                    {
        //                        var AccAccount = await mainRepositoryManager.SysCustomerRepository.GetOne( x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.CusTypeId == 2 &&x.Id==Code);
        //                        AccountName = AccAccount.Name;
        //                        AccountCode = AccAccount.Code;
        //                    }
        //                    else
        //                    {

        //                    }
        //                    break;
        //                }
        //            case 3: // 'مورد
        //                {
        //                    if (ParentID == AccountType)
        //                    {
        //                        var AccAccount = await mainRepositoryManager.SysCustomerRepository.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.CusTypeId == 1 && x.Id == Code);
        //                        AccountName = AccAccount.Name;
        //                        AccountCode = AccAccount.Code;
        //                    }
        //                    else
        //                    {

        //                    }
        //                    break;
        //                }

        //            case 5: //'حساب الأصل
        //                {
        //                    if (ParentID == AccountType)

        //                    {
        //                        AccountName ="";
        //                        AccountCode = "";

        //                    }
        //                    else
        //                    {
        //                        AccountName = "";
        //                        AccountCode = "";
        //                    }
        //                    break;
        //                }


        //            case 7: //' 'صناديق
        //                {
        //                    //AccAccountID = await accRepositoryManager.AccCashOnHandRepository.GetOne(s => s.AccAccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }

        //            case 8: // 'موظف
        //                {
        //                    //AccAccountID = await accRepositoryManager.AccCashOnHandRepository.GetOne(s => s.AccAccountId ?? 0, x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.Code == Code);
        //                    break;
        //                }
        //            case 9: // 'مستحقات الموظفين
        //                {
        //                    var AccAccount = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.Id == Code);
        //                    AccountName = AccAccount.EmpName;
        //                    AccountCode = AccAccount.EmpId;
        //                    break;
        //                }
        //            case 10: // ''سلف الموظفين
        //                {
        //                    AccountName = "";
        //                    AccountCode = "";
        //                    break;
        //                }
        //            case 11: // 'عهدة
        //                {
        //                    AccountName = "";
        //                    AccountCode = "";
        //                    break;
        //                }
        //            case 15: // 'نهاية خدمة الموظفين
        //                {
        //                    AccountName = "";
        //                    AccountCode = "";
        //                    break;
        //                }
        //        }

        //        return (AccountCode, AccountName);
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"=== Exp in get of {GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
        //        throw exp;
        //    }
        //}
    }



}
