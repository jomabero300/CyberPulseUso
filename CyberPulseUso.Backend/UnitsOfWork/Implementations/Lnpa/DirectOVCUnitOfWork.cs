using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectOVCUnitOfWork : GenericUnitOfWork<DirectOVC>, IDirectOVCUnitOfWork
{
    private readonly IDirectOVCRepository _repository;

    public DirectOVCUnitOfWork(IGenericRepository<DirectOVC> repository, IDirectOVCRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }

    public override Task<ActionResponse<DirectOVC>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectOVC>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectOVC>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<DirectOVC>> AddAsync(DirectOVCDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<DirectOVC>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectOVC>> UpdateAsync(DirectOVCDTO entity) => _repository.UpdateAsync(entity);
}
