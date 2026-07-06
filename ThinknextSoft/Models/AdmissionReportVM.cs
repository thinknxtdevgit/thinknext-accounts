namespace ThinknextSoft.Models
{
    public class AdmissionReportVM
    {

        public long IDNo { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string StudentMobileNo { get; set; }
        public string EmailID { get; set; }
        public string Course { get; set; }
        public string TrainingBatch { get; set; }
        public string TrainingMode { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string StudentPhotoPath { get; set; }
    }
}
