using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IFacebookNewsItemRepository
{
    Task<ActionResponse<FacebookNewsItem>> AddAsync(FacebookNewsItemDTO entity);
    Task<ActionResponse<FacebookNewsItem>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<FacebookNewsItem>>> GetAsync();
    Task<ActionResponse<FacebookNewsItem>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<FacebookNewsItem>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<FacebookNewsItem>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<FacebookNewsItem>> UpdateAsync(FacebookNewsItemDTO entity);
}
