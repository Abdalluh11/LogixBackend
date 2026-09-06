using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.Common;

namespace Logix.Application.Interfaces.IServices
{
    public interface IDDLService
    {
        Task<List<DDLItem<TValue>>> GetDDL<T, TValue>(string valueProperty, string nameProperty, Expression<Func<T, bool>> where) where T : class;
    }
}
