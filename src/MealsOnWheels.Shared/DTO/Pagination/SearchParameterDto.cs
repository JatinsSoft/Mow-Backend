namespace MealsOnWheels.Shared.DTO.Pagination
{
    public class SearchParameterDto
    {
        public string PropertyName { get; set; }
        public object? Value { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public SearchParameterDto(string propertyName, object value, DateTime? fromDate, DateTime? toDate)
        {
            PropertyName = propertyName;
            Value = value;
            FromDate = fromDate;
            ToDate = toDate;
        }
        private object ConvertToIntIfLong(object input)
        {
            return input is long longValue ? Convert.ToInt32(longValue) : input;
        }

    }
}
