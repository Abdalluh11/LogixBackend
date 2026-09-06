using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccCertificateSettingService : IGenericQueryService<AccCertificateSettingDto, AccCertificateSetting>, IGenericWriteService<AccCertificateSettingDto, AccCertificateSettingEditDto>

    {
    }
}
