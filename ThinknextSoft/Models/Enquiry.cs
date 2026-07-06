using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinknextSoft.Models
{
    public class Enquiry
    {
        [Key]
        public int EnquiryNo { get; set; }
       
        [Required]
        [Column("StudentName")]
        [Display(Name = "Your Name")]
        public string? StudentName { get; set; }
        [Column("FatherName")]
        [Display(Name = "Father Name")]
        public string? FatherName { get; set; }

        [Required]
        [Phone]
        [Column("MobileNumber")]
        [Display(Name = "Mobile Number")]
        public string? MobileNumber { get; set; }
        [Column("WhatsAppNumber")]
        [Display(Name = "WhatsApp Number")]
        public string? WhatsAppNumber { get; set; }

        [EmailAddress]

        public string? Email { get; set; }
        [Column("PursingStatus")]
        [Display(Name = "Pursing Status")]
        public string? PursingStatus { get; set; }
        [Column("CollegeName")]
        [Display(Name = "College Name")]
        public string? CollegeName { get; set; }
       
        public string? Course { get; set; }
        public string? Gender { get; set; }

        public string? Batch { get; set; }
        [Column("TrainingDuration")]
        [Display(Name = "Training Duration")]
        public string? TrainingDuration { get; set; }
        [Column("TrainingType")]
        [Display(Name = "Training Type")]
        public string? TrainingType { get; set; }
        [Column("CoursesInterestedIn")]
        [Display(Name = "Courses Interested In")]
        public string? CoursesInterestedIn { get; set; }

        public string? Address { get; set; }

        public string? Category { get; set; }
        [Column("EduBackground")]
        [Display(Name = "Edu Background")]
        public string? EduBackground { get; set; }
     
        [Column("CoursesOpted")]
        [Display(Name = "Courses Opted")]
        public string? CoursesOpted { get; set; }
        [Column("Amount_To_Pay")]
        [Display(Name = "Amount To Pay")]
        public decimal? Amount_To_Pay { get; set; }
        public string? Feedback { get; set; }
        public string? Counselor { get; set; }
        [Column("EnquiryHandledBy")]
        [Display(Name = "Enquiry Handled By")]
        public string? EnquiryHandledBy { get; set; }
        [Column("DateOfAdmission")]
        [Display(Name = "Date Of Admission")]
        public DateTime? DateOfAdmission { get; set; }
        public string? Registration { get; set; }
        [Column("StudentPhotoPath")]
        [Display(Name = "Student Photo Path")]
        public string? StudentPhotoPath { get; set; }
        [NotMapped]
        public List<string> SelectedCourses { get; set; }
        public DateTime? CurrentDate { get; set; }
        public string? IDNo { get; set; }
    }
}
