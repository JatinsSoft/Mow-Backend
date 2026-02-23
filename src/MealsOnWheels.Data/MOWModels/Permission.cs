

namespace MealsOnWheels.Data.MOWModels
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<ModulePermission> ModulePermissions { get; set; } = new List<ModulePermission>();
    }

}
