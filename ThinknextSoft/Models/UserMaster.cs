using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ThinknextSoft.Models
{
    public class UserMaster
    {
        [Key]
        public long UserName { get; set; }

        public string? Password { get; set; }
        public string? LoginType { get; set; }
        public string? ApplicationType { get; set; }
        public string? ApplicationName { get; set; }
        public string? CollegeName { get; set; }
        public string? RightsLevel { get; set; }
        public string? RememberPSW { get; set; }   // Nullable
        public bool IsLoggedIn { get; set; }
        public string? SessionId { get; set; }
       
        public string? Role { get; set; }
        [NotMapped] 
        public string? Email { get; set; }
    }



}
