using CyberPulseUso.Backend.Data;
using CyberPulseUso.Backend.Helpers;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CyberPulseUso.Backend.Repositories.Implementations.Lnpa;

public class DirectLRPOVRepository : GenericRepository<DirectLRPOV>, IDirectLRPOVRepository
{
    private readonly ApplicationDbContext _context;

    public DirectLRPOVRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<ActionResponse<IEnumerable<DirectLRPOV>>> GetAsync()
    {
        var entity = await _context.Set<DirectLRPOV>().Include(x => x.DLRP).AsNoTracking().Where(x=>x.StatuId==1).ToListAsync();
        return new ActionResponse<IEnumerable<DirectLRPOV>> { WasSuccess = true, Result = entity.OrderBy(x => x.Id).ToList() };
    }
    public override async Task<ActionResponse<DirectLRPOV>> GetAsync(int id)
    {
        var entity = await _context.Set<DirectLRPOV>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectLRPOV> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<DirectLRPOV> { WasSuccess = true, Result = entity };
    }

    public override async Task<ActionResponse<DirectLRPOV>> DeleteAsync(int id)
    {
        var entity = await _context.Set<DirectLRPOV>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectLRPOV> { WasSuccess = false, Message = "ERR001" };

        _context.Set<DirectLRPOV>().Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectLRPOV> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<DirectLRPOV> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<DirectLRPOV>>> GetAsync(PaginationDTO pagination)
    {
        IQueryable<DirectLRPOV> query = _context.Set<DirectLRPOV>().AsNoTracking();
        query = query.Include(x => x.Statu);
                // El modelo no tiene una propiedad string 'Name'; se conserva el filtro recibido
        // en PaginationDTO, pero no se aplica un filtro específico del modelo.
        query = query.OrderBy(x => x.Id);
        return new ActionResponse<IEnumerable<DirectLRPOV>>
        {
            WasSuccess = true,
            Result = await query.Paginate(pagination).ToListAsync()
        };
    }

    public async Task<ActionResponse<IEnumerable<DirectLRPOV>>> AddAsync(List<DirectLRPOVDTO> entity,bool indEsta)
    {
        try
        {
            await using var transaction=await _context.Database.BeginTransactionAsync();


            var model=entity.Select(x=>new DirectLRPOV { 
                DLRPId=x.DLRPId,
                StatuId=x.StatuId,
                Value=x.Value
            }).ToList();

            if(indEsta)
            {
                var currentRecords = await _context.Set<DirectLRPOV>()
                                                    .Where(x => x.StatuId == 1)
                                                    .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.StatuId, 2));

                _context.Set<DirectLRPOV>().AddRange(model);

                await _context.SaveChangesAsync();
            }

            await _context.Database.ExecuteSqlRawAsync("EXEC Lnpa.GenerateDirectLRPVs");

            await transaction.CommitAsync();

            return new ActionResponse<IEnumerable<DirectLRPOV>> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException ex)
        {

            return new ActionResponse<IEnumerable<DirectLRPOV>> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<IEnumerable<DirectLRPOV>> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<DirectLRPOV>> GetComboAsync()
    {
        return await _context.Set<DirectLRPOV>().AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        IQueryable<DirectLRPOV> query = _context.Set<DirectLRPOV>().AsNoTracking();
        query = query.Include(x => x.Statu);
                // El modelo no tiene una propiedad string 'Name'; se conserva el filtro recibido
        // en PaginationDTO, pero no se aplica un filtro específico del modelo.
        var totalRecords = await query.CountAsync();
        return new ActionResponse<int> { WasSuccess = true, Result = totalRecords };
    }

    public async Task<ActionResponse<DirectLRPOV>> UpdateAsync(DirectLRPOVDTO entity)
    {
        var model = await _context.Set<DirectLRPOV>().FindAsync(entity.Id);
        if (model == null)
            return new ActionResponse<DirectLRPOV> { WasSuccess = false, Message = "ERR005" };

        CopyMatchingProperties(entity, model, isUpdate: true);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectLRPOV> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectLRPOV> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectLRPOV> { WasSuccess = false, Message = ex.Message };
        }
    }

    private static void CopyMatchingProperties(object source, object target, bool isUpdate)
    {
        var sourceProperties = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var targetProperties = target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var sourceProperty in sourceProperties)
        {
            if (!sourceProperty.CanRead || sourceProperty.Name == "Id")
                continue;

            var targetProperty = targetProperties.FirstOrDefault(p =>
                p.Name == sourceProperty.Name && p.CanWrite &&
                p.PropertyType.IsAssignableFrom(sourceProperty.PropertyType));

            if (targetProperty == null)
                continue;

            var value = sourceProperty.GetValue(source);
            if (isUpdate && value == null && Nullable.GetUnderlyingType(sourceProperty.PropertyType) != null)
                continue;

            targetProperty.SetValue(target, value);
        }
    }
}
