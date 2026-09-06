using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;

using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysDynamicAttributeRepository : GenericRepository<SysDynamicAttribute>, ISysDynamicAttributeRepository
    {
        private readonly ApplicationDbContext context;
        private readonly ISessionHelper session;
        public SysDynamicAttributeRepository(ApplicationDbContext context, ISessionHelper session) : base(context)
        {
            this.context = context;
            this.session = session;
        }

        public async Task<SysDynamicAttribute> RemoveUsingProcedure(long id)
        {
            var item = await context.SysDynamicAttributes.SingleOrDefaultAsync(t => t.Id == id);
            if (item != null)
            {
                item.IsDeleted = true;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                context.SaveChanges();
                return item;
            }
            throw new Exception("CustomException: No row affected");
        }

        public async Task<SysDynamicAttribute> UpdateUsingProcedure(SysDynamicAttributeEditDto obj)
        {
            var existingAttribute = context.SysDynamicAttributes.Find(obj.DynamicAttributeId);
            if (existingAttribute != null)
            {
                existingAttribute.ScreenId = obj.ScreenId;
                existingAttribute.DataTypeId = obj.DataTypeId ?? 0;
                existingAttribute.AttributeName = obj.AttributeName;
                existingAttribute.SortOrder = obj.SortOrder ?? 0;
                existingAttribute.Required = obj.Required;
                existingAttribute.LookUpCatagoriesId = obj.LookUpCatagoriesId ?? 0;
                existingAttribute.ModifiedBy = session.UserId;
                existingAttribute.ModifiedOn = DateTime.Now;
                existingAttribute.DefaultValue = obj.DefaultValue;
                existingAttribute.MaxLength = obj.MaxLength;
                existingAttribute.TableId = obj.TableId ?? 0;
                existingAttribute.AttributeName2 = obj.AttributeName2;
                existingAttribute.StepId = obj.StepId ?? 0;

                context.SaveChanges();
                var newobj = await context.SysDynamicAttributes.SingleOrDefaultAsync(t => t.Id == obj.Id);
                return newobj;
            }
            throw new Exception("CustomException: No row affected");
        }
    }
}
