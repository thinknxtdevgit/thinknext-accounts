namespace ThinknextSoft.Models
{
    public class RoleAccess
    {
        public int Id { get; set; }
        public string? RoleName { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? MenuText { get; set; }
        public bool IsActive { get; set; }
    }

}
