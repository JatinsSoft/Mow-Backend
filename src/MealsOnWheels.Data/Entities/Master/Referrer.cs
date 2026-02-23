namespace MealsOnWheels.Data.Entities.Master
{
    public class Referrer  
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; } = 0;
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; } = 0;
        public DateTime UpdateOn { get; set; }
        public bool IsActive { get; set; } = true;
        public string ReferrerName { get; set; } = "";
    }
}
