using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.InventorySection.Queries
{
    public class GetByIdInventorySectionQuery : IRequest<IResult<WhInventorySectionsVw>>
    {
        public long Id { get; set; }
        public GetByIdInventorySectionQuery(long id)
        {
            Id = id;
        }
    }
}
