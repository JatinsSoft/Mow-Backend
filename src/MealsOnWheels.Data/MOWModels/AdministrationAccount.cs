namespace MealsOnWheels.Data.MowModels;

public partial class AdministrationAccount
{
    public long Id { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public bool? IsLocalUser { get; set; }

    public string? StorePassword { get; set; }

    public string? Dp { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? RoleHelper { get; set; }

    public long? UserId { get; set; }

    public bool? UserStatus { get; set; }

    public string? TestVersion { get; set; }
<<<<<<< HEAD

    public string? SSOEmail { get; set; }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
}
