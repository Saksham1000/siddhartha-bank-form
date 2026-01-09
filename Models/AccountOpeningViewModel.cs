using System.ComponentModel.DataAnnotations;

namespace SiddharthaBankForm.Models
{
    public class AccountOpeningViewModel
    {
        [Required]
        public string SelectedProduct { get; set; } = "Siddhartha Bachat-SVNR";

        public bool HasExistingAccount { get; set; } = false;

        [Required(ErrorMessage = "Account Type is required")]
        public string AccountType { get; set; } = "Individual";

        [Required(ErrorMessage = "Salutation is required")]
        public string? Salutation { get; set; }

        [Required(ErrorMessage = "Applying From is required")]
        public string? ApplyingFrom { get; set; }

        [Required(ErrorMessage = "First Name is required"), StringLength(50)]
        public string? FirstName { get; set; }

        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Last Name is required"), StringLength(50)]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Mobile No is required")]
        [Phone(ErrorMessage = "Invalid mobile number")]
        public string? MobileNo { get; set; }

        public string? PhoneNo { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Date of Birth (B.S.) is required")]
        public string? DateOfBirthBS { get; set; }

        [Required(ErrorMessage = "Date of Birth (A.D.) is required")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirthAD { get; set; }

        [Required(ErrorMessage = "Applying From Country is required")]
        public string? ApplyingFromCountry { get; set; }

        public string OtherContactMedium { get; set; } = "None";
        public string? OtherContactDetails { get; set; }
        public string IsNRN { get; set; } = "No";

        [Required(ErrorMessage = "National ID Number is required")]
        public string? NationalIDNumber { get; set; }

        [Required(ErrorMessage = "National ID Issue Date (B.S.) is required")]
        public string? NationalIDIssueDateBS { get; set; }

        [Required(ErrorMessage = "National ID Issue Date (A.D.) is required")]
        [DataType(DataType.Date)]
        public DateTime? NationalIDIssueDateAD { get; set; }

        [Required(ErrorMessage = "National ID Issue District is required")]
        public string? NationalIDIssueDistrict { get; set; }

        [Required(ErrorMessage = "Captcha is required")]
        public string? Captcha { get; set; }
    }
}
