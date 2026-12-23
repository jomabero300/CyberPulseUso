using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectLRPVRepository
{
    Task<ActionResponse<DirectLRPV>> AddAsync(DirectLRPVDTO entity);
    Task<ActionResponse<DirectLRPV>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectLRPV>>> GetAsync();
    Task<ActionResponse<IEnumerable<DirectLRPVPivotDTO>>> GetPivotAsync();
    Task<ActionResponse<DirectLRPV>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectLRPV>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectLRPV>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectLRPV>> UpdateAsync(DirectLRPVDTO entity);
}
