using System;

namespace ThinknextSoft.Models
{
    public class PendingFeeDTO
    {
        public double? IDNo { get; set; }

        public string? StudentName { get; set; }
        public string? FatherName { get; set; }

        public string? Course { get; set; }

        public string? EnquiryCourse { get; set; }

        public string? StudentMobileNo { get; set; }
        public string? EmailID { get; set; }

        public string? Session { get; set; }

        public string? FatherMobileNo { get; set; }

        public string? TrainingBatch { get; set; }

        public string? PursingStatus { get; set; }
        public string? TrainingMode { get; set; }

        public string? StudentCollegeName { get; set; }

        public DateTime? AdmissionDate { get; set; }


        public int TotalDebit { get; set; }

        public int TotalCredit { get; set; }

        public int PendingFee { get; set; }

        public DateTime? LastTransactionDate { get; set; }
    }
}
