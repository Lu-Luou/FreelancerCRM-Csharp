using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using FreelancerCRM.Model.Enums;
namespace FreelancerCRM.Model.Identity;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public Gender? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public DateTime RegistrationDate { get; set; }
    public short? VerificationCode { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool OnlineStatus { get; set; }

    [NotMapped]
    public string? FullName => $"{FirstName} {LastName}";
}
