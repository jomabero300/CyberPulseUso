using CyberPulseUso.Shared.Entities.Gene;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Gene;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Gene;

public interface ISupportRequestRepository
{
    Task<ActionResponse<SupportRequest>> AddAsync(SupportRequestDTO entity);
    Task<ActionResponse<SupportRequest>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<SupportRequest>>> GetAsync();
    Task<ActionResponse<SupportRequest>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<SupportRequest>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<SupportRequest>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<SupportRequest>> UpdateAsync(SupportRequestDTO entity);
}