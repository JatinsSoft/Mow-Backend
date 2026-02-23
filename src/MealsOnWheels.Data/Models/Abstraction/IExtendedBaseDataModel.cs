namespace MealsOnWheels.Data.Models.Abstraction
{
    public interface IExtendedBaseDataModel
    {
        public string CreatedByName { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdateOn { get; set; }
    }
}