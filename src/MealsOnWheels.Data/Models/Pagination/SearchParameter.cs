using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Data.Models.Pagination
{
    public class SearchParameter
    {
        public string PropertyName { get; set; } = string.Empty!;
        public object? Value { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
