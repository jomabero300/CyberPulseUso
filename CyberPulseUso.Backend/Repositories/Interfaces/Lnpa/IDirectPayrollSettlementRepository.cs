using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa.Reports;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectPayrollSettlementRepository
{
    Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> AddAsync(IEnumerable<DirectPayrollSettlementDTO> entity);
    Task<ActionResponse<DirectPayrollSettlement>> DeleteAsync(int id, DateTime date, string UserId);
    Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> GetAsync();
    Task<ActionResponse<DirectPayrollSettlement>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectPayrollSettlement>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<List<DirectPayrollSettlement>>> UpdateAsync(List<DirectPayrollSettlementDTO> entity);

    Task<ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>> GetLiqAsync(int id, int Id, string UserId);
    Task<ActionResponse<IEnumerable<DirectPayrollSettlementListDTO>>> GetAsync(string Id);
    Task<ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>> GetAsync(DateTime fecha, int Id, string id);
    Task<ActionResponse<LiquidacionReportModel>> GetAsync(DateTime fecha, int Id, string id, bool esta);

    ////dasboard
    Task<ActionResponse<PayrollDashboardDTO>> GetDirectDashboardAsync(string userId);
    //Task<ActionResponse<DirectPayrollDashboardDTO>> GetAdminDashboardAsync();
}
