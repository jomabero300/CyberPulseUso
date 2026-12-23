using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectGroupUnitOfWork : GenericUnitOfWork<DirectGroup>, IDirectGroupUnitOfWork
{
    private readonly IDirectGroupRepository _repository;

    public DirectGroupUnitOfWork(IGenericRepository<DirectGroup> repository, IDirectGroupRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }

    public override async Task<ActionResponse<IEnumerable<DirectGroup>>> GetAsync() => await _repository.GetAsync();
    public override Task<ActionResponse<DirectGroup>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectGroup>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectGroup>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<DirectGroup>> AddAsync(DirectGroupDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<DirectGroup>> GetComboAsync(int id) => _repository.GetComboAsync(id);
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectGroup>> UpdateAsync(DirectGroupDTO entity) => _repository.UpdateAsync(entity);
}
