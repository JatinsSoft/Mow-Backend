<<<<<<< HEAD
﻿using System.ComponentModel.DataAnnotations;
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

namespace MealsOnWheels.Shared.DTO.PageSetting.MealPrice
{
    public class MealPriceRequestDto
    {
        public long Id { get; set; }
<<<<<<< HEAD
        public long MowKitchenId { get; set; }

        public string District { get; set; } = null!;

        [Required, MaxLength(500)]
        public string Kitchen { get; set; } = null!;

        [Required, MaxLength(500)]
        public string CostCentre { get; set; } = null!;

        [Required]
        public double UnitSellingPrice { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long CreatedBy { get; set; }
        public long ModifiedBy { get; set; }
        public long? MowDhbId { get; set; }
    }


    public class MealPriceResponseDto
    {
        public long MyRowId { get; set; }

        public int? MowMealPriceId { get; set; }

        public long? MowKitchenId { get; set; }

        public string? District { get; set; }

        public string? Kitchen { get; set; }

        public string? CostCentre { get; set; }

        public double? UnitSellingPrice { get; set; }

        public DateTime? CreateDate { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public long? ModifiedBy { get; set; }
        public string KitchenStatus { get; set; } = "";   // ✅ Added
        public long? MowDhbId { get; set; }
=======

        public string? MealCategory { get; set; }

        public decimal? SubsidyAmount { get; set; }

        public decimal? RecipeAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string? UpdatedBy { get; set; }

        public long? SystemOwner { get; set; }

    }
    public class MealPriceResponseDto
    {
        public long Id { get; set; }

        public string? MealCategory { get; set; }

        public decimal? SubsidyAmount { get; set; }

        public decimal? RecipeAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string? UpdatedBy { get; set; }

        public long? SystemChangedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public long? SystemOwner { get; set; }
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

    }
}
