using CyberPulseUso.Shared.Entities.Lnpa;

namespace CyberPulseUso.Backend.Helpers.Reports.Lnpa;

public class DirectGroupReport
{
    public static byte[] DirectGroupPdf(List<DirectGroup> entity, string rutaPath)
    {
        var columns = new List<ColumnDefinitionPdf<DirectGroup>>
        {
            new() { Header = "Código", FixedWidth = 50, ValueSelector = g => g.Id.ToString() , Align = TextAlign.Center,HeaderAlign = TextAlign.Center },
            new() { Header = "Nombre", RelativeWidth = 1, ValueSelector = g => g.Name! },
            new() { Header = "Estado", FixedWidth = 50, ValueSelector = g => g.Statu!.Name!,Align = TextAlign.Center,HeaderAlign = TextAlign.Center }
        };

        return PdfReportBuilder.GeneratePdf(entity, rutaPath, "Directos Grupos", columns);
    }
}