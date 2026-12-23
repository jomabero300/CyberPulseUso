using CyberPulseUso.Backend.Data;
using CyberPulseUso.Backend.Helpers;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa.Reports;
using CyberPulseUso.Shared.Responses;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CyberPulseUso.Backend.Repositories.Implementations.Lnpa;

public class DirectPayrollSettlementRepository : GenericRepository<DirectPayrollSettlement>, IDirectPayrollSettlementRepository
{
    private readonly ApplicationDbContext _context;

    public DirectPayrollSettlementRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<ActionResponse<DirectPayrollSettlement>> GetAsync(int id)
    {
        var entity = await _context.Set<DirectPayrollSettlement>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            return new ActionResponse<DirectPayrollSettlement> { WasSuccess = false, Message = "ERR001" };
        return new ActionResponse<DirectPayrollSettlement> { WasSuccess = true, Result = entity };
    }

    public async Task<ActionResponse<DirectPayrollSettlement>> DeleteAsync(int id, DateTime date, string UserId)
    {
        var start = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Kind);
        var end = start.AddSeconds(1);

        var entity = await _context.Set<DirectPayrollSettlement>().AsNoTracking()
            .Where(x => x.ChargeId == id && x.UserId==UserId &&x.Date >= start && x.Date < end)
            .ToListAsync();


        if (entity == null)
            return new ActionResponse<DirectPayrollSettlement> { WasSuccess = false, Message = "ERR001" };

