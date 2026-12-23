using System.ComponentModel.DataAnnotations.Schema;

namespace CyberPulseUso.Shared.EntitiesDTO.Lnpa;

public class DirectLRPVPivotDTO
{
    public int DLRPId { get; set; }

    public string Name { get; set; } = null!;

    [Column("Groupo IV")]
    public decimal? GroupIV { get; set; }

    [Column("Groupo III")]
    public decimal? GroupIII { get; set; }

    [Column("Groupo II")]
    public decimal? GroupII { get; set; }

    [Column("Groupo I")]
    public decimal? GroupI { get; set; }

    [Column("Groupo 8")]
    public decimal? Group8 { get; set; }

    [Column("Groupo 7")]
    public decimal? Group7 { get; set; }

    [Column("Groupo 6")]
    public decimal? Group6 { get; set; }

    [Column("Groupo 5")]
    public decimal? Group5 { get; set; }

    [Column("Groupo 4")]
    public decimal? Group4 { get; set; }

    [Column("Groupo 3")]
    public decimal? Group3 { get; set; }

    [Column("TECNICO")]
    public decimal? Tecnico { get; set; }

    [Column("A")]
    public decimal? A { get; set; }

    [Column("B")]
    public decimal? B { get; set; }

    [Column("C")]
    public decimal? C { get; set; }
}