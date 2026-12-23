using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;

public interface IDirectLRPOVUnitOfWork
{
    Task<ActionResponse<IEnumerable<DirectLRPOV>>> AddAsync(List<DirectLRPOVDTO> entity, bool indEsta);
    Task<ActionResponse<DirectLRPOV>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectLRPOV>>> GetAsync();
    Task<ActionResponse<DirectLRPOV>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectLRPOV>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectLRPOV>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectLRPOV>> UpdateAsync(DirectLRPOVDTO entity);
}
