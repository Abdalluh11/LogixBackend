
using Logix.Application.Wrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices
{
    public interface IGenericWriteService<TAddDto, TUpdateDto> where TAddDto : class where TUpdateDto : class
    {
        Task<IResult<TAddDto>> Add(TAddDto entity, CancellationToken cancellationToken = default);
        Task<IResult<TUpdateDto>> Update(TUpdateDto entity, CancellationToken cancellationToken = default);
        
        Task<IResult> Remove(long Id, CancellationToken cancellationToken = default);
        Task<IResult> Remove(int Id, CancellationToken cancellationToken = default);

    }
}