        _context.Set<DirectPayrollSettlement>().RemoveRange(entity);

        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<DirectPayrollSettlement> { WasSuccess = true, Message = "Success" };
        }
        catch (Exception)
        {
            return new ActionResponse<DirectPayrollSettlement> { WasSuccess = false, Message = "ERR002" };
        }
    }

    public override async Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> GetAsync(PaginationDTO pagination)
    {

        var query = GetGroupedQuery(pagination);

        query = query
            .OrderByDescending(x => x.Date)
            .ThenBy(x => x.ChargeId)
            .ThenBy(x => x.UserId);

        var result = await query
            .Paginate(pagination)
            .ToListAsync();


        return new ActionResponse<IEnumerable<DirectPayrollSettlement>>
        {
            WasSuccess = true,
            Result = result
        };
    }

    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlement>>> AddAsync(IEnumerable<DirectPayrollSettlementDTO> entity)
    {
        var model = new List<DirectPayrollSettlement>();
        
        CopyMatchingProperties(entity, model, isUpdate: false);

        await _context.AddRangeAsync(model);

        try
        {
            await _context.SaveChangesAsync();

            return new ActionResponse<IEnumerable<DirectPayrollSettlement>> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<IEnumerable<DirectPayrollSettlement>> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<IEnumerable<DirectPayrollSettlement>> { WasSuccess = false, Message = ex.Message };
        }
    }

    public async Task<IEnumerable<DirectPayrollSettlement>> GetComboAsync()
    {
        return await _context.Set<DirectPayrollSettlement>().AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        var query = GetGroupedQuery(pagination);

        var totalRecords = await query.CountAsync();

        return new ActionResponse<int>
        {
            WasSuccess = true,
            Result = totalRecords
        };
    }

    public async Task<ActionResponse<List<DirectPayrollSettlement>>> UpdateAsync(List<DirectPayrollSettlementDTO> entity)
    {

        var firstEntity = entity.FirstOrDefault();
        if (firstEntity == null)
            return new ActionResponse<List<DirectPayrollSettlement>> { WasSuccess = false, Message = "ERR005" };

        var model = await _context.Set<DirectPayrollSettlement>().Where(
            x => x.ChargeId == firstEntity.ChargeId &&
            x.UserId == firstEntity.UserId &&
            x.Date.Year == firstEntity.Date.Year &&
            x.Date.Month == firstEntity.Date.Month &&
            x.Date.Day == firstEntity.Date.Day &&
            x.Date.Hour == firstEntity.Date.Hour &&
            x.Date.Minute == firstEntity.Date.Minute
            ).ToListAsync();

        if (model == null || model.Count() == 0)
            return new ActionResponse<List<DirectPayrollSettlement>> { WasSuccess = false, Message = "ERR005" };

        var entityDict = entity.ToDictionary(x => x.Id);
        foreach (var item in model)
        {
            if (entityDict.TryGetValue(item.Id, out var match))
            {
                item.Amount = match.Amount;
                item.AccruedValue = match.AccruedValue;
                item.DeductedValue = match.DeductedValue;
            }
        }

        _context.UpdateRange(model);

        try
        {
            await _context.SaveChangesAsync();
            return new ActionResponse<List<DirectPayrollSettlement>> { WasSuccess = true, Result = model };
        }
        catch (DbUpdateException)
        {
            return new ActionResponse<List<DirectPayrollSettlement>> { WasSuccess = false, Message = "ERR003" };
        }
        catch (Exception ex)
        {
            return new ActionResponse<List<DirectPayrollSettlement>> { WasSuccess = false, Message = ex.Message };
        }
    }

    private static void CopyMatchingProperties<TSource, TTarget>(IEnumerable<TSource> source, ICollection<TTarget> target, bool isUpdate) where TTarget : new()
    {
        if (source == null || target == null)
            return;

        target.Clear();

        foreach (var sourceItem in source)
        {
            var targetItem = new TTarget();

            CopyMatchingProperties(sourceItem!, targetItem!, isUpdate);

            target.Add(targetItem);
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


    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>> GetLiqAsync(int id,int Id,string UserId)
    {
        DateTime date = DateTime.UtcNow;

        var resultado = await (
           from v in _context.Set<DirectLRPV>().AsNoTracking()
           join c in _context.Set<DirectPayrollConcept>().AsNoTracking()
               on v.DLRPId equals c.DLRPId
           where v.DirectGroupId == id && v.StatuId == 1
           select new
           {
               c.Id,
               c.Name,
               v.Value
           }
       ).ToListAsync();

        var resultadoResto = await _context.Set<DirectPayrollConcept>().AsNoTracking().Where(x => x.DLRPId == null)
            .Select(x=>new 
            { 
                x.Id,
                x.Name,
                Value = 0d
            })
            .ToListAsync();

        var unionOrdenada = resultado
                            .Concat(resultadoResto)
                            .OrderBy(x => x.Id)
                            .DistinctBy(x => x.Id)
                            .ToList();

        var list= unionOrdenada.Select(x=>new DirectPayrollSettlementDTO { 
            Id= 0,
            Date= date,
            UserId= UserId,
            ChargeId=Id,
            DirectPayrollConceptId= x.Id,
            Name=x.Name,
            Amount=0,
            UnitValue=x.Value,
            AccruedValue=0,
            DeductedValue=0,
            StatuId=1
        }).ToList();

        // 1. Sumar el UnitValue de los conceptos 1 y 2
        //double valorTotal = list
        //    .Where(x => x.DirectPayrollConceptId == 1 || x.DirectPayrollConceptId == 2)
        //    .Sum(x => x.UnitValue);
        //var concept5 = list.FirstOrDefault(x => x.DirectPayrollConceptId == 5);
        //if (concept5 != null)
        //{
        //    // Usamos sufijos 'm' si UnitValue es de tipo decimal para evitar divisiones de enteros/dobles
        //    concept5.UnitValue = (valorTotal) / (7 * 0.75);
        //}

        /*Valores por defectos 
        Retención En La Fuente (Verf Desprendible)
        Aporte Salud 4 % (Ley)
        Aporte Pension 4 % (Ley)
        Descuento Cuota Sindical 2 %
        Descuento Solidaridad 2 % */

        var concept19 = list.FirstOrDefault(x => x.DirectPayrollConceptId == 19);

        if (concept19 != null)
        {
            concept19.Amount = 2;
        }

        var concept20 = list.FirstOrDefault(x => x.DirectPayrollConceptId == 20);

        if (concept20 != null)
        {
            // Usamos sufijos 'm' si UnitValue es de tipo decimal para evitar divisiones de enteros/dobles
            concept20.Amount = 4;
        }
        var concept21 = list.FirstOrDefault(x => x.DirectPayrollConceptId == 21);

        if (concept21 != null)
        {
            // Usamos sufijos 'm' si UnitValue es de tipo decimal para evitar divisiones de enteros/dobles
            concept21.Amount = 4;
        }
        var concept22 = list.FirstOrDefault(x => x.DirectPayrollConceptId == 22);

        if (concept22 != null)
        {
            // Usamos sufijos 'm' si UnitValue es de tipo decimal para evitar divisiones de enteros/dobles
            concept22.Amount = 2;
        }
        var concept23 = list.FirstOrDefault(x => x.DirectPayrollConceptId == 23);

        if (concept23 != null)
        {
            // Usamos sufijos 'm' si UnitValue es de tipo decimal para evitar divisiones de enteros/dobles
            concept23.Amount = 2;
        }


        return new ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>
        {
            WasSuccess = true,
            Result = list
        };

    }

    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlementListDTO>>> GetAsync(string Id)
    {
        var _model = await _context.DirectPayrollSettlements.AsNoTracking().Include(x => x.Charge).Include(x => x.User)
            .Where(p => p.UserId == Id)
            .GroupBy(p => new { p.Date, p.UserId, p.User!.FullName, p.Charge!.Name, p.ChargeId })
            .Select(g => new
            {
                Date = g.Key.Date,
                UserId = g.Key.UserId,
                UserName = g.Key.FullName,
                ChargeId = g.Key.ChargeId,
                ChargeName = g.Key.Name,
                TotalPagar = g.Sum(p => p.AccruedValue) - g.Sum(p => p.DeductedValue)
            })
            .OrderByDescending(x => x.Date)
            .ToListAsync();

        var result = _model.Select(x => new DirectPayrollSettlementListDTO
        {
            Date = x.Date,
            UserId = x.UserId,
            UserName = x.UserName,
            ChargeId = x.ChargeId,
            ChargeName = x.ChargeName,
            TotaltotalToPay = x.TotalPagar
        }).ToList();

        return new ActionResponse<IEnumerable<DirectPayrollSettlementListDTO>>
        {
            WasSuccess = true,
            Result = result.ToList()
        };

    }

    public async Task<ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>> GetAsync(DateTime fecha, int Id, string id)
    {
        var _datos=await _context.DirectPayrollSettlements.Include(x=>x.DirectPayrollConcept).Include(x=>x.Statu)
                                                    .Where(x=>
                                                    x.ChargeId == Id &&
                                                    x.Date.Year == fecha.Year &&
                                                    x.Date.Month == fecha.Month &&
                                                    x.Date.Day == fecha.Day &&
                                                    x.Date.Hour == fecha.Hour &&
                                                    x.Date.Minute == fecha.Minute &&
                                                    x.UserId == id)
                                                    .ToListAsync();
        var result = _datos.Select(x => new DirectPayrollSettlementDTO
        {
            Id= x.Id,
            Date= x.Date,
            UserId= x.UserId,
            ChargeId= x.ChargeId,
            DirectPayrollConceptId= x.DirectPayrollConceptId,
            Name=x.DirectPayrollConcept!.Name,
            Amount=x.Amount,
            UnitValue=x.UnitValue,
            AccruedValue=x.AccruedValue,
            DeductedValue=x.DeductedValue,
            StatuId= x.StatuId,
            
        }).ToList();

        return new ActionResponse<IEnumerable<DirectPayrollSettlementDTO>>
        {
            WasSuccess = true,
            Result = result.OrderBy(x => x.DirectPayrollConceptId).ToList()
        };


    }

    public async Task<ActionResponse<LiquidacionReportModel>> GetAsync(DateTime fecha, int Id, string id, bool esta)
    {
        var _result = await _context.DirectPayrollSettlements
                                .Include(x=>x.DirectPayrollConcept)
                                .Include(x=>x.User).ThenInclude(x=>x!.Charge)
                                .Include(x=>x.User).ThenInclude(x=>x!.DirectGroup)
                                .Include(x=>x.Statu)
                    .Where(x =>
                    x.ChargeId == Id &&
                    x.Date.Year == fecha.Year &&
                    x.Date.Month == fecha.Month &&
                    x.Date.Day == fecha.Day &&
                    x.Date.Hour == fecha.Hour &&
                    x.Date.Minute == fecha.Minute &&
                    x.UserId == id)
                    .ToListAsync();
        if (_result.Count == 0)
        {
            return new ActionResponse<LiquidacionReportModel>
            {
                WasSuccess = false,
                Message = "No se encontraron registros para generar la liquidación."
            };
        }
        var result = new LiquidacionReportModel()
        {
            Cargo = _result.First().User!.Charge!.Name!,
            Fecha = _result.First().Date,
            Grupo = _result.First().User!.DirectGroup!.Name!,
            RealizadoPor = $"{_result.First().User!.FirstName} {_result.First().User!.LastName}",
            RetencionFuente = 2,
            RetencionSaludPension = 1,
            Items = _result.Select(x => new ItemLiquidacion
            {
                PayrollConceptId = x.DirectPayrollConceptId,
                Cantidad = x.Amount,
                Concepto = x.DirectPayrollConcept!.Name!,
                ValorUnitario = x.UnitValue,
                Deducido = x.DeductedValue,
                DevengadoTotal = x.AccruedValue
            }).ToList()
        };
        return new ActionResponse<LiquidacionReportModel>
        {
            WasSuccess = true,
            Result = result
        };
    }

    private IQueryable<DirectPayrollSettlement> GetGroupedQuery(PaginationDTO pagination)
    {
        IQueryable<DirectPayrollSettlement> query = _context.DirectPayrollSettlements
            .AsNoTracking();

        // Filtrar por trabajador cuando corresponda.
        if (!string.IsNullOrWhiteSpace(pagination.Email))
        {
            query = query.Where(x => x.UserId == pagination.Email);
        }

        // Aplicar filtro.
        if (!string.IsNullOrWhiteSpace(pagination.Filter))
        {
            var filter = pagination.Filter.Trim();

            if (DateTime.TryParse(filter, out DateTime date))
            {
                var startDate = date.Date;
                var endDate = startDate.AddDays(1);

                query = query.Where(x =>
                    x.Date >= startDate &&
                    x.Date < endDate);
            }
            else
            {
                query = query.Where(x =>
                    (x.Charge != null &&
                     x.Charge.Name != null &&
                     x.Charge.Name.Contains(filter)) ||

                    (x.User != null &&
                     x.User.FirstName != null &&
                     x.User.FirstName.Contains(filter)) ||

                    (x.User != null &&
                     x.User.LastName != null &&
                     x.User.LastName.Contains(filter))
                );
            }
        }

        // Agrupar las liquidaciones.
        var groupedQuery = query
            .GroupBy(x => new
            {
                x.Date,
                x.ChargeId,
                x.UserId
            })
            .Select(g => new DirectPayrollSettlement
            {
                Id = 0,
                Date = g.Key.Date,
                UserId = g.Key.UserId,
                ChargeId = g.Key.ChargeId,
                DirectPayrollConceptId = 0,
                Amount = 0,
                UnitValue = 0,

                AccruedValue = g.Sum(p => p.AccruedValue),
                DeductedValue = g.Sum(p => p.DeductedValue),

                Charge = g.First().Charge,
                User = g.First().User
            });

        return groupedQuery;
    }
    public Task<ActionResponse<PayrollDashboardDTO>> GetDirectDashboardAsync(string userId)
    {
        var query = _context.DirectPayrollSettlements
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        return BuildDashboardAsync(query);
    }

    private async Task<ActionResponse<PayrollDashboardDTO>> BuildDashboardAsync(IQueryable<DirectPayrollSettlement> query)
    {
        try
        {
            var today = DateTime.Today;
            var startDate = new DateTime(today.Year, 1, 1);
            var endDate = today.AddDays(1);

            query = query.Where(x =>
                x.Date >= startDate &&
                x.Date < endDate &&
                x.Statu != null &&
                x.Statu.Name == "Activo");

            var totalAccrued = await query
                .SumAsync(x => (double?)x.AccruedValue) ?? 0;

            var totalDeducted = await query
                .SumAsync(x => (double?)x.DeductedValue) ?? 0;

            var settlementCount = await query.CountAsync();

            var workerCount = await query
                .Where(x => x.UserId != null)
                .Select(x => x.UserId)
                .Distinct()
                .CountAsync();

            var monthlyResults = await query
                .GroupBy(x => new
                {
                    x.Date.Year,
                    x.Date.Month
                })
                .Select(g => new PayrollDashboardMonthlyDTO
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    AccruedValue = g.Sum(x => x.AccruedValue),
                    DeductedValue = g.Sum(x => x.DeductedValue),
                    NetValue = g.Sum(x => x.AccruedValue - x.DeductedValue)
                })
                .ToListAsync();

            // Incluye también los meses sin liquidaciones.
            var monthlyData = Enumerable.Range(1, today.Month)
                .Select(month =>
                {
                    var data = monthlyResults.FirstOrDefault(x =>
                        x.Year == today.Year && x.Month == month);

                    return data ?? new PayrollDashboardMonthlyDTO
                    {
                        Year = today.Year,
                        Month = month,
                        AccruedValue = 0,
                        DeductedValue = 0,
                        NetValue = 0
                    };
                })
                .ToList();

            var recentSettlements = await query
                .GroupBy(x => new
                {
                    x.ChargeId,
                    Date = x.Date.Date,
                    ChargeName = x.Charge != null
                        ? x.Charge.Name
                        : string.Empty
                })
                .Select(g => new PayrollDashboardRecentDTO
                {
                    Id = g.Min(x => x.Id),
                    Date = g.Key.Date,
                    UserName = string.Empty,
                    ChargeName = g.Key.ChargeName,
                    AccruedValue = g.Sum(x => x.AccruedValue),
                    DeductedValue = g.Sum(x => x.DeductedValue),
                    NetValue = g.Sum(x => x.AccruedValue)
                              - g.Sum(x => x.DeductedValue)
                })
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Id)
                .Take(10)
                .ToListAsync();

            var dashboard = new PayrollDashboardDTO
            {
                TotalAccrued = totalAccrued,
                TotalDeducted = totalDeducted,
                TotalNet = totalAccrued - totalDeducted,
                SettlementCount = settlementCount,
                WorkerCount = workerCount,
                MonthlyData = monthlyData,
                RecentSettlements = recentSettlements
            };

            return new ActionResponse<PayrollDashboardDTO>
            {
                WasSuccess = true,
                Result = dashboard
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<PayrollDashboardDTO>
            {
                WasSuccess = false,
                Message = ex.Message
            };
        }
    }

}
