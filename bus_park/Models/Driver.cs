using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace bus_park.Models
{
    [DataContract]
    [Table("drivers")]
    public class Driver
    {
        [DataMember]
        [Column("driver_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataMember]
        [Column("last_name")]
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [DataMember]
        [Column("first_name")]
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [DataMember]
        [Column("middle_name")]
        [StringLength(50)]
        public string MiddleName { get; set; }

        [DataMember]
        [Column("profession_id")]
        [ForeignKey("Profession")]
        public int ProfessionId { get; set; }

        [DataMember]
        [Column("bus_id")]
        [ForeignKey("Bus")]
        public int BusId { get; set; }

        [DataMember]
        [Column("license_number")]
        [Required]
        [StringLength(20)]
        public string LicenseNumber { get; set; }

        [DataMember]
        public virtual Profession Profession { get; set; }

        [DataMember]
        public virtual Bus Bus { get; set; }
    }
}
