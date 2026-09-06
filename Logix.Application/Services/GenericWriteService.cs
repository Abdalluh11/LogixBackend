using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;

namespace Logix.Application.Services
{
    public class GenericWriteService<TAddDto, TUpdateDto> : IGenericWriteService<TAddDto, TUpdateDto> where TAddDto : class where TUpdateDto : class
    {
        public Task<IResult<TAddDto>> Add(TAddDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<TUpdateDto>> Update(TUpdateDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
