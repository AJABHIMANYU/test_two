using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }
}