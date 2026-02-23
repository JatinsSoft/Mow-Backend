namespace MealsOnWheels.Shared.DTO.Client
{
    public class MealHistoryResponseDto
    {
        public string? OrderDate { get; set; }
        public long ClientId { get; set; }
        public string? FeedbackDetails { get; set; }
        public string? FeedbackType { get; set; }
        public string? FeedbackBy { get; set; }
        public string? OrderId { get; set; }
        public string? CustomType { get; set; }
        public DateTime? OrderDate2 { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? FeedBackUpdateDate { get; set; }
        public int? MN_Qty { get; set; }
        public int? FMN_Qty { get; set; }
        public int? DS_Qty { get; set; }
        public int? FDS_Qty { get; set; }
        public string? MN_MealName { get; set; }
        public string? FMN_MealName { get; set; }
        public string? DS_MealName { get; set; }
        public string? FDS_MealName { get; set; }
        public long? MN_MealTypeId { get; set; }
        public long? FMN_MealTypeId { get; set; }
        public long? DS_MealTypeId { get; set; }
        public long? FDS_MealTypeId { get; set; }
<<<<<<< HEAD
        public string? CreditMealRemarkDetails { get; set; }
        public string? CreditMealBy { get; set; }
        public DateTime? CreditMealCreatedOn { get; set; }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

    }
}
