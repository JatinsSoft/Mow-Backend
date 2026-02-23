namespace MealsOnWheels.Data.MOWModels
{
    public partial class MowMealCredit
    {
        public int CreditId { get; set; }

        public bool? IsCreditFlag { get; set; }

        public string? Remarks { get; set; }

        public int? MealCreditCount { get; set; }

        public long? ClientId { get; set; }

        public DateOnly? CreditedDate { get; set; } 

        public long? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? OrderId { get; set; }
    }
}
