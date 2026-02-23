using MealsOnWheels.Data.Models.Abstraction;

namespace MealsOnWheels.Data.Models.UserManagement
{
    public class UserDataModel : BaseDataModel
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ProfilePhotoPath { get; set; } = string.Empty;
        public bool MFA { get; set; } = false;
        public int? VendorId { get; set; }
        public bool IsInternalUser { get; set; } = false;
        public ICollection<RoleDataModel> Roles { get; set; } = null!;
        public string VendorName { get; set; } = null!;
    }
}