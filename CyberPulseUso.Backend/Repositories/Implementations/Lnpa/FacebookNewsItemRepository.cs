using CyberPulseUso.Backend.Data;
using CyberPulseUso.Backend.Helpers;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Responses;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CyberPulseUso.Backend.Repositories.Implementations.Lnpa;

public class FacebookNewsItemRepository : GenericRepository<FacebookNewsItem>, IFacebookNewsItemRepository
{
    private readonly ApplicationDbContext _context;

    public FacebookNewsItemRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }
    public override async Task<ActionResponse<IEnumerable<FacebookNewsItem>>> GetAsync()
    {
        var entity = await _context.Set<FacebookNewsItem>().AsNoTracking()
            .OrderByDescending(x=>x.Id).Take(5)
            .ToListAsync();

        return new ActionResponse<IEnumerable<FacebookNewsItem>> { WasSuccess = true, Result = entity };
    }
    public override async Task<ActionResponse<FacebookNewsItem>> GetAsync(int id)
    {
        var entity = await _context.Set<FacebookNewsItem>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<FacebookNewsItem> { WasSuccess = true, Result = entity };
    }

    public override async Task<ActionResponse<FacebookNewsItem>> DeleteAsync(int id)
    {
        var entity = await _context.Set<FacebookNewsItem>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = "ERR001" };

        _context.Set<FacebookNewsItem>().Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<FacebookNewsItem> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<FacebookNewsItem>>> GetAsync(PaginationDTO pagination)
    {
        IQueryable<FacebookNewsItem> query = _context.Set<FacebookNewsItem>().AsNoTracking();
                // El modelo no tiene una propiedad string 'Name'; se conserva el filtro recibido
        // en PaginationDTO, pero no se aplica un filtro específico del modelo.
        query = query.OrderBy(x => x.Id);
        return new ActionResponse<IEnumerable<FacebookNewsItem>>
        {
            WasSuccess = true,
            Result = await query.Paginate(pagination).ToListAsync()
        };
    }

    public async Task<ActionResponse<FacebookNewsItem>> AddAsync(FacebookNewsItemDTO entity)
    {
        var total=await _context.FacebookNewsItems.CountAsync();
        if(total>=5)
        {
            var oldest = await _context.FacebookNewsItems.OrderBy(x => x.Id).FirstOrDefaultAsync();
            if (oldest != null)
                _context.FacebookNewsItems.Remove(oldest);
        }

        var model = new FacebookNewsItem();

        CopyMatchingProperties(entity, model, isUpdate: false);

        _context.Set<FacebookNewsItem>().Add(model);

        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<FacebookNewsItem> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<FacebookNewsItem>> GetComboAsync()
    {
        return await _context.Set<FacebookNewsItem>().AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        IQueryable<FacebookNewsItem> query = _context.Set<FacebookNewsItem>().AsNoTracking();
                // El modelo no tiene una propiedad string 'Name'; se conserva el filtro recibido
        // en PaginationDTO, pero no se aplica un filtro específico del modelo.
        var totalRecords = await query.CountAsync();
        return new ActionResponse<int> { WasSuccess = true, Result = totalRecords };
    }

    public async Task<ActionResponse<FacebookNewsItem>> UpdateAsync(FacebookNewsItemDTO entity)
    {
        var model = await _context.Set<FacebookNewsItem>().FindAsync(entity.Id);
        if (model == null)
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = "ERR005" };

        CopyMatchingProperties(entity, model, isUpdate: true);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<FacebookNewsItem> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<FacebookNewsItem> { WasSuccess = false, Message = ex.Message };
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
