using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;

namespace CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;

public interface IDirectPayrollConceptRepository
{
    Task<ActionResponse<DirectPayrollConcept>> AddAsync(DirectPayrollConceptDTO entity);
    Task<ActionResponse<DirectPayrollConcept>> DeleteAsync(int id);
    Task<ActionResponse<IEnumerable<DirectPayrollConcept>>> GetAsync();
    Task<ActionResponse<DirectPayrollConcept>> GetAsync(int id);
    Task<ActionResponse<IEnumerable<DirectPayrollConcept>>> GetAsync(PaginationDTO pagination);
    Task<IEnumerable<DirectPayrollConcept>> GetComboAsync();
    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);
    Task<ActionResponse<DirectPayrollConcept>> UpdateAsync(DirectPayrollConceptDTO entity);
}
