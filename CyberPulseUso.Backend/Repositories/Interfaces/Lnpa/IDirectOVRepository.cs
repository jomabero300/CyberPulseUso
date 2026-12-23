using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectOVRepository
{
    Task<ActionResponse<DirectOV>> AddAsync(DirectOVDTO entity);
    Task<ActionResponse<IEnumerable<DirectOV>>> AddAsync(List<DirectOVDTO> entity);
    Task<ActionResponse<DirectOV>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectOV>>> GetAsync();
    Task<ActionResponse<DirectOV>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectOV>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectOV>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectOV>> UpdateAsync(DirectOVDTO entity);
}
