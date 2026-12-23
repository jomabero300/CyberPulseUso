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

public class DirectLRPVRepository : GenericRepository<DirectLRPV>, IDirectLRPVRepository
{
    private readonly ApplicationDbContext _context;

    public DirectLRPVRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }
    public override async Task<ActionResponse<IEnumerable<DirectLRPV>>> GetAsync()
    {
        var entity = await _context.Set<DirectLRPV>()
                                    .Include(x => x.DLRP)
                                    .Include(x => x.DirectGroup)
                                    .Include(x => x.Statu).AsNoTracking()
                                    .ToListAsync();
        if (entity == null)
            return new ActionResponse<IEnumerable<DirectLRPV>> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<IEnumerable<DirectLRPV>> { WasSuccess = true, Result = entity };
    }
    public override async Task<ActionResponse<DirectLRPV>> GetAsync(int id)
    {
        var entity = await _context.Set<DirectLRPV>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<DirectLRPV> { WasSuccess = true, Result = entity };
    }

    public override async Task<ActionResponse<DirectLRPV>> DeleteAsync(int id)
    {
        var entity = await _context.Set<DirectLRPV>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = "ERR001" };

        _context.Set<DirectLRPV>().Remove(entity);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectLRPV> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<DirectLRPV>>> GetAsync(PaginationDTO pagination)
    {
        IQueryable<DirectLRPV> query = _context.Set<DirectLRPV>().AsNoTracking();
        query = query.Include(x => x.Statu).Include(x => x.DLRP).Include(x => x.DirectGroup);
        if (!string.IsNullOrWhiteSpace(pagination.Filter))
        {
            var filter = pagination.Filter.Trim().ToLower();
            query = query.Where(x =>
                (x.DLRP!.Name != null && x.DLRP.Name.ToLower().Contains(filter)) ||
                (x.DirectGroup!.Name != null && x.DirectGroup.Name.ToLower().Contains(filter)) ||
                (x.Statu != null && x.Statu.Name.ToLower().Contains(filter)));
        }
        query = query.OrderBy(x => x.Id);
        return new ActionResponse<IEnumerable<DirectLRPV>>
        {
            WasSuccess = true,
            Result = await query.Paginate(pagination).ToListAsync()
        };
    }

    public async Task<ActionResponse<DirectLRPV>> AddAsync(DirectLRPVDTO entity)
    {
        var model = new DirectLRPV();
        CopyMatchingProperties(entity, model, isUpdate: false);
        _context.Set<DirectLRPV>().Add(model);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectLRPV> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<DirectLRPV>> GetComboAsync()
    {
        return await _context.Set<DirectLRPV>().AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        IQueryable<DirectLRPV> query = _context.Set<DirectLRPV>().AsNoTracking();

        query = query.Include(x => x.Statu).Include(x => x.DLRP).Include(x => x.DirectGroup);

        if (!string.IsNullOrWhiteSpace(pagination.Filter))
        {
            var filter = pagination.Filter.Trim().ToLower();
            query = query.Where(x =>
                (x.DLRP!.Name != null && x.DLRP.Name.ToLower().Contains(filter)) ||
                (x.DirectGroup!.Name != null && x.DirectGroup.Name.ToLower().Contains(filter)) ||
                (x.Statu != null && x.Statu.Name.ToLower().Contains(filter)));
        }

        var totalRecords = await query.CountAsync();
        return new ActionResponse<int> { WasSuccess = true, Result = totalRecords };
    }

    public async Task<ActionResponse<DirectLRPV>> UpdateAsync(DirectLRPVDTO entity)
    {
        var model = await _context.Set<DirectLRPV>().FindAsync(entity.Id);
        if (model == null)
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = "ERR005" };

        CopyMatchingProperties(entity, model, isUpdate: true);
        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectLRPV> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<DirectLRPV> { WasSuccess = false, Message = ex.Message };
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

    public async Task<ActionResponse<IEnumerable<DirectLRPVPivotDTO>>> GetPivotAsync()
    {
        try
        {
            var result = await _context.Database
                                    .SqlQueryRaw<DirectLRPVPivotDTO>("EXEC Lnpa.Lrpv_Pivot_Direc")
                                    .ToListAsync();

            return new ActionResponse<IEnumerable<DirectLRPVPivotDTO>>
            {
                WasSuccess = true,
                Result = result
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<IEnumerable<DirectLRPVPivotDTO>>
            {
                WasSuccess = false,
                Message = ex.Message
            };
        }
    }
}
