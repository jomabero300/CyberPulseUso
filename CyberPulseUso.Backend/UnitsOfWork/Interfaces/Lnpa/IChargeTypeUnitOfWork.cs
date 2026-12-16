using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;

public interface IChargeTypeUnitOfWork
{
    Task<ActionResponse<ChargeType>> AddAsync(ChargeTypeDTO entity);
    Task<ActionResponse<ChargeType>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<ChargeType>>> GetAsync();
    Task<ActionResponse<ChargeType>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<ChargeType>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<ChargeType>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<ChargeType>> UpdateAsync(ChargeTypeDTO entity);
}