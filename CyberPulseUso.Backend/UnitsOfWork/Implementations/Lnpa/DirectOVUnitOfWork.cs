using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectOVUnitOfWork : GenericUnitOfWork<DirectOV>, IDirectOVUnitOfWork
{
    private readonly IDirectOVRepository _repository;

    public DirectOVUnitOfWork(IGenericRepository<DirectOV> repository, IDirectOVRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }
    public override async Task<ActionResponse<IEnumerable<DirectOV>>> GetAsync() => await _repository.GetAsync();
    public override Task<ActionResponse<DirectOV>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectOV>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectOV>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<DirectOV>> AddAsync(DirectOVDTO entity) => _repository.AddAsync(entity);
    public async Task<ActionResponse<IEnumerable<DirectOV>>> AddAsync(List<DirectOVDTO> entity)=> await _repository.AddAsync(entity);
    public Task<IEnumerable<DirectOV>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectOV>> UpdateAsync(DirectOVDTO entity) => _repository.UpdateAsync(entity);

}
