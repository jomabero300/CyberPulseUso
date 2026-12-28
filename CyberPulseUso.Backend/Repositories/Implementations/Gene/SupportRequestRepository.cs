using CyberPulseUso.Backend.Data;
using CyberPulseUso.Backend.Helpers;
using CyberPulseUso.Backend.Repositories.Interfaces.Gene;
using CyberPulseUso.Shared.Entities.Gene;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Gene;
using CyberPulseUso.Shared.Responses;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CyberPulseUso.Backend.Repositories.Implementations.Gene;

public class SupportRequestRepository : GenericRepository<SupportRequest>, ISupportRequestRepository
{
    private readonly ApplicationDbContext _context;

    public SupportRequestRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<ActionResponse<SupportRequest>> GetAsync(int id)
    {
        var entity = await _context.Set<SupportRequest>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<SupportRequest> { WasSuccess = true, Result = entity };
    }

    public override async Task<ActionResponse<SupportRequest>> DeleteAsync(int id)
    {
        var entity = await _context.Set<SupportRequest>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = "ERR001" };

        _context.Set<SupportRequest>().Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<SupportRequest> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<SupportRequest>>> GetAsync(PaginationDTO pagination)
    {
        IQueryable<SupportRequest> query = _context.Set<SupportRequest>().AsNoTracking();
        query = query.Include(x => x.Statu);
        if (!string.IsNullOrWhiteSpace(pagination.Filter))
        {
            var filter = pagination.Filter.Trim().ToLower();
            query = query.Where(x =>
                (x.Name != null && x.Name.ToLower().Contains(filter)) ||
                (x.Statu != null && x.Statu.Name.ToLower().Contains(filter)));
        }
        query = query.OrderBy(x => x.Name);
        return new ActionResponse<IEnumerable<SupportRequest>>
        {
            WasSuccess = true,
            Result = await query.Paginate(pagination).ToListAsync()
        };
    }

    public async Task<ActionResponse<SupportRequest>> AddAsync(SupportRequestDTO entity)
    {
        var model = new SupportRequest();
        CopyMatchingProperties(entity, model, isUpdate: false);
        _context.Set<SupportRequest>().Add(model);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<SupportRequest> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<SupportRequest>> GetComboAsync()
    {
        return await _context.Set<SupportRequest>().AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        IQueryable<SupportRequest> query = _context.Set<SupportRequest>().AsNoTracking();
        query = query.Include(x => x.Statu);
        if (!string.IsNullOrWhiteSpace(pagination.Filter))
        {
            var filter = pagination.Filter.Trim().ToLower();
            query = query.Where(x =>
                (x.Name != null && x.Name.ToLower().Contains(filter)) ||
                (x.Statu != null && x.Statu.Name.ToLower().Contains(filter)));
        }
        var totalRecords = await query.CountAsync();
        return new ActionResponse<int> { WasSuccess = true, Result = totalRecords };
    }

    public async Task<ActionResponse<SupportRequest>> UpdateAsync(SupportRequestDTO entity)
    {
        var model = await _context.Set<SupportRequest>().FindAsync(entity.Id);
        if (model == null)
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = "ERR005" };

        CopyMatchingProperties(entity, model, isUpdate: true);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<SupportRequest> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<SupportRequest> { WasSuccess = false, Message = ex.Message };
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