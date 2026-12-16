using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectLRPRepository
{
    Task<ActionResponse<DirectLRP>> AddAsync(DirectLRPDTO entity);
    Task<ActionResponse<DirectLRP>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectLRP>>> GetAsync();
    Task<ActionResponse<DirectLRP>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectLRP>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectLRP>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectLRP>> UpdateAsync(DirectLRPDTO entity);
}
