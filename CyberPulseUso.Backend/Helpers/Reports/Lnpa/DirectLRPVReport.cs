using CyberPulseUso.Shared.Entities.Lnpa;

namespace CyberPulseUso.Backend.Helpers.Reports.Lnpa;

public class DirectLRPVReport
{
    public static byte[] ReportPdf(List<DirectLRPV> entity, string rutaPath)
    {
        var columns = new List<ColumnDefinitionPdf<DirectLRPV>>
        {
            new() { Header = "Código", FixedWidth = 50, ValueSelector = g => g.Id.ToString() , Align = TextAlign.Center,HeaderAlign = TextAlign.Center },
            new() { Header = "Nombre", RelativeWidth = 1, ValueSelector = g => g.DLRP!.Name! },
            new() { Header = "Grupo", RelativeWidth = 1, ValueSelector = g => g.DirectGroup!.Name! },
            new() { Header = "Fecha", RelativeWidth = 1, ValueSelector = g => g.Date.ToShortDateString()! },
            new() { Header = "Valor", RelativeWidth = 1, ValueSelector = g => g.Value.ToString("N2")! },
            new() { Header = "Estado", FixedWidth = 50, ValueSelector = g => g.Statu!.Name!,Align = TextAlign.Center,HeaderAlign = TextAlign.Center }
        };
        return PdfReportBuilder.GeneratePdf(entity, rutaPath, "Directos Grupos", columns);
    }
}