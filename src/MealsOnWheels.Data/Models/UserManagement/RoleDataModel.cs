using MealsOnWheels.Data.Models.Abstraction;

namespace MealsOnWheels.Data.Models.UserManagement
{
    public class RoleDataModel : BaseDataModel, IExtendedBaseDataModel
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        #region Interface Implementation
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public string? UpdatedByName { get; set; } = null!;
        public DateTime? UpdateOn { get; set; }
        #endregion
    }
}