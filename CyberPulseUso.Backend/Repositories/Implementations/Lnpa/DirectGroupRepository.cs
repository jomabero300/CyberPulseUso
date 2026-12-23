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

public class DirectGroupRepository : GenericRepository<DirectGroup>, IDirectGroupRepository
{
    private readonly ApplicationDbContext _context;

    public DirectGroupRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<ActionResponse<IEnumerable<DirectGroup>>> GetAsync()
    {
        var entity = await _context.Set<DirectGroup>().Include(x=>x.Statu).AsNoTracking()
            .ToListAsync();
        if (entity == null)
            return new ActionResponse<IEnumerable<DirectGroup>> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<IEnumerable<DirectGroup>> { WasSuccess = true, Result = entity };

    }
    public override async Task<ActionResponse<DirectGroup>> GetAsync(int id)
    {
        var entity = await _context.Set<DirectGroup>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<DirectGroup> { WasSuccess = true, Result = entity };
    }

    public override async Task<ActionResponse<DirectGroup>> DeleteAsync(int id)
    {
        var entity = await _context.Set<DirectGroup>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = "ERR001" };

        _context.Set<DirectGroup>().Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectGroup> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<DirectGroup>>> GetAsync(PaginationDTO pagination)
    {
        IQueryable<DirectGroup> query = _context.Set<DirectGroup>().AsNoTracking();
        query = query.Include(x => x.Statu);
                if (!string.IsNullOrWhiteSpace(pagination.Filter))
        {
            var filter = pagination.Filter.Trim().ToLower();
            query = query.Where(x =>
                (x.Name != null && x.Name.ToLower().Contains(filter)) ||
                (x.Statu != null && x.Statu.Name.ToLower().Contains(filter)));
        }
        query = query.OrderBy(x => x.Name);
        return new ActionResponse<IEnumerable<DirectGroup>>
        {
            WasSuccess = true,
            Result = await query.Paginate(pagination).ToListAsync()
        };
    }

    public async Task<ActionResponse<DirectGroup>> AddAsync(DirectGroupDTO entity)
    {
        var model = new DirectGroup();
        CopyMatchingProperties(entity, model, isUpdate: false);
        _context.Set<DirectGroup>().Add(model);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectGroup> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<DirectGroup>> GetComboAsync(int id)
    {
        int[] ids = id switch
        {
            70 => [2, 3, 4],
            75 => [1, 3, 4],
            81 => [1, 2, 4],
            _ => []
        };

        if(id==87)
        {
            return await _context.Set<DirectGroup>().AsNoTracking()
                .Where(x=>x.Id>3)
                .OrderBy(x => x.Id).ToListAsync();
        } else
        {
            return await _context.Set<DirectGroup>().AsNoTracking()
                .Where(x => !ids.Contains(x.Id) )
                .OrderBy(x => x.Id).ToListAsync();

        }
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        IQueryable<DirectGroup> query = _context.Set<DirectGroup>().AsNoTracking();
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

    public async Task<ActionResponse<DirectGroup>> UpdateAsync(DirectGroupDTO entity)
    {
        var model = await _context.Set<DirectGroup>().FindAsync(entity.Id);
        if (model == null)
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = "ERR005" };

        CopyMatchingProperties(entity, model, isUpdate: true);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectGroup> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectGroup> { WasSuccess = false, Message = ex.Message };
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
