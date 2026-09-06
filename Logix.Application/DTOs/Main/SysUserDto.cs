using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;
using Logix.Domain.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.Main
{
    public class SysUserfilterDto
    {

        [CustomDisplay("branch", "Common")]
        public long? BranchId { get; set; }
        [CustomDisplay("Enable2FA", "Main")]
        public int? Enable { get; set; }

        [CustomDisplay("GGroup", "Main")]

        public string? GroupsId { get; set; }
        [StringLength(50)]
        public string? UserFullname { get; set; }
        [CustomDisplay("Emp", "Main")]
        public string? EmpCode { get; set; }
    }
    public class SysUserDto
    {
        public long Id { get; set; }
        [CustomDisplay("Username", "Main")]
        [CustomRequired]
        public string UserName { get; set; } = null!;
        [CustomRequired]
        public string? StringUserPassword { get; set; } //password insert by user

        [CustomDisplay("Password", "Main")]

        public byte[]? UserPassword { get; set; } //encrypt password

        [StringLength(50)]
        public string? UserFullname { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? Email { get; set; }
        public long? UserPkId { get; set; }
        [CustomDisplay("UserType", "Main")]
        public int? UserTypeId { get; set; }
        public long? UserType2Id { get; set; }
        [StringLength(2500)]
        [CustomDisplay("GGroup", "Main")]
        [RequiredDDL(0)]
        public string? GroupsId { get; set; }
        [CustomDisplay("branch", "Common")]
        public string? BranchsId { get; set; }
        public string? EmpCode { get; set; }

        [CustomDisplay("Emp", "Main")]
        public int? EmpId { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("CompanyFacility", "Main")]
        public long? FacilityId { get; set; }
        public long? CusId { get; set; }
        public int? SalesType { get; set; }
        public string? ProjectsId { get; set; }
        public string? AccTransfer { get; set; }
        public bool? Isupdate { get; set; }
        [CustomDisplay("Enable2FA", "Main")]
        public int? Enable { get; set; }
        public bool? Isdel { get; set; }
        public bool? IsDeleted { get; set; }

        public long? SupId { get; set; }
        public long? CreatedBy { get; set; }
        public long? CandId { get; set; }
    }

    public class SysUserEditDto
    {
        public long Id { get; set; }
        [CustomDisplay("Username", "Main")]
        [CustomRequired]
        public string UserName { get; set; } = null!;
        [CustomRequired]
        public string? StringUserPassword { get; set; } //password insert by user

        [CustomDisplay("Password", "Main")]

        //public byte[]? UserPassword { get; set; } //encrypt password

        [StringLength(50)]
        public string? UserFullname { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? Email { get; set; }
        public long? UserPkId { get; set; }
        [CustomDisplay("UserType", "Main")]
        public int? UserTypeId { get; set; }
        public long? UserType2Id { get; set; }
        [StringLength(2500)]
        [CustomDisplay("GGroup", "Main")]
        [RequiredDDL(0)]
        public string? GroupsId { get; set; }
        [CustomDisplay("branch", "Common")]
        public string? BranchsId { get; set; }
        public string? EmpCode { get; set; }

        [CustomDisplay("Emp", "Main")]
        public int? EmpId { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("CompanyFacility", "Main")]
        public long? FacilityId { get; set; }
        public long? CusId { get; set; }
        public int? SalesType { get; set; }
        public string? ProjectsId { get; set; }
        public string? AccTransfer { get; set; }
        public bool? Isupdate { get; set; }
        [CustomDisplay("Enable2FA", "Main")]
        public int? Enable { get; set; }

        public long? SupId { get; set; }
        public long? CandId { get; set; }
        public long? ModifiedBy { get; set; }
        public string? DashboardWidget { get; set; }
        public string? Ips { get; set; }
        public TimeSpan? TimeFrom { get; set; }
        public TimeSpan? TimeTo { get; set; }

        public string? PermissionsOverUserId { get; set; }

        public string? PermissionsOverCustomerGroupsId { get; set; }

        //for check when edit user
        public int? PreviousEnable { get; set; }
        public long? PreviousUserType2Id { get; set; }
    }

    public class SysUserFilterDto
    {
        public long Id { get; set; }
        public long? BranchId { get; set; }
        [StringLength(50)]
        public string? UserFullname { get; set; }
        public int? Enable { get; set; }
        public string? GroupsId { get; set; }
        public string? EmpCode { get; set; }
        public long? FacilityId { get; set; }
        public int? UserTypeId { get; set; }
        public string? UserName { get; set; }

        //
        public string? UserEmail { get; set; }
        public string? BraName { get; set; }
        public bool EnableChkbx { get; set; }
        public string? GroupName { get; set; }
        public string? lastLogin { get; set; }
    }

    public class SysUserLoginTimeDto
    {
        public long Id { get; set; }
        public string? Ips { get; set; }
        public string? TimeFrom { get; set; }/* = default;*/
        public string? TimeTo { get; set; }

        //for display
        public string? UserName { get; set; }
        public string? EmpCode { get; set; }
    }

    public class UserNameAndEmpCodeDto
    {
        public long UserId { get; set; }
        public string? UserName { get; set; }
        public string? EmpCode { get; set; }
    }

    public class SysPropertyVM
    {
        public long PermissionId { get; set; }
        public long? PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public bool? Allow { get; set; }
        public string? Value { get; set; }
    }

    public class PackageVM
    {
        public string? Proprty { get; set; }
        public long Quantity { get; set; }
        public long Used { get; set; }
    }
}