using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Solution.Database.Entities;

[Table("Charm")]
public class TalismanEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [StringLength(128)]
    [Required]
    public string Name { get; set; }

    [Required]
    public int CostId { get; set; }

    [ForeignKey(nameof(CostId))]
    public virtual CostEntity Cost { get; set; }
}
