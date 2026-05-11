using System.ComponentModel.DataAnnotations;

namespace Palist.Platform.Frontend.ViewModels
{
    public class BecomeMemberViewModel
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 255 characters")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "University / Institution")]
        public string? University { get; set; }

        [StringLength(255)]
        [Display(Name = "Field of Specialization")]
        public string? Specialization { get; set; }

        [Range(1900, 2100, ErrorMessage = "Please enter a valid graduation year")]
        [Display(Name = "Graduation Year")]
        public int? GraduationYear { get; set; }

        [StringLength(100)]
        [Display(Name = "Current Job Status")]
        public string? CurrentJobStatus { get; set; }

        [StringLength(1000)]
        [Display(Name = "Motivation / Notes")]
        public string? MotivationNotes { get; set; }

        [Required(ErrorMessage = "Disability Status is required")]
        [StringLength(10)]
        [Display(Name = "Do you have a disability?")]
        public string HasDisability { get; set; } = "No";

        [StringLength(1000)]
        [Display(Name = "Please describe your disability")]
        public string? DisabilityDetails { get; set; }
    }
}
