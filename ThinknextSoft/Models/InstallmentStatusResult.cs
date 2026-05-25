using System.Collections.Generic;

namespace ThinknextSoft.Models
{
    public class InstallmentStatusResult
    {
        public List<InstallmentViewModel> Expired { get; set; } = new();
        public List<InstallmentViewModel> DueToday { get; set; } = new();
        public List<InstallmentViewModel> DueTomorrow { get; set; } = new();
    }
}
