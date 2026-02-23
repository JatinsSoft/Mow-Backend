namespace MealsOnWheels.Data.MowModels;

public partial class SystemUser
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Password { get; set; }

    public DateTime? LastLogin { get; set; }

    public bool? Blocked { get; set; }

    public bool? Active { get; set; }

    public int? FailedLogins { get; set; }

    public bool? WebServiceUser { get; set; }

    public bool? IsAnonymous { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public string? SubMetaObjectName { get; set; }

    public long? SystemChangedBy { get; set; }

    public long? SystemOwner { get; set; }
<<<<<<< HEAD
    public string? SSOEmail { get; set; }

=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
}
