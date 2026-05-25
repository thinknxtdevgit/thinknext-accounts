namespace ThinknextSoft.Models
{
    public class InstallmentStatusDto
    {
        public long IDNo { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string Course { get; set; }
        public string Installment { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Pending { get; set; }
        public string Date { get; set; }
        public string StudentMobileNo { get; set; }
        public string FatherMobileNo { get; set; }
        public string MotherMobileNo { get; set; }
        public DateTime? NextDateInstallment { get; set; }

        public string DisplayDate
        {
            get
            {
                if (!DateTime.TryParse(Date, out var d))
                    return Date;

                var today = DateTime.Today;

                if (d < today) return "Expired";
                if (d == today) return "Today";
                if (d == today.AddDays(1)) return "Tomorrow";
                if (d > today.AddDays(1)) return "Upcoming";

                return Date;
            }
        }


    }

}
