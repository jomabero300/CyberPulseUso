using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa.Reports;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;

public interface IPayrollSettlementUnitOfWork
{
    Task<ActionResponse<IEnumerable<PayrollSettlement>>> AddAsync(IEnumerable<PayrollSettlementDTO> entity);
    Task<ActionResponse<PayrollSettlement>> DeleteAsync(int id, DateTime date, string UserId);
    Task<ActionResponse<IEnumerable<PayrollSettlement>>> GetAsync();
    Task<ActionResponse<PayrollSettlement>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<PayrollSettlement>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<PayrollSettlement>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    //Task<ActionResponse<PayrollSettlement>> UpdateAsync(PayrollSettlementDTO entity);
    Task<ActionResponse<List<PayrollSettlement>>> UpdateAsync(List<PayrollSettlementDTO> entity);
    Task<ActionResponse<IEnumerable<PayrollSettlementDTO>>> GetLiqAsync(int id,string Id);
    Task<ActionResponse<IEnumerable<PayrollSettlementDTO>>> GetAsync(DateTime fecha, int Id, string id);
    Task<ActionResponse<LiquidacionReportModel>> GetAsync(DateTime fecha, int Id, string id, bool esta);

    //dasboard
    Task<ActionResponse<PayrollDashboardDTO>> GetWorkerDashboardAsync(string userId);
    Task<ActionResponse<PayrollDashboardDTO>> GetAdminDashboardAsync();
}
