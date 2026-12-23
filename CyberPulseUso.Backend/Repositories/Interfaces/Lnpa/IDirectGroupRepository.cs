using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectGroupRepository
{
    Task<ActionResponse<DirectGroup>> AddAsync(DirectGroupDTO entity);
    Task<ActionResponse<DirectGroup>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectGroup>>> GetAsync();
    Task<ActionResponse<DirectGroup>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectGroup>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectGroup>> GetComboAsync(int id);
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectGroup>> UpdateAsync(DirectGroupDTO entity);
}
