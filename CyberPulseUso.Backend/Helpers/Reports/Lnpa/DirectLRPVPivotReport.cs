using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;

namespace CyberPulseUso.Backend.Helpers.Reports.Lnpa;

public class DirectLRPVPivotReport
{
    public static byte[] DLRPVPdf(List<DirectLRPVDTO> entity, string rutaPath)
    {
        var columns = new List<ColumnDefinitionPdf<DirectLRPVDTO>>
        {
            new() { Header = "Código", FixedWidth = 50, ValueSelector = c => c.Id.ToString(), Align = TextAlign.Center, HeaderAlign = TextAlign.Center },
            new() { Header = "Descripción", RelativeWidth = 1, ValueSelector = c => c.DLRP!.Name! },
            new() { Header = "Grupo", FixedWidth = 50, ValueSelector = c => c.DirectGroup!.Name!, Align = TextAlign.Center, HeaderAlign = TextAlign.Center },
            new() { Header = "Fecha", FixedWidth = 50, ValueSelector = c => c.Date.ToString("yyyy-MM-dd"), Align = TextAlign.Center, HeaderAlign = TextAlign.Center },
            new() { Header = "Valor", FixedWidth = 50, ValueSelector = c => c.Value.ToString("N2"), Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Estado", FixedWidth = 50, ValueSelector = c => c.Statu!.Name!, Align = TextAlign.Center, HeaderAlign = TextAlign.Center }
        };
        return PdfReportBuilder.GeneratePdf(entity, rutaPath, "Parámetros de Remuneración laboral - Valor", columns);
    }

    public static byte[] DLRPVPivotPdf(List<DirectLRPVPivotDTO> entity, string rutaPath)
    {
        var columns = new List<ColumnDefinitionPdf<DirectLRPVPivotDTO>>
        {
            new() { Header = "Código", FixedWidth = 40, ValueSelector = c => c.DLRPId.ToString(), Align = TextAlign.Center, HeaderAlign = TextAlign.Center },
            new() { Header = "Descripción", RelativeWidth = 2, ValueSelector = c => c.Name },

            new() { Header = "Grupo VI", RelativeWidth = 1, ValueSelector = c => c.GroupIV?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo III", RelativeWidth = 1, ValueSelector = c => c.GroupIII?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo II", RelativeWidth = 1, ValueSelector = c => c.GroupII?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo I", RelativeWidth = 1, ValueSelector = c => c.GroupI?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo 8", RelativeWidth = 1, ValueSelector = c => c.Group8?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo 7", RelativeWidth = 1, ValueSelector = c => c.Group7?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo 6", RelativeWidth = 1, ValueSelector = c => c.Group6?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo 5", RelativeWidth = 1, ValueSelector = c => c.Group5?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo 4", RelativeWidth = 1, ValueSelector = c => c.Group4?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "Grupo 3", RelativeWidth = 1, ValueSelector = c => c.Group3?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "TECNICO", RelativeWidth = 1, ValueSelector = c => c.Tecnico?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "A", RelativeWidth = 1, ValueSelector = c => c.A?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "B", RelativeWidth = 1, ValueSelector = c => c.B?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center },
            new() { Header = "C", RelativeWidth = 1, ValueSelector = c => c.C?.ToString("N2") ?? "-", Align = TextAlign.Right, HeaderAlign = TextAlign.Center }
        };

        return PdfReportBuilder.GeneratePdf(
            entity,
            rutaPath,
            "Parámetros de Remuneración Laboral Directos por Grupos",
            columns,
            landscape: true);
    }
}