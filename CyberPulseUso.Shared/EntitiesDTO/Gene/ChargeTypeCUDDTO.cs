using CyberPulseUso.Shared.Resources;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CyberPulseUso.Shared.EntitiesDTO.Gene;

public class ChargeTypeCUDDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int StatuId { get; set; }
}