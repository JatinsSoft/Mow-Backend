
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MealsOnWheels.Data.Entities.Master
{
    [Table("mow_dhb_city")]
    public class DhbCity
    {
        [Key]
        [ForeignKey("Dhb")]
        [Column("mow_dhbid")]
        public long DhbId { get; set; }

        [ForeignKey("City")]
        [Column("mow_cityid")]
        public long CityId { get; set; }

        public Dhb Dhb { get; set; }
        public Cities City { get; set; }
    }
}
