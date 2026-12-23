using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectLRPOVUnitOfWork : GenericUnitOfWork<DirectLRPOV>, IDirectLRPOVUnitOfWork
{
    private readonly IDirectLRPOVRepository _repository;

    public DirectLRPOVUnitOfWork(IGenericRepository<DirectLRPOV> repository, IDirectLRPOVRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }

    public override async Task<ActionResponse<IEnumerable<DirectLRPOV>>> GetAsync()=>await _repository.GetAsync();
    public override Task<ActionResponse<DirectLRPOV>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectLRPOV>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectLRPOV>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<IEnumerable<DirectLRPOV>>> AddAsync(List<DirectLRPOVDTO> entity, bool indEsta) => _repository.AddAsync(entity,indEsta);
    public Task<IEnumerable<DirectLRPOV>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectLRPOV>> UpdateAsync(DirectLRPOVDTO entity) => _repository.UpdateAsync(entity);
}
