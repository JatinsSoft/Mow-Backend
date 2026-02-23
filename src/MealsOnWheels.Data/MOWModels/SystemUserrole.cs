using MealsOnWheels.Data.MOWModels;

namespace MealsOnWheels.Data.MowModels;

public partial class SystemUserrole
{
    public long Id { get; set; }

    public string? ModelGuid { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
    public ICollection<ModulePermissionRole> ModulePermissionRoles { get; set; } = new List<ModulePermissionRole>();
}
