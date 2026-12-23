using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa.Reports;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectPayrollSettlementUnitOfWork : GenericUnitOfWork<DirectPayrollSettlement>, IDirectPayrollSettlementUnitOfWork
{
    private readonly IDirectPayrollSettlementRepository _repository;

    public DirectPayrollSettlementUnitOfWork(IGenericRepository<DirectPayrollSettlement> repository, IDirectPayrollSettlementRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }

    public override async Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> GetAsync() => await _repository.GetAsync();
    public override async Task<ActionResponse<DirectPayrollSettlement>> GetAsync(int id)=>await _repository.GetAsync(id);
    public override async Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> GetAsync(PaginationDTO pagination)=>await _repository.GetAsync(pagination);
    public async Task<ActionResponse<DirectPayrollSettlement>> DeleteAsync(int id, DateTime date, string UserId) =>await _repository.DeleteAsync(id,date,UserId);

    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> AddAsync(IEnumerable<DirectPayrollSettlementDTO> entity)=>await _repository.AddAsync(entity);
    
    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlementListDTO>>> GetAsync(string Id)=>await _repository.GetAsync(Id);
    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>> GetAsync(DateTime fecha, int Id, string id)=>await _repository.GetAsync(fecha, Id, id);
    public async Task<ActionResponse<LiquidacionReportModel>> GetAsync(DateTime fecha, int Id, string id, bool esta)=>await _repository.GetAsync(fecha,Id, id, esta);
    public async Task<IEnumerable<DirectPayrollSettlement>> GetComboAsync()=>await _repository.GetComboAsync();
    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>> GetLiqAsync(int id, int Id, string UserId) => await _repository.GetLiqAsync(id, Id, UserId);
    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)=>await _repository.GetTotalRecordsAsync(pagination);
    public async Task<ActionResponse<List<DirectPayrollSettlement>>> UpdateAsync(List<DirectPayrollSettlementDTO> entity)=>await _repository.UpdateAsync(entity);

    public async Task<ActionResponse<PayrollDashboardDTO>> GetDirectDashboardAsync(string userId)=>await _repository.GetDirectDashboardAsync(userId);
}