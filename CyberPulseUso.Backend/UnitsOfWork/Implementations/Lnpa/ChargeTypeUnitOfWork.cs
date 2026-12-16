using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;

public class ChargeTypeUnitOfWork : GenericUnitOfWork<ChargeType>, IChargeTypeUnitOfWork
{
    private IChargeTypeRepository _repository;

    public ChargeTypeUnitOfWork(IGenericRepository<ChargeType> repository, IChargeTypeRepository modelRepository) : base(repository)
    {
        _repository = modelRepository;
    }

    public override async Task<ActionResponse<IEnumerable<ChargeType>>> GetAsync() => await _repository.GetAsync();
    public override async Task<ActionResponse<ChargeType>> GetAsync(int id)=>await _repository.GetAsync(id);
    public override async Task<ActionResponse<ChargeType>> DeleteAsync(int id)=>await _repository.DeleteAsync(id);
    public override async Task<ActionResponse<IEnumerable<ChargeType>>> GetAsync(PaginationDTO pagination)=>await _repository.GetAsync(pagination);

    public async Task<ActionResponse<ChargeType>> AddAsync(ChargeTypeDTO entity)=> await _repository.AddAsync(entity);
    public async Task<IEnumerable<ChargeType>> GetComboAsync()=> await _repository.GetComboAsync();
    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)=> await _repository.GetTotalRecordsAsync(pagination);
    public async Task<ActionResponse<ChargeType>> UpdateAsync(ChargeTypeDTO entity)=>await _repository.UpdateAsync(entity);
}