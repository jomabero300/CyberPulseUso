using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectLRPUnitOfWork : GenericUnitOfWork<DirectLRP>, IDirectLRPUnitOfWork
{
    private readonly IDirectLRPRepository _repository;

    public DirectLRPUnitOfWork(IGenericRepository<DirectLRP> repository, IDirectLRPRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }
    public override async Task<ActionResponse<IEnumerable<DirectLRP>>> GetAsync() => await _repository.GetAsync();
    public override Task<ActionResponse<DirectLRP>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectLRP>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectLRP>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<DirectLRP>> AddAsync(DirectLRPDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<DirectLRP>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectLRP>> UpdateAsync(DirectLRPDTO entity) => _repository.UpdateAsync(entity);
}
