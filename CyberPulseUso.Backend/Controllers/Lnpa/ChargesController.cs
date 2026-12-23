using CyberPulseUso.Backend.Controllers.Gene;
using CyberPulseUso.Backend.Helpers;
using CyberPulseUso.Backend.Helpers.Reports.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberPulseUso.Backend.Controllers.Lnpa;

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[ApiController]
[Route("api/[controller]")]
public class ChargesController : GenericController<Charge>
{
    private readonly IChargeUnitOfWork _modelUnitOfWork;
    private readonly IWebHostEnvironment _env;
    public ChargesController(IGenericUnitOfWork<Charge> unitOfWork, IChargeUnitOfWork modelUnitOfWork, IWebHostEnvironment env)
        : base(unitOfWork)
    {
        _modelUnitOfWork = modelUnitOfWork;
        _env = env;
    }

    public override async Task<IActionResult> GetAsync(int id)
    {
        var response = await _modelUnitOfWork.GetAsync(id);
        return response.WasSuccess ? Ok(response.Result) : BadRequest(response.Message);
    }

    [HttpGet("paginated")]
    public override async Task<IActionResult> GetAsync([FromQuery] PaginationDTO pagination)
    {
        var response = await _modelUnitOfWork.GetAsync(pagination);
        return response.WasSuccess ? Ok(response.Result) : BadRequest(response.Message);
    }

    [HttpDelete("full/{id:int}")]
    public override async Task<IActionResult> DeleteAsync(int id)
    {
        var response = await _modelUnitOfWork.DeleteAsync(id);
        return response.WasSuccess ? Ok(response.Result) : BadRequest(response.Message);
    }

    [HttpPost("full")]
    public async Task<IActionResult> PostAsync([FromBody] ChargeDTO entity)
    {
        var response = await _modelUnitOfWork.AddAsync(entity);
        return response.WasSuccess ? Ok(response.Result) : BadRequest(response.Message);
    }

    [HttpPut("full")]
    public async Task<IActionResult> PutAsync([FromBody] ChargeDTO entity)
    {
        var response = await _modelUnitOfWork.UpdateAsync(entity);
        return response.WasSuccess ? Ok(response.Result) : BadRequest(response.Message);
    }

    [HttpGet("TotalRecordsPaginated")]
    public async Task<IActionResult> GetTotalRecordsAsync([FromQuery] PaginationDTO pagination)
    {
        var response = await _modelUnitOfWork.GetTotalRecordsAsync(pagination);

        if (response.WasSuccess)
        {
            return Ok(response.Result);
        }
        return BadRequest();
    }

    [HttpGet("Combo/{indiEsta:bool}")]
    public async Task<IActionResult> GetComboAsync(bool indiEsta)
    {
        //if(User.IsInRole("Dire"))
        //    return Ok(await _modelUnitOfWork.GetComboAsync(true));
        //else
        //    return Ok(await _modelUnitOfWork.GetComboAsync()); 

        return Ok(await _modelUnitOfWork.GetComboAsync(indiEsta));

    }

    [HttpGet("Report/{type}")]
    public async Task<IActionResult> GetAsync(string type)
    {
        var response = await _modelUnitOfWork.GetAsync();

        if (!response.WasSuccess)
        {
            return BadRequest(response.Message);
        }
        if (response.Result == null || !response.Result.Any())
        {
            return BadRequest("No hay datos para generar el reporte.");
        }
        if (type.ToLower() == "pdf")
        {
            string rutaPath = _env.WebRootPath;

            var pdf = ChargeReport.ChargePdf([.. response.Result], rutaPath);

            return File(pdf, "application/pdf", "CargosPdf.pdf");
        }
        else
        {
            var excelData = response.Result.Select(x => new ChargeExcelDTO
            {
                Codigo = x.Id,
                Cargo = x.Name,
                Grupo = x.Group?.Name,
                Estado=x.Statu?.Name
            }).ToList();

            byte[] fileBytes = GeneExcel.GenerarReporte(excelData, "Cargos");
            string nombreArchivo = $"Cargos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            return File(fileBytes, contentType, nombreArchivo);
        }
    }
}