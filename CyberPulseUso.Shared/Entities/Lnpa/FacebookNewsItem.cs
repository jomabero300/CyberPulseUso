using CyberPulseUso.Shared.Resources;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CyberPulseUso.Shared.Entities.Lnpa;

[Table("FacebookNewsItems", Schema = "Lnpa")]
public class FacebookNewsItem
{
    public int Id { get; set; }

    [Column(TypeName = "varchar(1000)")]
    [Display(Name = "Name", ResourceType = typeof(Literals))]
    [MaxLength(1000, ErrorMessageResourceName = "MaxLength", ErrorMessageResourceType = typeof(Literals))]
    [Required(ErrorMessageResourceName = "RequiredField", ErrorMessageResourceType = typeof(Literals))]
    public string FacebookUrl { get; set; } = string.Empty;

    [Column(TypeName = "varchar(160)")]
    [Display(Name = "Description", ResourceType = typeof(Literals))]
    [MaxLength(160, ErrorMessageResourceName = "MaxLength", ErrorMessageResourceType = typeof(Literals))]
    [Required(ErrorMessageResourceName = "RequiredField", ErrorMessageResourceType = typeof(Literals))]
    public string? Title { get; set; }
}