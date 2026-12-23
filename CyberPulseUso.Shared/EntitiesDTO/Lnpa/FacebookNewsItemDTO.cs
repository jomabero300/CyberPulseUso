using CyberPulseUso.Shared.Resources;
using System.ComponentModel.DataAnnotations;

namespace CyberPulseUso.Shared.EntitiesDTO.Lnpa;

public class FacebookNewsItemDTO
{
    public int Id { get; set; }

    public string? FacebookUrl { get; set; }
    
    public string? Title { get; set; }   
}