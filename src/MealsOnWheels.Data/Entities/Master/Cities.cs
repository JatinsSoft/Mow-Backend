
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace MealsOnWheels.Data.Entities.Master
{ 
    [Table("mow_city")]
    public class Cities
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("name")]
        [StringLength(50)]
        public string? Name { get; set; }

        [Column("status")]
        [StringLength(8)]
        public string? Status { get; set; }

        [Column("createddate")]
        public DateTime? CreatedDate { get; set; }

        [Column("changeddate")]
        public DateTime? ChangedDate { get; set; }

        [Column("system_owner")]
        public long? SystemOwner { get; set; }

        [Column("system_changedby")]
        public long? SystemChangedBy { get; set; }
    }
}
