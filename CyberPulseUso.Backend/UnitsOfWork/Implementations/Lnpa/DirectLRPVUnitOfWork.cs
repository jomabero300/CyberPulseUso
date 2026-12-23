using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectLRPVUnitOfWork : GenericUnitOfWork<DirectLRPV>, IDirectLRPVUnitOfWork
{
    private readonly IDirectLRPVRepository _repository;

    public DirectLRPVUnitOfWork(IGenericRepository<DirectLRPV> repository, IDirectLRPVRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }
    public override async Task<ActionResponse<IEnumerable<DirectLRPV>>> GetAsync() => await _repository.GetAsync();
    public async Task<ActionResponse<IEnumerable<DirectLRPVPivotDTO>>> GetPivotAsync()=>await _repository.GetPivotAsync();
    public override Task<ActionResponse<DirectLRPV>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectLRPV>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectLRPV>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<DirectLRPV>> AddAsync(DirectLRPVDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<DirectLRPV>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectLRPV>> UpdateAsync(DirectLRPVDTO entity) => _repository.UpdateAsync(entity);

}
