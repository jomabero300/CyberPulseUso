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

public class DirectOVRepository : GenericRepository<DirectOV>, IDirectOVRepository
{
    private readonly ApplicationDbContext _context;

    public DirectOVRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<ActionResponse<IEnumerable<DirectOV>>> GetAsync()
    {
        var entity = await _context.Set<DirectOV>().Include(x => x.DirectOVC).Include(x => x.Statu).Where(x=>x.StatuId==1).ToListAsync();

        return new ActionResponse<IEnumerable<DirectOV>> { WasSuccess = true, Result = entity.OrderBy(x => x.Id).ToList() };
    }
    public override async Task<ActionResponse<DirectOV>> GetAsync(int id)
    {
        var entity = await _context.Set<DirectOV>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<DirectOV> { WasSuccess = true, Result = entity };
    }

    public override async Task<ActionResponse<DirectOV>> DeleteAsync(int id)
    {
        var entity = await _context.Set<DirectOV>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = "ERR001" };

        _context.Set<DirectOV>().Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectOV> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<DirectOV>>> GetAsync(PaginationDTO pagination)
    {
        IQueryable<DirectOV> query = _context.Set<DirectOV>().AsNoTracking();
        query = query.Include(x => x.Statu);
        // El modelo no tiene una propiedad string 'Name'; se conserva el filtro recibido
        // en PaginationDTO, pero no se aplica un filtro específico del modelo.
        query = query.OrderBy(x => x.Id);
        return new ActionResponse<IEnumerable<DirectOV>>
        {
            WasSuccess = true,
            Result = await query.Paginate(pagination).ToListAsync()
        };
    }

    public async Task<ActionResponse<IEnumerable<DirectOV>>> AddAsync(List<DirectOVDTO> entity)
    {
        var model = entity.Select(x => new DirectOV
        {
            DirectOVCId = x.DirectOVCId,
            Value = x.Value,
            StatuId = x.StatuId
        }).ToList();

        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var currentRecords = await _context.Set<DirectOV>()
                                                .Where(x => x.StatuId == 1)
                                                .ExecuteUpdateAsync(settes => settes.SetProperty(x => x.StatuId, 2));

            _context.Set<DirectOV>().AddRange(model);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new ActionResponse<IEnumerable<DirectOV>> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException ex)
        {

            return new ActionResponse<IEnumerable<DirectOV>> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<IEnumerable<DirectOV>> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<ActionResponse<DirectOV>> AddAsync(DirectOVDTO entity)
    {
        var model = new DirectOV();
        CopyMatchingProperties(entity, model, isUpdate: false);
        _context.Set<DirectOV>().Add(model);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectOV> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<DirectOV>> GetComboAsync()
    {
        return await _context.Set<DirectOV>().AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        IQueryable<DirectOV> query = _context.Set<DirectOV>().AsNoTracking();
        query = query.Include(x => x.Statu);
        // El modelo no tiene una propiedad string 'Name'; se conserva el filtro recibido
        // en PaginationDTO, pero no se aplica un filtro específico del modelo.
        var totalRecords = await query.CountAsync();
        return new ActionResponse<int> { WasSuccess = true, Result = totalRecords };
    }

    public async Task<ActionResponse<DirectOV>> UpdateAsync(DirectOVDTO entity)
    {
        var model = await _context.Set<DirectOV>().FindAsync(entity.Id);
        if (model == null)
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = "ERR005" };

        CopyMatchingProperties(entity, model, isUpdate: true);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectOV> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectOV> { WasSuccess = false, Message = ex.Message };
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
