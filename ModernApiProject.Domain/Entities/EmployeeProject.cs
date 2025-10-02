using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class EmployeeProject
    {
        [Key]
        public int EmpId { get; set; }
        [Key]
        public int ProjectId { get; set; }
    }
}