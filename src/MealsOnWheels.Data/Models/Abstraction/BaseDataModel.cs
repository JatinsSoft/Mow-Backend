namespace MealsOnWheels.Data.Models.Abstraction
{
    public abstract class BaseDataModel
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }
}