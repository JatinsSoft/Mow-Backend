using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MealsOnWheels.Data.Entities.Master
{

    [Table("mow_dhb")]
    public class Dhb
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("dhb_id")]
        public long? DhbId { get; set; }

        [Column("dhb_name")]
        [StringLength(50)]
        public string? DhbName { get; set; }

        [Column("email_id")]
        [StringLength(100)]
        public string? EmailId { get; set; }

        [Column("primary_cno")]
        [StringLength(15)]
        public string? PrimaryCno { get; set; }

        [Column("alternate_cno")]
        [StringLength(15)]
        public string? AlternateCno { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("zipcode")]
        [StringLength(8)]
        public string? Zipcode { get; set; }

        [Column("status")]
        [StringLength(8)]
        public string? Status { get; set; }

        [Column("createddate")]
        public DateTime? CreatedDate { get; set; }

        [Column("changeddate")]
        public DateTime? ChangedDate { get; set; }

        [Column("system_changedby")]
        public long? SystemChangedBy { get; set; }

        [Column("system_owner")]
        public long? SystemOwner { get; set; }

        [Column("city2")]
        public bool? City2 { get; set; }
    }
}
