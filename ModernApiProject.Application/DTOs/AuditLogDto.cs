namespace ModernApiProject.Application.DTOs
{
    public class AuditLogDto
    {
        public int LogId { get; set; }
        public int EmpId { get; set; }
        public int DeptId { get; set; }
        public int ProjectId { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public DateTime LogDate { get; set; }
        public string LogUser { get; set; }
    }
}