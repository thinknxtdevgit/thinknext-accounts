using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class CertificateStudent
    {
        [Key]
        public int Id { get; set; }

        public int CertificateId { get; set; }

        public string? StudentName { get; set; }

        public string? ProjectName { get; set; }

        public string? TrainingFrom { get; set; }

        public string? TrainingTo { get; set; }

        public string? Course { get; set; }

        public byte[]? QrCodeImage { get; set; }

        public DateTime? DateOfIssue { get; set; }

        public DateTime DateEntry { get; set; }

        public string? ModeOFTraining { get; set; }

        public string? EmailID { get; set; }

        public string? FatherName { get; set; }

        public string? Idno { get; set; }
    }
}