using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Gene;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Gene;
using CyberPulseUso.Shared.Entities.Gene;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Gene;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Gene;

public class SupportRequestUnitOfWork : GenericUnitOfWork<SupportRequest>, ISupportRequestUnitOfWork
{
    private readonly ISupportRequestRepository _repository;

    public SupportRequestUnitOfWork(IGenericRepository<SupportRequest> repository, ISupportRequestRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }

    public override Task<ActionResponse<SupportRequest>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<SupportRequest>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<SupportRequest>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<SupportRequest>> AddAsync(SupportRequestDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<SupportRequest>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<SupportRequest>> UpdateAsync(SupportRequestDTO entity) => _repository.UpdateAsync(entity);
}

