using P7CreateRestApi.Repositories.Interface;
using System.ComponentModel.DataAnnotations;
namespace P7CreateRestApi.Domain;

public class RuleName : IEntity
{
    // TODO: Map columns in data table RULENAME with corresponding fields
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
    public string? Json { get; set; }
    public string? Template { get; set; }
    public string? SqlStr { get; set; }
    public string? SqlPart { get; set; }
}