using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class DirectPayrollConceptUnitOfWork : GenericUnitOfWork<DirectPayrollConcept>, IDirectPayrollConceptUnitOfWork
{
    private readonly IDirectPayrollConceptRepository _repository;

    public DirectPayrollConceptUnitOfWork(IGenericRepository<DirectPayrollConcept> repository, IDirectPayrollConceptRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }

    public override async Task<ActionResponse<IEnumerable<DirectPayrollConcept>>> GetAsync() => await _repository.GetAsync();
    public override Task<ActionResponse<DirectPayrollConcept>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<DirectPayrollConcept>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<DirectPayrollConcept>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<DirectPayrollConcept>> AddAsync(DirectPayrollConceptDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<DirectPayrollConcept>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<DirectPayrollConcept>> UpdateAsync(DirectPayrollConceptDTO entity) => _repository.UpdateAsync(entity);
}
