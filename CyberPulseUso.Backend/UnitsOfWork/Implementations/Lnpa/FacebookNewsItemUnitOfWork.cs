using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class FacebookNewsItemUnitOfWork : GenericUnitOfWork<FacebookNewsItem>, IFacebookNewsItemUnitOfWork
{
    private readonly IFacebookNewsItemRepository _repository;

    public FacebookNewsItemUnitOfWork(IGenericRepository<FacebookNewsItem> repository, IFacebookNewsItemRepository modelRepository)
        : base(repository)
    {
        _repository = modelRepository;
    }
    public override async Task<ActionResponse<IEnumerable<FacebookNewsItem>>> GetAsync() => await _repository.GetAsync();

    public override Task<ActionResponse<FacebookNewsItem>> GetAsync(int id) => _repository.GetAsync(id);
    public override Task<ActionResponse<IEnumerable<FacebookNewsItem>>> GetAsync(PaginationDTO pagination) => _repository.GetAsync(pagination);
    public override Task<ActionResponse<FacebookNewsItem>> DeleteAsync(int id) => _repository.DeleteAsync(id);
    public Task<ActionResponse<FacebookNewsItem>> AddAsync(FacebookNewsItemDTO entity) => _repository.AddAsync(entity);
    public Task<IEnumerable<FacebookNewsItem>> GetComboAsync() => _repository.GetComboAsync();
    public Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination) => _repository.GetTotalRecordsAsync(pagination);
    public Task<ActionResponse<FacebookNewsItem>> UpdateAsync(FacebookNewsItemDTO entity) => _repository.UpdateAsync(entity);
}
