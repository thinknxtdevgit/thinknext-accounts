
using System;
    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

    namespace ThinknextSoft.Models
{
    [Table("Admissions")]
    public class Admission
    { public int? EnquiryNo { get; set; }
        public string? TrainingMode { get; set; }
        public string? BatchCode { get; set; }
        public string? BatchTiming { get; set; }
        public string? Session { get; set; }
        [Column("CollegeName")]
        [Display(Name = "College Name")]
        public string? CollegeName { get; set; }
        
        [Column("StudentCollegeName")]
        [Display(Name = "Student College Name")]
        public string? StudentCollegeName { get; set; }

        public string? Class { get; set; }
      
        [Column("ClassRollNo")]
        [Display(Name = "Class RollNo.")]
        public string? ClassRollNo { get; set; }
        [Column("UniRollNo")]
        [Display(Name = "Uni. RollNo.")]
        public string? UniRollNo { get; set; }
        [Column("CorrespondanceAddress")]
        [Display(Name = "Correspondance Address")]
        public string? CorrespondanceAddress { get; set; }
        [Column("PermanentAddress")]
        [Display(Name = "Permanent Address")]
        public string? PermanentAddress { get; set; }
            public string? Qualification { get; set; }

        [NotMapped]
        public string? Semester { get; set; }
            public string? Course { get; set; }
            public string? UserID { get; set; }
            public string? GroupName { get; set; }
        [Column("FeeCategory")]
        [Display(Name = "Fee Category")]
        public string? FeeCategory { get; set; }
        [NotMapped]
        public string? Head { get; set; }
        [Key]
        public long IDNo { get; set; }
        [DataType(DataType.Date)]
            public DateTime? AdmissionDate { get; set; }
        [DataType(DataType.Date)]
            public DateTime? RigistationDate { get; set; }

            public string? Batch { get; set; }
        [Required]
        [Column("StudentName")]
        [Display(Name = "Student Name")]
        public string? StudentName { get; set; }
        [Column("FatherName")]
        [Display(Name = "Father Name")]
        public string? FatherName { get; set; }
        [Column("FatherMobileNo")]
        [Display(Name = "Father Mobile No.")]
        public string? FatherMobileNo { get; set; }
        [Column("Sex")]  
        public string? Gender { get; set; }
        public string? EmailID { get; set; }
        [Column("StudentMobileNo")]
        [Display(Name = "Student Mobile No.")]
        public string? StudentMobileNo { get; set; }
            public string? MotherMobileNo { get; set; }
        [Column("StudentStatus")]
        [Display(Name = "Student Status")]
        public string? StudentStatus { get; set; } public string? Joinstatus { get; set; }
        [Column("TrainingBatch")]
        [Display(Name = "Training Batch")]
        public string? TrainingBatch { get; set; }
        [Column("MotherName")]
        [Display(Name = "Mother Name")]
        public string? MotherName { get; set; }

        [NotMapped]
        public Decimal? Debit { get; set; }

      public string? Status { get; set; }
        [NotMapped] 
        public IFormFile? ImageFile { get; set; }
        public bool? IsPresent { get; set; }


        [Column("Image")]
        public byte[]? Image { get; set; }

        [Column("AdmissionStatus")]
        [Display(Name = "Admission Status")]
        public string? AdmissionStatus { get; set; }




    }
}



