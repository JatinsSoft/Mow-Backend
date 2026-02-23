namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class UserDetailDto
    {
        public long Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public long? RoleId { get; set; }
        public long? UserId { get; set; }
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? Password { get; set; }
        public long? SystemChangedBy { get; set; }
        public List<RoleDto>? RoleList { get; set; }
<<<<<<< HEAD
        public string? SSOEmail { get; set; }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}
