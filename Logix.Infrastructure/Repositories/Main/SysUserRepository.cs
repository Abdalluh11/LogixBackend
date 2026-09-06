using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Expressions;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysUserRepository : GenericRepository<SysUser>, ISysUserRepository
    {
        private readonly ApplicationDbContext context;

        public SysUserRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<SysUserVw>> GetUsersByEmpId(int empId, long userId)
        {
            return await context.SysUserVws.Where(u => u.EmpId == empId && u.EmpId != 0 && u.UserId != userId && u.Enable == 1 && u.Isdel == false).ToListAsync();
        }

        public async Task<SysUserVw> Login(string username, string password, long facilityId)
        {
            try
            {
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    throw new ArgumentNullException("يرجى ادخال اسم المستخدم وكلمة السر");
                }
                var getuser = await context.SysUserVws.FromSqlRaw(@"SELECT * FROM [SYS_USER_VW] WHERE USER_NAME={0} AND USER_PASSWORD={1} and isdel=0 and isagree=1 and enable=1", username, password).ToListAsync();
                //var getuser = await context.SysUserVws.Where(x=>x.UserId==1).ToListAsync();
                if (getuser == null || getuser.Count() != 1)
                {
                    throw new ArgumentException("اسم المستخدم او كلمة السر غير صحيح");
                }
                return getuser.FirstOrDefault();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<SysUserVw>> GetAllFromView(Expression<Func<SysUserVw, bool>> expression)
        {
            return await context.Set<SysUserVw>().Where(expression).AsNoTracking().ToListAsync();
        }

        public async Task<bool> DisableUserByEmpID(int empId)
        {
            try
            {
                var user = await context.Set<SysUser>().FirstOrDefaultAsync(x => x.EmpId == empId);

                if (user != null)
                {
                    user.Enable = 0;

                    await context.SaveChangesAsync();

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in DisableUserByEmpID at ({this.GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return false;
            }
        }

        public async Task<string> AddByProcedure(SysUserDto entity)
        {
            try
            {
                using (SqlConnection objCnn = new SqlConnection(context.Database.GetDbConnection().ConnectionString))
                using (SqlCommand objCmd = objCnn.CreateCommand())
                {
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.CommandText = "[SYS_USER_SP]";

                    objCmd.Parameters.AddWithValue("@USER_FULLNAME", entity.UserFullname);
                    objCmd.Parameters.AddWithValue("@USER_EMAIL", entity.Email);
                    objCmd.Parameters.AddWithValue("@USER_NAME", entity.UserName);
                    objCmd.Parameters.AddWithValue("@USER_PASSWORD", entity.StringUserPassword);

                    objCmd.Parameters.AddWithValue("@USER_TYPE_ID", entity.UserTypeId);
                    objCmd.Parameters.AddWithValue("@USER_PK_ID", entity.UserPkId);
                    objCmd.Parameters.AddWithValue("@Emp_ID", entity.EmpId);
                    objCmd.Parameters.AddWithValue("@Groups_ID", entity.GroupsId);
                    objCmd.Parameters.AddWithValue("@Facility_ID", entity.FacilityId);
                    objCmd.Parameters.AddWithValue("@Sales_Type", entity.SalesType);
                    objCmd.Parameters.AddWithValue("@Cus_ID", entity.CusId);
                    objCmd.Parameters.AddWithValue("@Sup_ID", entity.SupId);
                    objCmd.Parameters.AddWithValue("@CreatedBy", entity.CreatedBy);
                    objCmd.Parameters.AddWithValue("@Projects_ID", entity.ProjectsId);
                    objCmd.Parameters.AddWithValue("@Cand_ID", entity.CandId);
                    objCmd.Parameters.AddWithValue("@Isupdate", entity.Isupdate);
                    objCmd.Parameters.AddWithValue("@USER_TYPE2_ID", entity.UserType2Id);
                    objCmd.Parameters.AddWithValue("@CMDTYPE", 1);
                    objCmd.CommandTimeout = 600;
                    await objCnn.OpenAsync();
                    var obj = await objCmd.ExecuteScalarAsync();

                    return obj?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> GetDecryptPassword(long id)
        {
            using (var connection = new SqlConnection(context.Database.GetDbConnection().ConnectionString))
            {
                await connection.OpenAsync();

                string sql = "SELECT dbo.Sys_DECRYPT(USER_PASSWORD) FROM [SYS_USER_VW] WHERE USER_ID=@UserId";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", id);
                    string decryptedPassword = (string)command.ExecuteScalar();

                    return decryptedPassword;
                }
            }
        }

        public async Task<string> EditByProcedure(SysUserEditDto entity)
        {
            try
            {
                using (SqlConnection objCnn = new SqlConnection(context.Database.GetDbConnection().ConnectionString))
                using (SqlCommand objCmd = objCnn.CreateCommand())
                {
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.CommandText = "[SYS_USER_SP]";

                    objCmd.Parameters.AddWithValue("@USER_NAME", entity.UserName);
                    objCmd.Parameters.AddWithValue("@USER_PASSWORD", entity.StringUserPassword);
                    objCmd.Parameters.AddWithValue("@USER_FULLNAME", entity.UserFullname);
                    objCmd.Parameters.AddWithValue("@USER_EMAIL", entity.Email);

                    objCmd.Parameters.AddWithValue("@USER_PK_ID", entity.UserPkId);
                    objCmd.Parameters.AddWithValue("@USER_TYPE_ID", entity.UserTypeId);
                    objCmd.Parameters.AddWithValue("@USER_TYPE2_ID", entity.UserType2Id);
                    objCmd.Parameters.AddWithValue("@USER_ID", entity.Id);
                    objCmd.Parameters.AddWithValue("@BRANCHS_ID", entity.BranchsId);
                    objCmd.Parameters.AddWithValue("@Groups_ID", entity.GroupsId);
                    objCmd.Parameters.AddWithValue("@Dashboard_Widget", entity.DashboardWidget);
                    objCmd.Parameters.AddWithValue("@Emp_ID", entity.EmpId);
                    objCmd.Parameters.AddWithValue("@Enable", entity.Enable);
                    objCmd.Parameters.AddWithValue("@IPS", entity.Ips);
                    objCmd.Parameters.AddWithValue("@Time_From", entity.TimeFrom);
                    objCmd.Parameters.AddWithValue("@Time_To", entity.TimeTo);
                    objCmd.Parameters.AddWithValue("@Facility_ID", entity.FacilityId);
                    objCmd.Parameters.AddWithValue("@Sales_Type", entity.SalesType);
                    objCmd.Parameters.AddWithValue("@ModifiedBy", entity.ModifiedBy);
                    objCmd.Parameters.AddWithValue("@Projects_ID", entity.ProjectsId);
                    objCmd.Parameters.AddWithValue("@PermissionsOverUserId", entity.PermissionsOverUserId);
                    objCmd.Parameters.AddWithValue("@PermissionsOverCustomerGroupsId", entity.PermissionsOverCustomerGroupsId);
                    objCmd.Parameters.AddWithValue("@CMDTYPE", 2);
                    objCmd.CommandTimeout = 600;
                    await objCnn.OpenAsync();
                    var obj = await objCmd.ExecuteScalarAsync();

                    return obj?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
