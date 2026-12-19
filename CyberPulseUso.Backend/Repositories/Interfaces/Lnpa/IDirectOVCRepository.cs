using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectOVCRepository
{
    Task<ActionResponse<DirectOVC>> AddAsync(DirectOVCDTO entity);
    Task<ActionResponse<DirectOVC>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectOVC>>> GetAsync();
    Task<ActionResponse<DirectOVC>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectOVC>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectOVC>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectOVC>> UpdateAsync(DirectOVCDTO entity);
}
