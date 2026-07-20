using System.ComponentModel.DataAnnotations;

namespace StajLibrarySystem.Application.ViewModels.Members
{
    public sealed class EditMemberViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(
            30,
            MinimumLength = 2,
            ErrorMessage = "First name must be between 2 and 30 characters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(
            30,
            MinimumLength = 2,
            ErrorMessage = "Last name must be between 2 and 30 characters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(
            254,
            ErrorMessage = "Email cannot exceed 254 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(
            20,
            MinimumLength = 7,
            ErrorMessage = "Phone number must be between 7 and 20 characters.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}