using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;


namespace kolokwiumAPBD.Entities;

[Table("Responsible")]
[PrimaryKey(nameof(BatchId), nameof(EmployeeId))]
public class Responsible
{
    [ForeignKey(nameof(SeedlingBatch))]
    public int BatchId { get; set; }
    [ForeignKey(nameof(Employee))]
    public int EmployeeId { get; set; }
    
    [MaxLength(100)] 
    public string Role { get; set; } = null!;

    public SeedlingBatch SeedlingBatch { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
}