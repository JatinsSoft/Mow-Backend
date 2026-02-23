using System.ComponentModel;

namespace MealsOnWheels.Shared.Enums
{
    public enum PermissionEnums
    {
        [Description("View")]
        View,
        [Description("Add")]
        Add,
        [Description("Edit")]
        Edit,
        [Description("Delete")]
        Delete,
        [Description("Upload")]
        Upload,
        [Description("Download")]
        Download,
        [Description("Approve")]
        Approve,
        [Description("Reject")]
        Reject
    }
}